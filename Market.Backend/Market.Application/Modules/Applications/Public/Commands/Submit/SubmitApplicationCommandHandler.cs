using FluentValidation.Results;
using Market.Application.Modules.Applications.Common;
using Market.Application.Modules.Companies.Settings.Common;
using Market.Application.Modules.Jobs.Public.Common;
using Microsoft.Extensions.Logging;
using Market.Domain.Entities.Applications;
using Market.Domain.Entities.Jobs;

namespace Market.Application.Modules.Applications.Public.Commands.Submit;

public sealed class SubmitApplicationCommandHandler(
    IAppDbContext ctx,
    IPrivateFileStorage storage,
    IEmailSender emailSender,
    TimeProvider time,
    ILogger<SubmitApplicationCommandHandler> logger)
    : IRequestHandler<SubmitApplicationCommand, SubmitApplicationCommandDto>
{
    /// <summary>Every PDF file starts with these bytes ("%PDF-").</summary>
    private static readonly byte[] PdfSignature = "%PDF-"u8.ToArray();

    public async Task<SubmitApplicationCommandDto> Handle(SubmitApplicationCommand request, CancellationToken ct)
    {
        var nowUtc = time.GetUtcNow().UtcDateTime;

        // the same rule as the public page: published, deadline not passed, active company with a valid license
        var post = await PublicJobPosts.Visible(ctx, nowUtc)
            .Where(p => p.PublicToken == request.JobToken)
            .Select(p => new
            {
                p.Id,
                p.CompanyId,
                p.Title,
                CompanyName = p.Company!.Name,
                AppliedStageId = p.Stages
                    .Where(s => s.StageType == PipelineStageType.Applied)
                    .Select(s => (int?)s.Id)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException("Oglas nije pronađen ili nije više otvoren za prijave.");

        // every post gets the system stages when it is created (#17), so a missing Applied stage is a bug
        var appliedStageId = post.AppliedStageId
            ?? throw new InvalidOperationException($"Job post {post.Id} has no Applied stage.");

        if (!await ctx.Cities.AnyAsync(c => c.Id == request.CityId, ct))
            throw new MarketNotFoundException($"Grad (ID={request.CityId}) nije pronađen.");

        if (!await ctx.Currencies.AnyAsync(c => c.Id == request.DesiredSalaryCurrencyId && c.IsEnabled, ct))
            throw new MarketNotFoundException($"Valuta (ID={request.DesiredSalaryCurrencyId}) nije pronađena.");

        // anonymous request: no current company, so the tenant filter is switched off and the company is named
        var email = request.Email.Trim().ToLowerInvariant();
        var applicant = await ctx.Applicants
            .IgnoreQueryFilters([QueryFilters.Tenant])
            .FirstOrDefaultAsync(a => a.CompanyId == post.CompanyId && a.Email == email, ct);

        if (applicant is not null)
        {
            var alreadyApplied = await ctx.Applications
                .IgnoreQueryFilters([QueryFilters.Tenant])
                .AnyAsync(a => a.ApplicantId == applicant.Id && a.JobPostId == post.Id, ct);

            if (alreadyApplied)
                throw new MarketConflictException("Već ste se prijavili na ovaj oglas s ovom email adresom.");
        }

        var cv = request.Cv!;
        await EnsurePdfAsync(cv, ct);

        // the newest data the person sent replaces the old one (e.g. a new phone number)
        applicant ??= new ApplicantEntity { CompanyId = post.CompanyId, Email = email };
        applicant.FirstName = request.FirstName.Trim();
        applicant.LastName = request.LastName.Trim();
        applicant.Phone = request.Phone.Trim();
        applicant.CityId = request.CityId;
        applicant.LinkedInUrl = Normalize(request.LinkedInUrl);
        applicant.PortfolioUrl = Normalize(request.PortfolioUrl);

        var cvKey = await storage.SaveAsync(cv.Content, "cvs", ".pdf", ct);

        var application = new ApplicationEntity
        {
            CompanyId = post.CompanyId,
            JobPostId = post.Id,
            CurrentStageId = appliedStageId,
            CoverLetter = request.CoverLetter.Trim(),
            DesiredSalaryMin = request.DesiredSalaryMin,
            DesiredSalaryMax = request.DesiredSalaryMax,
            DesiredSalaryCurrencyId = request.DesiredSalaryCurrencyId,
            AvailableFrom = request.AvailableFrom,
            CvFilePath = cvKey,
            CvFileName = SafeFileName(cv.FileName),
            CvFileSizeBytes = cv.Length,
            GdprConsentAtUtc = nowUtc,
            AppliedAtUtc = nowUtc
        };

        // first row of the stage history: no previous stage and no team member (the applicant applied)
        application.StageHistory.Add(new ApplicationStageHistoryEntity
        {
            CompanyId = post.CompanyId,
            ToStageId = appliedStageId,
            ChangedAtUtc = nowUtc
        });

        applicant.Applications.Add(application);

        if (applicant.Id == 0)
            ctx.Applicants.Add(applicant);

        try
        {
            await ctx.SaveChangesAsync(ct);
        }
        catch
        {
            // the row was not saved, so the file would be left without an owner
            await storage.DeleteAsync(cvKey, CancellationToken.None);
            throw;
        }

        await SendConfirmationAsync(application.Id, post.CompanyId, applicant.Email, applicant.FirstName, post.Title, post.CompanyName);

        return new SubmitApplicationCommandDto
        {
            JobTitle = post.Title,
            CompanyName = post.CompanyName,
            AppliedAtUtc = nowUtc
        };
    }

    /// <summary>
    /// Confirmation to the applicant (#22). The application is already saved, so a mail server problem
    /// is only logged: the applicant still gets the success page and the company sees the application.
    /// </summary>
    private async Task SendConfirmationAsync(int applicationId, int companyId, string email, string firstName, string jobTitle, string companyName)
    {
        try
        {
            // the company's own text from the settings (#34), or the default one
            var template = await CompanySettingsReader.GetEmailTemplateAsync(
                ctx, companyId, CandidateEmailKind.ApplicationReceived, CancellationToken.None);
            var html = CandidateEmails.RenderHtml(template, firstName, jobTitle, companyName);

            // CancellationToken.None: the email must go out even if the browser closed the request after the save
            await emailSender.SendAsync(
                email, CandidateEmails.Subject(CandidateEmailKind.ApplicationReceived, jobTitle), html, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Confirmation email for application {ApplicationId} was not sent.", applicationId);
        }
    }

    /// <summary>
    /// The extension and the browser's content type can be changed by anyone, so the first bytes are checked too.
    /// </summary>
    private static async Task EnsurePdfAsync(UploadedFile cv, CancellationToken ct)
    {
        var header = new byte[PdfSignature.Length];
        var read = await cv.Content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);

        if (read < header.Length || !header.AsSpan().SequenceEqual(PdfSignature))
            throw new ValidationException([new ValidationFailure(nameof(SubmitApplicationCommand.Cv), "CV mora biti PDF fajl.")]);

        if (cv.Content.CanSeek)
            cv.Content.Position = 0;
        else
            throw new InvalidOperationException("The CV stream must support seeking.");
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>Only the name part, cut to the column length (the path from the user's computer is dropped).</summary>
    private static string SafeFileName(string fileName)
    {
        var name = Path.GetFileName(fileName.Replace('\\', '/'));
        if (string.IsNullOrWhiteSpace(name))
            name = "cv.pdf";

        return name.Length <= ApplicationEntity.Constraints.CvFileNameMaxLength
            ? name
            : name[^ApplicationEntity.Constraints.CvFileNameMaxLength..];
    }
}
