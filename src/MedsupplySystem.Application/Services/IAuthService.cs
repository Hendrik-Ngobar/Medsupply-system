using MedsupplySystem.Application.DTOs;

namespace MedsupplySystem.Application.Services;

public interface IAuthService
{
    Task<AuthenticatedUserDto?> ValidateCredentialsAsync(string userName, string password, CancellationToken cancellationToken = default);
    Task<AuthenticatedUserDto?> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);
}
