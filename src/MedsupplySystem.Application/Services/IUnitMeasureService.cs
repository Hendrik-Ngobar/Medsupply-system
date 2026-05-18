using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;

namespace MedsupplySystem.Application.Services;

public interface IUnitMeasureService
{
    Task<GridResult<UnitMeasureDto>> GetUnitMeasuresAsync(GridQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LookupDto>> GetLookupAsync(CancellationToken cancellationToken = default);
    Task<UnitMeasureDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> SaveAsync(UnitMeasureUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
