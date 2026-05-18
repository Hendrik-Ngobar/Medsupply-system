using Dapper;
using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;
using MedsupplySystem.Application.Services;
using MedsupplySystem.Infrastructure.Data;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class MenuService(IDbConnectionFactory connectionFactory) : IMenuService
{
    private static readonly IReadOnlyDictionary<string, string> Columns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["MenuCode"] = "m.menu_code",
        ["MenuName"] = "m.menu_name",
        ["Route"] = "m.route",
        ["SortOrder"] = "m.sort_order",
        ["IsActive"] = "m.is_active"
    };

    private static readonly IReadOnlyList<string> SearchColumns = ["m.menu_code", "m.menu_name", "m.route"];

    public async Task<GridResult<MenuDto>> GetMenusAsync(GridQuery query, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var (whereSql, orderSql, parameters) = GridSqlBuilder.Build(query, Columns, "COALESCE(p.menu_name, ''), m.sort_order, m.menu_name", SearchColumns);

        var count = await connection.ExecuteScalarAsync<int>(
            $"""
            SELECT COUNT(*)
            FROM app_menus m
            LEFT JOIN app_menus p ON p.id = m.parent_id
            {whereSql}
            """,
            parameters);

        var rows = (await connection.QueryAsync<MenuDto>(
            GridSqlBuilder.PagedSql(
                """
                SELECT m.id AS Id,
                       m.parent_id AS ParentId,
                       m.menu_code AS MenuCode,
                       m.menu_name AS MenuName,
                       m.route AS Route,
                       m.icon AS Icon,
                       m.sort_order AS SortOrder,
                       m.is_active AS IsActive
                """,
                """
                FROM app_menus m
                LEFT JOIN app_menus p ON p.id = m.parent_id
                """,
                whereSql,
                orderSql),
            parameters)).ToList();

        return new GridResult<MenuDto>(rows, count);
    }

    public async Task<IReadOnlyList<MenuDto>> GetAllMenusAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return (await connection.QueryAsync<MenuDto>(
            """
            SELECT id AS Id,
                   parent_id AS ParentId,
                   menu_code AS MenuCode,
                   menu_name AS MenuName,
                   route AS Route,
                   icon AS Icon,
                   sort_order AS SortOrder,
                   is_active AS IsActive
            FROM app_menus
            ORDER BY sort_order, menu_name
            """)).ToList();
    }

    public async Task<IReadOnlyList<MenuDto>> GetAuthorizedMenuTreeAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var rows = (await connection.QueryAsync<MenuDto>(
            """
            WITH RECURSIVE permitted_menus AS (
                SELECT DISTINCT m.id,
                       m.parent_id,
                       m.menu_code,
                       m.menu_name,
                       m.route,
                       m.icon,
                       m.sort_order,
                       m.is_active
                FROM app_menus m
                INNER JOIN role_menu_permissions p ON p.menu_id = m.id
                INNER JOIN user_roles ur ON ur.role_id = p.role_id
                WHERE ur.user_id = @UserId
                  AND m.is_active = TRUE
                  AND p.can_retrieve = TRUE
                UNION
                SELECT parent.id,
                       parent.parent_id,
                       parent.menu_code,
                       parent.menu_name,
                       parent.route,
                       parent.icon,
                       parent.sort_order,
                       parent.is_active
                FROM app_menus parent
                INNER JOIN permitted_menus child ON child.parent_id = parent.id
                WHERE parent.is_active = TRUE
            )
            SELECT DISTINCT m.id AS Id,
                   m.parent_id AS ParentId,
                   m.menu_code AS MenuCode,
                   m.menu_name AS MenuName,
                   m.route AS Route,
                   m.icon AS Icon,
                   m.sort_order AS SortOrder,
                   m.is_active AS IsActive
            FROM permitted_menus m
            ORDER BY m.sort_order, m.menu_name
            """,
            new { UserId = userId })).ToList();

        return BuildTree(rows);
    }

    public async Task<ButtonPermission> GetPermissionForRouteAsync(Guid userId, string route, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(route) || route == "/")
        {
            return ButtonPermission.Full;
        }

        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var permission = await connection.QuerySingleOrDefaultAsync<ButtonPermission>(
            """
            SELECT COALESCE(BOOL_OR(p.can_retrieve), FALSE) AS CanRetrieve,
                   COALESCE(BOOL_OR(p.can_insert), FALSE) AS CanInsert,
                   COALESCE(BOOL_OR(p.can_edit), FALSE) AS CanEdit,
                   COALESCE(BOOL_OR(p.can_delete), FALSE) AS CanDelete,
                   COALESCE(BOOL_OR(p.can_print), FALSE) AS CanPrint,
                   COALESCE(BOOL_OR(p.can_export), FALSE) AS CanExport
            FROM app_menus m
            INNER JOIN role_menu_permissions p ON p.menu_id = m.id
            INNER JOIN user_roles ur ON ur.role_id = p.role_id
            WHERE ur.user_id = @UserId AND LOWER(m.route) = LOWER(@Route)
            """,
            new { UserId = userId, Route = route });

        return permission ?? ButtonPermission.None;
    }

    public async Task<MenuDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<MenuDto>(
            """
            SELECT id AS Id,
                   parent_id AS ParentId,
                   menu_code AS MenuCode,
                   menu_name AS MenuName,
                   route AS Route,
                   icon AS Icon,
                   sort_order AS SortOrder,
                   is_active AS IsActive
            FROM app_menus
            WHERE id = @Id
            """,
            new { Id = id });
    }

    public async Task<Guid> SaveAsync(MenuUpsertRequest request, CancellationToken cancellationToken = default)
    {
        Validate(request);
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var id = request.Id.GetValueOrDefault(Guid.NewGuid());

        if (request.Id is null)
        {
            await connection.ExecuteAsync(
                """
                INSERT INTO app_menus (id, parent_id, menu_code, menu_name, route, icon, sort_order, is_active)
                VALUES (@Id, @ParentId, @MenuCode, @MenuName, @Route, @Icon, @SortOrder, @IsActive)
                """,
                new
                {
                    Id = id,
                    request.ParentId,
                    MenuCode = request.MenuCode.Trim(),
                    MenuName = request.MenuName.Trim(),
                    Route = NormalizeRoute(request.Route),
                    Icon = NormalizeNullable(request.Icon),
                    request.SortOrder,
                    request.IsActive
                });
        }
        else
        {
            await connection.ExecuteAsync(
                """
                UPDATE app_menus
                SET parent_id = @ParentId,
                    menu_code = @MenuCode,
                    menu_name = @MenuName,
                    route = @Route,
                    icon = @Icon,
                    sort_order = @SortOrder,
                    is_active = @IsActive
                WHERE id = @Id
                """,
                new
                {
                    Id = id,
                    request.ParentId,
                    MenuCode = request.MenuCode.Trim(),
                    MenuName = request.MenuName.Trim(),
                    Route = NormalizeRoute(request.Route),
                    Icon = NormalizeNullable(request.Icon),
                    request.SortOrder,
                    request.IsActive
                });
        }

        return id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("DELETE FROM app_menus WHERE id = @Id", new { Id = id });
    }

    private static IReadOnlyList<MenuDto> BuildTree(IReadOnlyList<MenuDto> rows)
    {
        var lookup = rows.ToDictionary(menu => menu.Id);
        foreach (var menu in rows)
        {
            menu.Children = [];
        }

        var roots = new List<MenuDto>();
        foreach (var menu in rows.OrderBy(menu => menu.SortOrder).ThenBy(menu => menu.MenuName))
        {
            if (menu.ParentId is not null && lookup.TryGetValue(menu.ParentId.Value, out var parent))
            {
                parent.Children.Add(menu);
            }
            else
            {
                roots.Add(menu);
            }
        }

        return roots;
    }

    private static void Validate(MenuUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.MenuCode))
        {
            throw new InvalidOperationException("Kode menu wajib diisi.");
        }

        if (string.IsNullOrWhiteSpace(request.MenuName))
        {
            throw new InvalidOperationException("Nama menu wajib diisi.");
        }

        if (string.IsNullOrWhiteSpace(request.Route))
        {
            throw new InvalidOperationException("Route menu wajib diisi.");
        }
    }

    private static string NormalizeRoute(string route) => route.Trim().StartsWith('/') ? route.Trim() : $"/{route.Trim()}";
    private static string? NormalizeNullable(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
