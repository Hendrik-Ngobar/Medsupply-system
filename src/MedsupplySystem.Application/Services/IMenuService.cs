using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;

namespace MedsupplySystem.Application.Services;

public interface IMenuService
{
    Task<GridResult<MenuDto>> GetMenusAsync(GridQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MenuDto>> GetAllMenusAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MenuDto>> GetAuthorizedMenuTreeAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ButtonPermission> GetPermissionForRouteAsync(Guid userId, string route, CancellationToken cancellationToken = default);
    Task<MenuDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> SaveAsync(MenuUpsertRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
