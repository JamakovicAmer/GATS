namespace Market.Application.Modules.Applications.Details.Queries.DownloadCv;

public sealed class DownloadCvQueryHandler(IAppDbContext ctx, ICurrentTenantService tenant, IPrivateFileStorage storage)
    : IRequestHandler<DownloadCvQuery, DownloadCvResult>
{
    public async Task<DownloadCvResult> Handle(DownloadCvQuery request, CancellationToken ct)
    {
        await tenant.RequireMembershipAsync(ct);

        // the tenant filter is the access check: another company gets 404, not the file
        var cv = await ctx.Applications
            .AsNoTracking()
            .Where(a => a.Id == request.ApplicationId)
            .Select(a => new { a.CvFilePath, a.CvFileName })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Prijava (ID={request.ApplicationId}) nije pronađena.");

        try
        {
            return new DownloadCvResult(storage.OpenRead(cv.CvFilePath), cv.CvFileName);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            throw new MarketNotFoundException("CV se ne može preuzeti.");
        }
    }
}
