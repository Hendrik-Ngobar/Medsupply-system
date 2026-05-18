using MedsupplySystem.Application.Services;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class ItemCategoryService(IDbConnectionFactory connectionFactory)
    : SimpleMasterServiceBase(connectionFactory, "item_categories"), IItemCategoryService;
