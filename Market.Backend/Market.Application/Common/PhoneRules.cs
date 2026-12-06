using System.Text.RegularExpressions;

namespace Market.Application.Common;

/// <summary>
/// Phone number rule shared by every validator that accepts a phone number (register, update profile),
/// so the rule is defined in one place.
/// </summary>
public static partial class PhoneRules
{
    public const int MinDigits = 6;

    public const int MaxDigits = 15; // E.164 allows at most 15 digits

    /// <summary>
    /// Optional: empty or null is allowed. Otherwise an optional leading "+", then digits that may be grouped
    /// with spaces, "/", "-" or parentheses (e.g. "+387 61 123 456", "061/123-456"), and 6 to 15 digits in total.
    /// Usage: <c>RuleFor(x => x.Phone).ValidOptionalPhone();</c>
    /// </summary>
    public static IRuleBuilderOptions<T, string?> ValidOptionalPhone<T>(this IRuleBuilderInitial<T, string?> rule)
    {
        return rule
            .Cascade(CascadeMode.Stop)
            .MaximumLength(MarketUserEntity.Constraints.PhoneMaxLength)
            .WithMessage($"Telefon može imati najviše {MarketUserEntity.Constraints.PhoneMaxLength} znakova.")
            .Must(BeValidPhone)
            .WithMessage("Telefon nije ispravan (npr. +387 61 123 456).");
    }

    public static bool BeValidPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return true;

        var trimmed = phone.Trim();
        if (!AllowedCharacters().IsMatch(trimmed))
            return false;

        var digits = trimmed.Count(char.IsAsciiDigit);
        return digits is >= MinDigits and <= MaxDigits;
    }

    [GeneratedRegex(@"^\+?[0-9 ()/\-]+$")]
    private static partial Regex AllowedCharacters();
}
