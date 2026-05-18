using Dapper;
using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;
using MedsupplySystem.Application.Services;
using MedsupplySystem.Infrastructure.Data;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class EmployeeService(IDbConnectionFactory connectionFactory) : IEmployeeService
{
    private static readonly IReadOnlyDictionary<string, string> Columns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Code"] = "e.code",
        ["Name"] = "e.name",
        ["DepartmentName"] = "d.name",
        ["IsActive"] = "e.is_active",
        ["CreatedByName"] = "created_user.full_name",
        ["CreatedDate"] = "e.created_date",
        ["UpdatedByName"] = "updated_user.full_name",
        ["UpdatedDate"] = "e.updated_date"
    };

    private static readonly IReadOnlyList<string> SearchColumns = ["e.code", "e.name", "d.name"];

    public async Task<GridResult<EmployeeDto>> GetItemsAsync(GridQuery query, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var (whereSql, orderSql, parameters) = GridSqlBuilder.Build(query, Columns, "e.code ASC", SearchColumns);
        var fromSql =
            """
            FROM employees e
            LEFT JOIN departments d ON d.id = e.department_id
            INNER JOIN app_users created_user ON created_user.id = e.created_by
            LEFT JOIN app_users updated_user ON updated_user.id = e.updated_by
            """;

        var count = await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) {fromSql} {whereSql}", parameters);
        var rows = (await connection.QueryAsync<EmployeeDto>(
            GridSqlBuilder.PagedSql(SelectSql, fromSql, whereSql, orderSql),
            parameters)).ToList();

        return new GridResult<EmployeeDto>(rows, count);
    }

    public async Task<EmployeeDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<EmployeeDto>(
            $"""
            {SelectSql}
            FROM employees e
            LEFT JOIN departments d ON d.id = e.department_id
            INNER JOIN app_users created_user ON created_user.id = e.created_by
            LEFT JOIN app_users updated_user ON updated_user.id = e.updated_by
            WHERE e.id = @Id
            """,
            new { Id = id });
    }

    public async Task<Guid> SaveAsync(EmployeeUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default)
    {
        Validate(request);
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var id = request.Id.GetValueOrDefault(Guid.NewGuid());
        var code = request.Code.Trim().ToUpperInvariant();
        var name = request.Name.Trim();

        if (request.Id is null)
        {
            await connection.ExecuteAsync(
                """
                INSERT INTO employees (id, code, name, department_id, is_active, created_by, created_date)
                VALUES (@Id, @Code, @Name, @DepartmentId, @IsActive, @ActorId, NOW())
                """,
                new
                {
                    Id = id,
                    Code = code,
                    Name = name,
                    request.DepartmentId,
                    request.IsActive,
                    ActorId = actorId
                });
        }
        else
        {
            await connection.ExecuteAsync(
                """
                UPDATE employees
                SET code = @Code,
                    name = @Name,
                    department_id = @DepartmentId,
                    is_active = @IsActive,
                    updated_by = @ActorId,
                    updated_date = NOW()
                WHERE id = @Id
                """,
                new
                {
                    Id = id,
                    Code = code,
                    Name = name,
                    request.DepartmentId,
                    request.IsActive,
                    ActorId = actorId
                });
        }

        return id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("DELETE FROM employees WHERE id = @Id", new { Id = id });
    }

    private static string SelectSql =>
        """
        SELECT e.id AS Id,
               e.code AS Code,
               e.name AS Name,
               e.department_id AS DepartmentId,
               d.name AS DepartmentName,
               e.is_active AS IsActive,
               created_user.full_name AS CreatedByName,
               e.created_date AS CreatedDate,
               updated_user.full_name AS UpdatedByName,
               e.updated_date AS UpdatedDate
        """;

    private static void Validate(EmployeeUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            throw new InvalidOperationException("Code wajib diisi.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new InvalidOperationException("Name wajib diisi.");
        }
    }
}
