using MedsupplySystem.Application.Services;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class ProcurementTypeService(IDbConnectionFactory connectionFactory)
    : SimpleMasterServiceBase(connectionFactory, "procurement_types"), IProcurementTypeService;
