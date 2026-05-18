using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;

namespace MedsupplySystem.Application.Services;

public interface IUserService
{
    Task<GridResult<UserDto>> GetUsersAsync(GridQuery query, CancellationToken cancellationToken = default);
    Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> SaveAsync(UserUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default);
    Task UpdatePhotoAsync(Guid userId, string photoPath, Guid actorId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
