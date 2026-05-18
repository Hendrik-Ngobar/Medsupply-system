using Dapper;
using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;
using MedsupplySystem.Application.Services;
using MedsupplySystem.Infrastructure.Data;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class RoleService(IDbConnectionFactory connectionFactory) : IRoleService
{
    private static readonly IReadOnlyDictionary<string, string> Columns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["RoleName"] = "role_name",
        ["Description"] = "description",
        ["IsActive"] = "is_active"
    };

    private static readonly IReadOnlyList<string> SearchColumns = ["role_name", "description"];

    public async Task<GridResult<RoleDto>> GetRolesAsync(GridQuery query, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var (whereSql, orderSql, parameters) = GridSqlBuilder.Build(query, Columns, "role_name ASC", SearchColumns);

        var count = await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM app_roles {whereSql}", parameters);
        var rows = (await connection.QueryAsync<RoleDto>(
            GridSqlBuilder.PagedSql(
                """
                SELECT id AS Id,
                       role_name AS RoleName,
                       description AS Description,
                       is_active AS IsActive
                """,
                "FROM app_roles",
                whereSql,
                orderSql),
            parameters)).ToList();

        return new GridResult<RoleDto>(rows, count);
    }

    public async Task<IReadOnlyList<RoleDto>> GetAllRolesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return (await connection.QueryAsync<RoleDto>(
            """
            SELECT id AS Id,
                   role_name AS RoleName,
                   description AS Description,
                   is_active AS IsActive
            FROM app_roles
            WHERE is_active = TRUE
            ORDER BY role_name
            """)).ToList();
    }

    public async Task<RoleDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<RoleDto>(
            """
            SELECT id AS Id,
                   role_name AS RoleName,
                   description AS Description,
                   is_active AS IsActive
            FROM app_roles
            WHERE id = @Id
            """,
            new { Id = id });
    }

    public async Task<Guid> SaveAsync(RoleUpsertRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.RoleName))
        {
            throw new InvalidOperationException("Nama role wajib diisi.");
        }

        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var id = request.Id.GetValueOrDefault(Guid.NewGuid());
        if (request.Id is null)
        {
            await connection.ExecuteAsync(
                """
                INSERT INTO app_roles (id, role_name, description, is_active)
                VALUES (@Id, @RoleName, @Description, @IsActive)
                """,
                new
                {
                    Id = id,
                    RoleName = request.RoleName.Trim(),
                    Description = NormalizeNullable(request.Description),
                    request.IsActive
                });
        }
        else
        {
            await connection.ExecuteAsync(
                """
                UPDATE app_roles
                SET role_name = @RoleName,
                    description = @Description,
                    is_active = @IsActive
                WHERE id = @Id
                """,
                new
                {
                    Id = id,
                    RoleName = request.RoleName.Trim(),
                    Description = NormalizeNullable(request.Description),
                    request.IsActive
                });
        }

        return id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("DELETE FROM app_roles WHERE id = @Id", new { Id = id });
    }

    public async Task<IReadOnlyList<RolePermissionDto>> GetPermissionsAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return (await connection.QueryAsync<RolePermissionDto>(
            """
            SELECT @RoleId AS RoleId,
                   m.id AS MenuId,
                   m.menu_name AS MenuName,
                   m.route AS Route,
                   COALESCE(p.can_retrieve, FALSE) AS CanRetrieve,
                   COALESCE(p.can_insert, FALSE) AS CanInsert,
                   COALESCE(p.can_edit, FALSE) AS CanEdit,
                   COALESCE(p.can_delete, FALSE) AS CanDelete,
                   COALESCE(p.can_print, FALSE) AS CanPrint,
                   COALESCE(p.can_export, FALSE) AS CanExport
            FROM app_menus m
            LEFT JOIN role_menu_permissions p ON p.menu_id = m.id AND p.role_id = @RoleId
            ORDER BY m.sort_order, m.menu_name
            """,
            new { RoleId = roleId })).ToList();
    }

    public async Task SavePermissionsAsync(Guid roleId, IReadOnlyList<RolePermissionDto> permissions, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        foreach (var permission in permissions)
        {
            await connection.ExecuteAsync(
                """
                INSERT INTO role_menu_permissions
                    (role_id, menu_id, can_retrieve, can_insert, can_edit, can_delete, can_print, can_export)
                VALUES
                    (@RoleId, @MenuId, @CanRetrieve, @CanInsert, @CanEdit, @CanDelete, @CanPrint, @CanExport)
                ON CONFLICT (role_id, menu_id)
                DO UPDATE SET
                    can_retrieve = EXCLUDED.can_retrieve,
                    can_insert = EXCLUDED.can_insert,
                    can_edit = EXCLUDED.can_edit,
                    can_delete = EXCLUDED.can_delete,
                    can_print = EXCLUDED.can_print,
                    can_export = EXCLUDED.can_export
                """,
                new
                {
                    RoleId = roleId,
                    permission.MenuId,
                    permission.CanRetrieve,
                    permission.CanInsert,
                    permission.CanEdit,
                    permission.CanDelete,
                    permission.CanPrint,
                    permission.CanExport
                },
                transaction);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private static string? NormalizeNullable(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
