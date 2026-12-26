using Market.Application.Modules.Applications.Common;
using Market.Application.Modules.Companies.Settings.Queries.Get;
using Market.Domain.Entities.Companies;
using System.Net;
using System.Net.Http.Json;
using static Market.Tests.ApplicationTests.ApplicationTestHelper;

namespace Market.Tests.CompanyTests.IntegrationTests;

/// <summary>
/// Company settings (/Companies/settings): defaults until the first save, Owner saves, the confirmation email
/// uses the company's own template.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class CompanySettingsIntegrationTests
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public CompanySettingsIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private static object Settings(int currencyId = 2, string received = "Hvala, {ime}! Prijava na {oglas} je stigla firmi {firma}.") => new
    {
        DefaultCurrencyId = currencyId,
        ApplicationReceivedEmailTemplate = received,
        HiredEmailTemplate = CandidateEmails.DefaultHired,
        RejectedEmailTemplate = CandidateEmails.DefaultRejected
    };

    [Fact]
    public async Task NewCompany_GetsDefaults_AndOwnerSavesOwnSettings()
    {
        var (owner, _, _, _) = await PublishedPostAsync(_factory);

        var before = (await owner.GetFromJsonAsync<GetCompanySettingsQueryDto>("/Companies/settings"))!;
        Assert.Equal(HttpStatusCode.NoContent, (await owner.PutAsJsonAsync("/Companies/settings", Settings())).StatusCode);
        var after = (await owner.GetFromJsonAsync<GetCompanySettingsQueryDto>("/Companies/settings"))!;

        Assert.Equal(1, before.DefaultCurrencyId);
        Assert.Equal(CandidateEmails.DefaultApplicationReceived, before.ApplicationReceivedEmailTemplate);
        Assert.Equal(2, after.DefaultCurrencyId);
        Assert.StartsWith("Hvala, {ime}!", after.ApplicationReceivedEmailTemplate);
        Assert.Equal(CandidateEmails.DefaultApplicationReceived, after.DefaultApplicationReceivedEmailTemplate);
    }

    [Fact]
    public async Task OnlyTheOwnerSaves_AndInvalidValuesAreRefused()
    {
        var (owner, companyId, _, _) = await PublishedPostAsync(_factory);
        var recruiter = await MemberAsync(_factory, companyId, CompanyRole.Recruiter);

        Assert.Equal(HttpStatusCode.OK, (await recruiter.GetAsync("/Companies/settings")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await recruiter.PutAsJsonAsync("/Companies/settings", Settings())).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await owner.PutAsJsonAsync("/Companies/settings", Settings(received: "  "))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest,
            (await owner.PutAsJsonAsync("/Companies/settings", Settings(received: new string('a', 4001)))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await owner.PutAsJsonAsync("/Companies/settings", Settings(currencyId: 999))).StatusCode);
    }

    [Fact]
    public async Task ConfirmationEmail_UsesTheCompanyTemplate()
    {
        var (owner, _, _, token) = await PublishedPostAsync(_factory);
        await owner.PutAsJsonAsync("/Companies/settings", Settings());
        var email = $"amar.{Guid.NewGuid():N}@example.com";

        await ApplyAsync(_factory.CreateClient(), token, Form(email: email));

        var sent = Assert.Single(_factory.Emails.SentTo(email));
        Assert.Contains("Hvala, Amer! Prijava na Senior .NET developer je stigla firmi", sent.HtmlBody);
    }
}
