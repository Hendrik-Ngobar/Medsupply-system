namespace MedsupplySystem.Application.Services;

public interface IAppDatabaseInitializer
{
    Task EnsureCreatedAsync(CancellationToken cancellationToken = default);
}
