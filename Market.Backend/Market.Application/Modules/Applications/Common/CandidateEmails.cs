using System.Net;

namespace Market.Application.Modules.Applications.Common;

/// <summary>Kinds of emails a candidate receives from the company.</summary>
public enum CandidateEmailKind
{
    ApplicationReceived = 1,
    Hired = 2,
    Rejected = 3
}

/// <summary>
/// Emails to candidates: default texts (Bosnian, the candidates read them) and rendering of a template.
/// A template is plain text with the placeholders {ime}, {oglas} and {firma}; the company can change the text
/// in its settings (#34), the subject stays fixed.
/// </summary>
public static class CandidateEmails
{
    public const string FirstNamePlaceholder = "{ime}";
    public const string JobTitlePlaceholder = "{oglas}";
    public const string CompanyNamePlaceholder = "{firma}";

    public const string DefaultApplicationReceived =
        "Poštovani/poštovana {ime},\n\n" +
        "Vaša prijava na oglas {oglas} je zaprimljena. Firma {firma} će pregledati Vašu prijavu i javiti Vam se emailom.\n\n" +
        "Srdačan pozdrav,\n{firma}";

    public const string DefaultHired =
        "Poštovani/poštovana {ime},\n\n" +
        "Izabrani ste za posao {oglas}. Kontaktirat ćemo Vas u vezi s datumom početka rada.\n\n" +
        "Srdačan pozdrav,\n{firma}";

    public const string DefaultRejected =
        "Poštovani/poštovana {ime},\n\n" +
        "Zahvaljujemo na prijavi na oglas {oglas}. Nakon pregleda prijava odlučili smo da u daljnji postupak uključimo druge kandidate.\n\n" +
        "Srdačan pozdrav,\n{firma}";

    public static string DefaultTemplate(CandidateEmailKind kind) => kind switch
    {
        CandidateEmailKind.ApplicationReceived => DefaultApplicationReceived,
        CandidateEmailKind.Hired => DefaultHired,
        CandidateEmailKind.Rejected => DefaultRejected,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    public static string Subject(CandidateEmailKind kind, string jobTitle) => kind switch
    {
        CandidateEmailKind.ApplicationReceived => $"Prijava na oglas {jobTitle}",
        CandidateEmailKind.Hired or CandidateEmailKind.Rejected => $"Odluka o prijavi na oglas {jobTitle}",
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    /// <summary>
    /// Fills the placeholders and turns the plain text into HTML. The template and the values are HTML-encoded,
    /// so neither a company nor an applicant can put markup into the email.
    /// </summary>
    public static string RenderHtml(string template, string firstName, string jobTitle, string companyName)
    {
        var html = WebUtility.HtmlEncode(template.Replace("\r\n", "\n"))
            .Replace(WebUtility.HtmlEncode(FirstNamePlaceholder), WebUtility.HtmlEncode(firstName))
            .Replace(WebUtility.HtmlEncode(JobTitlePlaceholder), WebUtility.HtmlEncode(jobTitle))
            .Replace(WebUtility.HtmlEncode(CompanyNamePlaceholder), WebUtility.HtmlEncode(companyName));

        return "<p>" + html.Replace("\n\n", "</p><p>").Replace("\n", "<br>") + "</p>";
    }
}
