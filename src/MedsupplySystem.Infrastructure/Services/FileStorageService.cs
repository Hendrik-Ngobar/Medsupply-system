using MedsupplySystem.Application.Services;
using MedsupplySystem.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class FileStorageService(IOptions<FileStorageOptions> options) : IFileStorageService
{
    private static readonly HashSet<string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

    private readonly FileStorageOptions _options = options.Value;

    public async Task<string> SaveUserPhotoAsync(string fileName, string contentType, Stream content, CancellationToken cancellationToken = default)
    {
        if (!AllowedTypes.Contains(contentType))
        {
            throw new InvalidOperationException("Format foto harus JPG, PNG, atau WEBP.");
        }

        if (content.Length > _options.MaxUserPhotoBytes)
        {
            throw new InvalidOperationException("Ukuran foto maksimal 2 MB.");
        }

        var extension = Path.GetExtension(fileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = contentType.Equals("image/png", StringComparison.OrdinalIgnoreCase) ? ".png" : ".jpg";
        }

        var folderPath = Path.Combine(_options.WebRootPath, _options.UserPhotoFolder.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(folderPath);

        var storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(folderPath, storedName);

        await using var output = File.Create(fullPath);
        await content.CopyToAsync(output, cancellationToken);

        return $"/{_options.UserPhotoFolder.Trim('/')}/{storedName}";
    }
}
