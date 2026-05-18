using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;

namespace MedsupplySystem.Application.Services;

public interface IEmployeeService
{
    Task<GridResult<EmployeeDto>> GetItemsAsync(GridQuery query, CancellationToken cancellationToken = default);
    Task<EmployeeDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> SaveAsync(EmployeeUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
