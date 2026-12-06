using System.Globalization;
using System.Text;

namespace Market.Application.Common;

/// <summary>
/// Turns a display name into a URL-friendly slug, e.g. "Čelik d.o.o. Mostar" → "celik-d-o-o-mostar".
/// </summary>
public static class SlugGenerator
{
    /// <summary>
    /// Lower case ASCII letters and digits separated by single dashes, without dashes at the ends.
    /// Letters with diacritics lose them (č → c, š → s); "đ" becomes "dj", as in local transliteration.
    /// Returns an empty string when nothing usable is left (e.g. "!!!").
    /// </summary>
    public static string Generate(string? text, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        // "đ" has no decomposed form, so FormD below would not remove its stroke.
        var normalized = text.Trim().ToLowerInvariant()
            .Replace("đ", "dj")
            .Normalize(NormalizationForm.FormD);

        var slug = new StringBuilder(normalized.Length);
        var pendingDash = false;

        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                continue; // the accent part of "č" after FormD

            if (char.IsAsciiLetterOrDigit(c))
            {
                if (pendingDash && slug.Length > 0)
                    slug.Append('-');

                slug.Append(c);
                pendingDash = false;
            }
            else
            {
                pendingDash = true;
            }
        }

        var result = slug.ToString();
        return result.Length <= maxLength ? result : result[..maxLength].TrimEnd('-');
    }

    /// <summary>
    /// First free variant of <paramref name="baseSlug"/>: "acme", then "acme-2", "acme-3"...
    /// The suffix always fits into <paramref name="maxLength"/>.
    /// </summary>
    public static string MakeUnique(string baseSlug, IReadOnlySet<string> takenSlugs, int maxLength)
    {
        if (!takenSlugs.Contains(baseSlug))
            return baseSlug;

        for (var n = 2; ; n++)
        {
            var suffix = $"-{n}";
            var head = baseSlug.Length + suffix.Length <= maxLength
                ? baseSlug
                : baseSlug[..(maxLength - suffix.Length)].TrimEnd('-');

            var candidate = head + suffix;
            if (!takenSlugs.Contains(candidate))
                return candidate;
        }
    }
}
