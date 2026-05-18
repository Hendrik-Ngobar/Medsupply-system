namespace MedsupplySystem.Application.Services;

public interface IFileStorageService
{
    Task<string> SaveUserPhotoAsync(string fileName, string contentType, Stream content, CancellationToken cancellationToken = default);
}
