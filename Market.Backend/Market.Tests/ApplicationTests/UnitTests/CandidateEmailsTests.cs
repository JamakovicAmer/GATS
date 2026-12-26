using Market.Application.Modules.Applications.Common;

namespace Market.Tests.ApplicationTests.UnitTests;

/// <summary>Rendering of candidate email templates (placeholders, paragraphs, HTML encoding).</summary>
public class CandidateEmailsTests
{
    [Fact]
    public void Placeholders_AreFilled_AndParagraphsBecomeHtml()
    {
        var html = CandidateEmails.RenderHtml("Zdravo {ime},\n\nOglas: {oglas}\n{firma}", "Amer", "Disponent", "Bosna Logistika");

        Assert.Equal("<p>Zdravo Amer,</p><p>Oglas: Disponent<br>Bosna Logistika</p>", html);
    }

    [Fact]
    public void MarkupInTheTemplateOrInTheValues_IsEncoded()
    {
        var html = CandidateEmails.RenderHtml("<b>{ime}</b>", "<script>x</script>", "a", "b");

        Assert.Equal("<p>&lt;b&gt;&lt;script&gt;x&lt;/script&gt;&lt;/b&gt;</p>", html);
    }

    [Theory]
    [InlineData(CandidateEmailKind.ApplicationReceived)]
    [InlineData(CandidateEmailKind.Hired)]
    [InlineData(CandidateEmailKind.Rejected)]
    public void DefaultTemplates_UseAllPlaceholders(CandidateEmailKind kind)
    {
        var template = CandidateEmails.DefaultTemplate(kind);

        Assert.Contains(CandidateEmails.FirstNamePlaceholder, template);
        Assert.Contains(CandidateEmails.JobTitlePlaceholder, template);
        Assert.Contains(CandidateEmails.CompanyNamePlaceholder, template);
    }
}
