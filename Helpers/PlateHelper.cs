using System.Text;
using System.Text.RegularExpressions;

namespace Car_House.Helpers;

public static class PlateHelper
{
    private const int MinNormalizedLength = 2;
    private const int MaxNormalizedLength = 20;
    private const int MaxDisplayLength = 32;

    public static (string Normalized, string Display) Parse(string? rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput))
            throw new ArgumentException("License plate number is required.");

        // Strip zero-width / formatting marks and Arabic tatweel, and convert Eastern Arabic digits to ASCII 0-9
        var cleanedBuilder = new StringBuilder(rawInput.Length);
        foreach (var ch in rawInput.Trim())
        {
            if (ch is '\u0640' or '\u200B' or '\u200C' or '\u200D' or '\u200E' or '\u200F' or '\uFEFF')
                continue;

            var mapped = MapDigit(ch);
            if (char.IsAsciiLetterLower(mapped))
                mapped = char.ToUpperInvariant(mapped);

            cleanedBuilder.Append(mapped);
        }

        // Collapse consecutive whitespace into single spaces for human-readable PlateDisplay
        var display = Regex.Replace(cleanedBuilder.ToString(), @"\s+", " ").Trim();
        if (string.IsNullOrEmpty(display))
            throw new ArgumentException("License plate number is required.");

        if (display.Length > MaxDisplayLength)
            throw new ArgumentException($"License plate display cannot exceed {MaxDisplayLength} characters.");

        // Build canonical PlateNormalized for ANPR & uniqueness matching
        var normBuilder = new StringBuilder(display.Length);
        var hasArabicLetter = false;
        var hasLatinLetter = false;
        var hasDigit = false;

        foreach (var ch in display)
        {
            if (char.IsWhiteSpace(ch) || ch is '-' or '_' or '.' or '/' or '|')
                continue;

            if (char.IsAsciiDigit(ch))
            {
                hasDigit = true;
                normBuilder.Append(ch);
            }
            else if (char.IsAsciiLetterUpper(ch))
            {
                hasLatinLetter = true;
                normBuilder.Append(ch);
            }
            else if (IsArabicLetter(ch))
            {
                hasArabicLetter = true;
                normBuilder.Append(NormalizeArabicPlateLetter(ch));
            }
            else
            {
                throw new ArgumentException("License plate contains invalid characters. Use letters and digits only.");
            }
        }

        if (hasArabicLetter && hasLatinLetter)
            throw new ArgumentException("License plate cannot mix Arabic and Latin letters.");

        if (!(hasArabicLetter || hasLatinLetter) || !hasDigit)
            throw new ArgumentException("License plate must include both letters and digits.");

        var normalized = normBuilder.ToString();

        if (normalized.Length < MinNormalizedLength || normalized.Length > MaxNormalizedLength)
            throw new ArgumentException($"Normalized license plate must be between {MinNormalizedLength} and {MaxNormalizedLength} characters.");

        return (normalized, display);
    }

    private static char MapDigit(char ch)
    {
        // Arabic-Indic digits ٠..٩ (U+0660..U+0669)
        if (ch is >= '\u0660' and <= '\u0669')
            return (char)('0' + (ch - '\u0660'));

        // Extended Arabic-Indic digits ۰..۹ (U+06F0..U+06F9)
        if (ch is >= '\u06F0' and <= '\u06F9')
            return (char)('0' + (ch - '\u06F0'));

        return ch;
    }

    private static bool IsArabicLetter(char ch)
    {
        return ch is >= '\u0621' and <= '\u063A' or >= '\u0641' and <= '\u064A';
    }

    private static char NormalizeArabicPlateLetter(char ch)
    {
        // Align common mobile keyboard variants with official Egyptian traffic plate letters
        return ch switch
        {
            '\u0622' or '\u0625' or '\u0627' => '\u0623', // آ / إ / ا -> أ
            '\u0629' => '\u0647',                         // ة -> ه
            '\u0649' => '\u064A',                         // ى -> ي
            _ => ch
        };
    }
}
