namespace MedsupplySystem.Infrastructure.Options;

public sealed class FileStorageOptions
{
    public string WebRootPath { get; set; } = string.Empty;
    public string UserPhotoFolder { get; set; } = "uploads/users";
    public long MaxUserPhotoBytes { get; set; } = 2 * 1024 * 1024;
}
