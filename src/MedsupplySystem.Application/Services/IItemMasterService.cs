using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;

namespace MedsupplySystem.Application.Services;

public interface IItemMasterService
{
    Task<GridResult<ItemMasterDto>> GetItemsAsync(GridQuery query, CancellationToken cancellationToken = default);
    Task<ItemMasterDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> SaveAsync(ItemMasterUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
