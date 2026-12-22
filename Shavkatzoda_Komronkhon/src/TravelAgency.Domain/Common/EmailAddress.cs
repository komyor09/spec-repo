using System.Text.RegularExpressions;

namespace TravelAgency.Domain.Common;

/// <summary>Нормализация и проверка email-адресов, единая для всех сущностей.</summary>
public static partial class EmailAddress
{
    public const int MaxLength = 150;

    public static string Normalize(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();

    public static bool IsValid(string? email)
    {
        var normalized = Normalize(email);
        return normalized.Length is > 0 and <= MaxLength && EmailRegex().IsMatch(normalized);
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();
}
