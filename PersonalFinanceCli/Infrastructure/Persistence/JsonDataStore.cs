using System.Text.Json;
using PersonalFinanceCli.Domain.Entities;

namespace PersonalFinanceCli.Infrastructure.Persistence;

public sealed class JsonDataStore
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public JsonDataStore(string filePath)
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
    }

    public DataFile Load()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            if (!string.IsNullOrWhiteSpace(json))
            {
                var result = JsonSerializer.Deserialize<DataFile>(json, _options);
                if (result != null)
                {
                    result.Cards ??= new List<Card>();
                    result.Transactions ??= new List<Transaction>();
                    result.DailyLimits ??= new List<DailyLimit>();

                    return result;
                }
            }
        }

        return CreateAndSaveEmpty();
    }

    private DataFile CreateAndSaveEmpty()
    {
        var empty = new DataFile();
        Save(empty);
        return empty;
    }

    public void Save(DataFile data)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(data, _options);
        File.WriteAllText(_filePath, json);
    }

    public void Update(Action<DataFile> updateAction)
    {
        var data = Load();
        updateAction(data);
        Save(data);
    }
}

public sealed class DataFile
{
    public List<Card> Cards { get; set; } = new();
    public List<Transaction> Transactions { get; set; } = new();
    public List<DailyLimit> DailyLimits { get; set; } = new();
    public DateOnly? LastCushionDeclinedDate { get; set; }
    public bool HasSeenOnboarding { get; set; }
    public Guid? DefaultCardId { get; set; }
}
