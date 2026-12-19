namespace Market.Application.Common;

/// <summary>
/// A file sent in a request, without a dependency on ASP.NET (the controller maps IFormFile to this).
/// </summary>
/// <param name="FileName">Name on the sender's computer; used only for display, never as a path.</param>
/// <param name="ContentType">MIME type sent by the browser (not trusted on its own).</param>
/// <param name="Length">Size in bytes.</param>
/// <param name="Content">The file content.</param>
public sealed record UploadedFile(string FileName, string? ContentType, long Length, Stream Content);
