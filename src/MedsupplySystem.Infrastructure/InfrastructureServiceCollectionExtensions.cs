using MedsupplySystem.Application.Services;
using MedsupplySystem.Infrastructure.Data;
using MedsupplySystem.Infrastructure.Options;
using MedsupplySystem.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MedsupplySystem.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddMedsupplyInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<FileStorageOptions>? configureFileStorage = null)
    {
        services.Configure<FileStorageOptions>(options => configureFileStorage?.Invoke(options));
        services.AddScoped<IDbConnectionFactory, PostgresConnectionFactory>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUnitMeasureService, UnitMeasureService>();
        services.AddScoped<IItemCategoryService, ItemCategoryService>();
        services.AddScoped<IItemTypeService, ItemTypeService>();
        services.AddScoped<IProcurementTypeService, ProcurementTypeService>();
        services.AddScoped<IItemMasterService, ItemMasterService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IExcelExportService, ExcelExportService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<IAppDatabaseInitializer, AppDatabaseInitializer>();
        return services;
    }
}
