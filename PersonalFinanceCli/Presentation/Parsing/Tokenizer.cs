using System.Text;

namespace PersonalFinanceCli.Presentation.Parsing;

public static class Tokenizer
{
    public static IReadOnlyList<string> Tokenize(string commandLine)
    {
        var result = new List<string>();
        if (string.IsNullOrWhiteSpace(commandLine))
        {
            return result;
        }

        var stringbuilder = new StringBuilder();
        var inQuotes = false;

        foreach (var character in commandLine)
        {
            if (character == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (char.IsWhiteSpace(character) && !inQuotes)
            {
                if (stringbuilder.Length > 0)
                {
                    result.Add(stringbuilder.ToString());
                    stringbuilder.Clear();
                }
            }
            else
            {
                stringbuilder.Append(character);
            }
        }

        if (stringbuilder.Length > 0)
        {
            result.Add(stringbuilder.ToString());
        }

        return result;
    }
}
