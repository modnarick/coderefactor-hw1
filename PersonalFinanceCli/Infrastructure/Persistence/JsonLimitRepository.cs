using PersonalFinanceCli.Application.Repositories;
using PersonalFinanceCli.Domain.Entities;
using PersonalFinanceCli.Domain.ValueObjects;

namespace PersonalFinanceCli.Infrastructure.Persistence;

public sealed class JsonLimitRepository : ILimitRepository
{
    private readonly JsonDataStore _store;

    public JsonLimitRepository(JsonDataStore store)
    {
        _store = store;
    }

    public DailyLimit? GetByDate(DateOnly date)
    {
        return _store.Load().DailyLimits.FirstOrDefault(data => data.Date == date);
    }

    public DailyLimit Upsert(DateOnly date, decimal amount, Currency currency)
    {
        DailyLimit? result = null;

        _store.Update(data =>
        {
            var existing = data.DailyLimits.FirstOrDefault(d => d.Date == date);
            if (existing is null)
            {
                existing = new DailyLimit
                {
                    Id = data.DailyLimits.GetNextId(d => d.Id),
                    Date = date,
                    Amount = amount,
                    Currency = currency
                };
                data.DailyLimits.Add(existing);
            }
            else
            {
                existing.Amount = amount;
                existing.Currency = currency;
            }

            result = existing;
        });

        return result!;
    }
}
