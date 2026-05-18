using MedsupplySystem.Application.Services;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class ItemTypeService(IDbConnectionFactory connectionFactory)
    : SimpleMasterServiceBase(connectionFactory, "item_types"), IItemTypeService;
