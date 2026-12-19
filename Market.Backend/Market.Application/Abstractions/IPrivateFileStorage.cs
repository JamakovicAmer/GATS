namespace Market.Application.Abstractions;

/// <summary>
/// Stores files that must not be public (applicants' CVs). Unlike <see cref="IFileStorage"/>, the files are kept
/// outside the web root, so there is no URL for them: they are read only through an authorized endpoint.
/// </summary>
public interface IPrivateFileStorage
{
    /// <summary>
    /// Saves <paramref name="content"/> under a random name in <paramref name="folder"/> and returns its key,
    /// e.g. <c>cvs/3f2a…9c.pdf</c>. The key is stored in the database; it is not a URL.
    /// </summary>
    Task<string> SaveAsync(Stream content, string folder, string extension, CancellationToken ct = default);

    /// <summary>Opens a saved file for reading; a missing file → <see cref="FileNotFoundException"/>.</summary>
    Stream OpenRead(string key);

    /// <summary>Deletes a saved file; a missing file is ignored.</summary>
    Task DeleteAsync(string key, CancellationToken ct = default);
}
