using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Car_House.Helpers;

public enum IdentifierType { Invalid, Email, Phone }

public static class IdentifierHelper
{
    private static readonly EmailAddressAttribute EmailValidator = new();

    public static (IdentifierType type, string Normalized) Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return (IdentifierType.Invalid, string.Empty);

        var trimmed = input.Trim();

        if (trimmed.Contains('@'))
        {
            return EmailValidator.IsValid(trimmed)
                ? (IdentifierType.Email, trimmed.ToLowerInvariant())
                : (IdentifierType.Invalid, string.Empty);
        }

        var cleaned = Regex.Replace(trimmed, @"[\s\-()]", "");

        // Handle Egypt formats: 01XXXXXXXXX, 201XXXXXXXXX, 00201XXXXXXXXX, +201XXXXXXXXX
        if (Regex.IsMatch(cleaned, @"^00201[0125]\d{8}$"))
            cleaned = "+" + cleaned[2..];            // 00201115600519 -> +201115600519
        else if (Regex.IsMatch(cleaned, @"^01[0125]\d{8}$"))
            cleaned = "+20" + cleaned[1..];          // 01115600519    -> +201115600519
        else if (Regex.IsMatch(cleaned, @"^201[0125]\d{8}$"))
            cleaned = "+" + cleaned;                 // 201115600519   -> +201115600519

        // Final strict check: MUST be +20 followed by 10/11/12/15 and 8 digits
        if (Regex.IsMatch(cleaned, @"^\+201[0125]\d{8}$"))
            return (IdentifierType.Phone, cleaned);

        return (IdentifierType.Invalid, string.Empty);
    }
}
