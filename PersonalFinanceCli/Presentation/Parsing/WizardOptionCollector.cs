using System.Text.RegularExpressions;

namespace PersonalFinanceCli.Presentation.Parsing;

public sealed class WizardOptionCollector
{
    private static readonly Regex StrictDateRegex = new(@"^\d{4}-\d{2}-\d{2}$", RegexOptions.Compiled);

    public WizardOptions Collect(IReadOnlyList<string> tokens, int startIndex)
    {
        string? cardRaw = null;
        DateOnly? date = null;
        string? note = null;

        var index = startIndex;
        while (index < tokens.Count)
        {
            var option = tokens[index];
            if (option == "--card")
            {
                index++;
                cardRaw = index < tokens.Count ? tokens[index] : null;
                if (string.IsNullOrWhiteSpace(cardRaw))
                {
                    return new WizardOptions(null, null, null, "Invalid --card value.");
                }
            }
            else if (option == "--date")
            {
                index++;
                var rawDate = index < tokens.Count ? tokens[index] : null;
                if (string.IsNullOrWhiteSpace(rawDate)|| !StrictDateRegex.IsMatch(rawDate) || !DateOnly.TryParse(rawDate, out var parsedDate))
                {
                    return new WizardOptions(null, null, null, "Invalid --date value. Use strict YYYY-MM-DD.");
                }

                date = parsedDate;
            }
            else if (option == "--note")
            {
                index++;
                if (index >= tokens.Count)
                {
                    return new WizardOptions(null, null, null, "Invalid --note value.");
                }

                var rawNote = tokens[index];
                if (!rawNote.Contains(' '))
                {
                    return new WizardOptions(null, null, null, "Wizard requires quoted note for --note.");
                }

                note = rawNote;
            }
            else
            {
                return new WizardOptions(null, null, null, $"Unknown option {option}.");
            }

            index++;
        }

        return new WizardOptions(cardRaw, date, note, null);
    }
}

public readonly record struct WizardOptions(string? CardRaw, DateOnly? Date, string? Note, string? Error);
