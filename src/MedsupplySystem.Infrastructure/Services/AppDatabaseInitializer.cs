using Dapper;
using MedsupplySystem.Application.Services;
using MedsupplySystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class AppDatabaseInitializer(IDbConnectionFactory connectionFactory) : IAppDatabaseInitializer
{
    private static readonly Guid AdminUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid SuperAdminRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static readonly Guid AdministrativeToolsMenuId = Guid.Parse("33333333-3333-3333-3333-333333333300");
    private static readonly Guid MasterDataMenuId = Guid.Parse("33333333-3333-3333-3333-333333333301");

    private static readonly (Guid Id, Guid? ParentId, string Code, string Name, string Route, string Icon, int Order)[] Menus =
    [
        (AdministrativeToolsMenuId, null, "ADMIN_TOOLS", "Administrative Tools", "#", "tools", 10),
        (MasterDataMenuId, null, "MASTER_DATA", "Master Data", "#", "database", 20),
        (Guid.Parse("33333333-3333-3333-3333-333333333331"), AdministrativeToolsMenuId, "USERS", "Users", "/users", "person", 10),
        (Guid.Parse("33333333-3333-3333-3333-333333333332"), AdministrativeToolsMenuId, "MENUS", "Menus / Pages", "/menus", "navigation", 20),
        (Guid.Parse("33333333-3333-3333-3333-333333333333"), AdministrativeToolsMenuId, "ROLES", "Roles", "/roles", "shield", 30),
        (Guid.Parse("33333333-3333-3333-3333-333333333334"), MasterDataMenuId, "UNIT_MEASURE", "Unit Measure", "/unit-measures", "ruler", 10),
        (Guid.Parse("33333333-3333-3333-3333-333333333335"), MasterDataMenuId, "ITEM_CATEGORY", "Item Category", "/item-categories", "tag", 20),
        (Guid.Parse("33333333-3333-3333-3333-333333333336"), MasterDataMenuId, "ITEM_TYPE", "Item Type", "/item-types", "box", 30),
        (Guid.Parse("33333333-3333-3333-3333-333333333337"), MasterDataMenuId, "PROCUREMENT_TYPE", "Procurement Type", "/procurement-types", "cart", 40),
        (Guid.Parse("33333333-3333-3333-3333-333333333338"), MasterDataMenuId, "ITEM_MASTER", "Item Master", "/item-master", "cube", 50),
        (Guid.Parse("33333333-3333-3333-3333-333333333339"), MasterDataMenuId, "DEPARTMENT", "Department", "/departments", "organization", 60),
        (Guid.Parse("33333333-3333-3333-3333-333333333340"), MasterDataMenuId, "EMPLOYEE", "Employee", "/employees", "person", 70)
    ];

    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public async Task EnsureCreatedAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(
            """
            CREATE TABLE IF NOT EXISTS app_users (
                id UUID PRIMARY KEY,
                user_name VARCHAR(80) NOT NULL UNIQUE,
                full_name VARCHAR(160) NOT NULL,
                email VARCHAR(160),
                password_hash TEXT NOT NULL,
                photo_path TEXT,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                add_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                updated_date TIMESTAMPTZ
            );

            CREATE TABLE IF NOT EXISTS app_roles (
                id UUID PRIMARY KEY,
                role_name VARCHAR(120) NOT NULL UNIQUE,
                description TEXT,
                is_active BOOLEAN NOT NULL DEFAULT TRUE
            );

            CREATE TABLE IF NOT EXISTS user_roles (
                user_id UUID NOT NULL REFERENCES app_users(id) ON DELETE CASCADE,
                role_id UUID NOT NULL REFERENCES app_roles(id) ON DELETE CASCADE,
                PRIMARY KEY (user_id, role_id)
            );

            CREATE TABLE IF NOT EXISTS app_menus (
                id UUID PRIMARY KEY,
                parent_id UUID REFERENCES app_menus(id) ON DELETE SET NULL,
                menu_code VARCHAR(80) NOT NULL UNIQUE,
                menu_name VARCHAR(160) NOT NULL,
                route VARCHAR(240) NOT NULL,
                icon VARCHAR(80),
                sort_order INTEGER NOT NULL DEFAULT 0,
                is_active BOOLEAN NOT NULL DEFAULT TRUE
            );

            CREATE TABLE IF NOT EXISTS role_menu_permissions (
                role_id UUID NOT NULL REFERENCES app_roles(id) ON DELETE CASCADE,
                menu_id UUID NOT NULL REFERENCES app_menus(id) ON DELETE CASCADE,
                can_retrieve BOOLEAN NOT NULL DEFAULT FALSE,
                can_insert BOOLEAN NOT NULL DEFAULT FALSE,
                can_edit BOOLEAN NOT NULL DEFAULT FALSE,
                can_delete BOOLEAN NOT NULL DEFAULT FALSE,
                can_print BOOLEAN NOT NULL DEFAULT FALSE,
                can_export BOOLEAN NOT NULL DEFAULT FALSE,
                PRIMARY KEY (role_id, menu_id)
            );

            CREATE TABLE IF NOT EXISTS unit_measures (
                id UUID PRIMARY KEY,
                um_code VARCHAR(40) NOT NULL UNIQUE,
                um_name VARCHAR(160) NOT NULL,
                um_description TEXT,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                add_by UUID NOT NULL REFERENCES app_users(id),
                add_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                updated_by UUID REFERENCES app_users(id),
                updated_date TIMESTAMPTZ
            );

            CREATE TABLE IF NOT EXISTS item_categories (
                id UUID PRIMARY KEY,
                code VARCHAR(40) NOT NULL UNIQUE,
                description TEXT NOT NULL,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                created_by UUID NOT NULL REFERENCES app_users(id),
                created_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                updated_by UUID REFERENCES app_users(id),
                updated_date TIMESTAMPTZ
            );

            CREATE TABLE IF NOT EXISTS item_types (
                id UUID PRIMARY KEY,
                code VARCHAR(40) NOT NULL UNIQUE,
                description TEXT NOT NULL,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                created_by UUID NOT NULL REFERENCES app_users(id),
                created_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                updated_by UUID REFERENCES app_users(id),
                updated_date TIMESTAMPTZ
            );

            CREATE TABLE IF NOT EXISTS procurement_types (
                id UUID PRIMARY KEY,
                code VARCHAR(40) NOT NULL UNIQUE,
                description TEXT NOT NULL,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                created_by UUID NOT NULL REFERENCES app_users(id),
                created_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                updated_by UUID REFERENCES app_users(id),
                updated_date TIMESTAMPTZ
            );

            CREATE TABLE IF NOT EXISTS departments (
                id UUID PRIMARY KEY,
                code VARCHAR(40) NOT NULL UNIQUE,
                name VARCHAR(160) NOT NULL,
                description TEXT,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                created_by UUID NOT NULL REFERENCES app_users(id),
                created_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                updated_by UUID REFERENCES app_users(id),
                updated_date TIMESTAMPTZ
            );

            CREATE TABLE IF NOT EXISTS employees (
                id UUID PRIMARY KEY,
                code VARCHAR(40) NOT NULL UNIQUE,
                name VARCHAR(160) NOT NULL,
                department_id UUID REFERENCES departments(id) ON DELETE SET NULL,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                created_by UUID NOT NULL REFERENCES app_users(id),
                created_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                updated_by UUID REFERENCES app_users(id),
                updated_date TIMESTAMPTZ
            );

            CREATE TABLE IF NOT EXISTS item_masters (
                id UUID PRIMARY KEY,
                code VARCHAR(40) NOT NULL UNIQUE,
                description TEXT NOT NULL,
                category_id UUID REFERENCES item_categories(id) ON DELETE SET NULL,
                type_id UUID REFERENCES item_types(id) ON DELETE SET NULL,
                inventory_status VARCHAR(1) NOT NULL DEFAULT 'I' CHECK (inventory_status IN ('I', 'E')),
                unit_measure_id UUID REFERENCES unit_measures(id) ON DELETE SET NULL,
                maximum_stock NUMERIC(18,4) NOT NULL DEFAULT 0,
                reorder_point NUMERIC(18,4) NOT NULL DEFAULT 0,
                minimum_stock NUMERIC(18,4) NOT NULL DEFAULT 0,
                safety_stock NUMERIC(18,4) NOT NULL DEFAULT 0,
                is_active BOOLEAN NOT NULL DEFAULT TRUE,
                created_by UUID NOT NULL REFERENCES app_users(id),
                created_date TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                updated_by UUID REFERENCES app_users(id),
                updated_date TIMESTAMPTZ
            );
            """);

        await SeedAsync(connection);
    }

    private async Task SeedAsync(System.Data.IDbConnection connection)
    {
        await connection.ExecuteAsync(
            """
            INSERT INTO app_roles (id, role_name, description, is_active)
            VALUES (@Id, 'Super Admin', 'Full system access', TRUE)
            ON CONFLICT (id) DO UPDATE
            SET role_name = EXCLUDED.role_name,
                description = EXCLUDED.description,
                is_active = TRUE
            """,
            new { Id = SuperAdminRoleId });

        var admin = new AppUser
        {
            Id = AdminUserId,
            UserName = "admin",
            FullName = "Administrator"
        };
        var passwordHash = _passwordHasher.HashPassword(admin, "medsupply");

        await connection.ExecuteAsync(
            """
            INSERT INTO app_users (id, user_name, full_name, email, password_hash, is_active, add_date)
            VALUES (@Id, 'admin', 'Administrator', 'admin@medsupply.local', @PasswordHash, TRUE, NOW())
            ON CONFLICT (user_name) DO NOTHING
            """,
            new { Id = AdminUserId, PasswordHash = passwordHash });

        await connection.ExecuteAsync(
            """
            INSERT INTO user_roles (user_id, role_id)
            VALUES (@UserId, @RoleId)
            ON CONFLICT (user_id, role_id) DO NOTHING
            """,
            new { UserId = AdminUserId, RoleId = SuperAdminRoleId });

        foreach (var menu in Menus)
        {
            await connection.ExecuteAsync(
                """
                INSERT INTO app_menus (id, parent_id, menu_code, menu_name, route, icon, sort_order, is_active)
                VALUES (@Id, @ParentId, @Code, @Name, @Route, @Icon, @Order, TRUE)
                ON CONFLICT (menu_code) DO UPDATE
                SET parent_id = EXCLUDED.parent_id,
                    menu_name = EXCLUDED.menu_name,
                    route = EXCLUDED.route,
                    icon = EXCLUDED.icon,
                    sort_order = EXCLUDED.sort_order,
                    is_active = TRUE
                """,
                new
                {
                    menu.Id,
                    menu.ParentId,
                    menu.Code,
                    menu.Name,
                    menu.Route,
                    menu.Icon,
                    menu.Order
                });

            await connection.ExecuteAsync(
                """
                INSERT INTO role_menu_permissions
                    (role_id, menu_id, can_retrieve, can_insert, can_edit, can_delete, can_print, can_export)
                VALUES
                    (@RoleId, @MenuId, TRUE, TRUE, TRUE, TRUE, TRUE, TRUE)
                ON CONFLICT (role_id, menu_id)
                DO UPDATE SET
                    can_retrieve = TRUE,
                    can_insert = TRUE,
                    can_edit = TRUE,
                    can_delete = TRUE,
                    can_print = TRUE,
                    can_export = TRUE
                """,
                new { RoleId = SuperAdminRoleId, MenuId = menu.Id });
        }
    }
}
