namespace Market.Application.Modules.Applications.Details.Queries.DownloadCv;

/// <summary>The CV of an application, only for members of the company that received it.</summary>
public sealed class DownloadCvQuery : IRequest<DownloadCvResult>
{
    public required int ApplicationId { get; init; }
}

/// <summary>Open stream of the PDF; the caller (controller) disposes it after sending.</summary>
public sealed record DownloadCvResult(Stream Content, string FileName);
