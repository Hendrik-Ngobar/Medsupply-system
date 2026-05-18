using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;

namespace MedsupplySystem.Application.Services;

public interface IDepartmentService
{
    Task<GridResult<DepartmentDto>> GetItemsAsync(GridQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);
    Task<DepartmentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> SaveAsync(DepartmentUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
