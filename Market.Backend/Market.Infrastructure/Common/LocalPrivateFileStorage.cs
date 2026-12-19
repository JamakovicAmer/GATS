using Market.Application.Abstractions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Market.Infrastructure.Common;

/// <summary>
/// <see cref="IPrivateFileStorage"/> on the local disk, in a folder outside wwwroot
/// (setting <c>PrivateFileStorage:RootPath</c>, default <c>App_Data/private</c> under the API's content root).
/// Static file middleware serves only wwwroot, so these files cannot be opened through a URL.
/// <para>The folder holds personal data and is in .gitignore.</para>
/// </summary>
public sealed class LocalPrivateFileStorage : IPrivateFileStorage
{
    private readonly string _rootPath;

    public LocalPrivateFileStorage(IWebHostEnvironment env, IConfiguration configuration)
    {
        var configured = configuration["PrivateFileStorage:RootPath"];
        var root = string.IsNullOrWhiteSpace(configured) ? Path.Combine("App_Data", "private") : configured;
        _rootPath = Path.GetFullPath(Path.Combine(env.ContentRootPath, root));
    }

    public async Task<string> SaveAsync(Stream content, string folder, string extension, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(folder) || !folder.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'))
            throw new ArgumentException("Folder may contain only letters, digits and '-'.", nameof(folder));

        if (extension.Length < 2 || extension[0] != '.' || !extension[1..].All(char.IsAsciiLetterOrDigit))
            throw new ArgumentException("Extension must look like \".pdf\".", nameof(extension));

        Directory.CreateDirectory(Path.Combine(_rootPath, folder));

        // a random name: the file name from the applicant is never used on the disk
        var key = $"{folder}/{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

        await using (var file = new FileStream(ToFullPath(key), FileMode.CreateNew, FileAccess.Write))
        {
            await content.CopyToAsync(file, ct);
        }

        return key;
    }

    public Stream OpenRead(string key) =>
        new FileStream(ToFullPath(key), FileMode.Open, FileAccess.Read, FileShare.Read);

    public Task DeleteAsync(string key, CancellationToken ct = default)
    {
        var fullPath = ToFullPath(key);
        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }

    /// <summary>A key that points outside the root (e.g. with "..") is rejected, so a tampered value reads nothing else.</summary>
    private string ToFullPath(string key)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, key));
        if (!fullPath.StartsWith(_rootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("The key does not point inside the private storage.", nameof(key));

        return fullPath;
    }
}
