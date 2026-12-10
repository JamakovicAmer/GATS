namespace Market.Application.Modules.Licensing.Licenses.Queries.RefundPreview;

/// <summary>What the company would get back if it cancelled the current license now (for the confirmation dialog).</summary>
public sealed class GetRefundPreviewQuery : IRequest<GetRefundPreviewQueryDto>;
