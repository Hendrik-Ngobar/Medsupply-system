using Dapper;
using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;
using MedsupplySystem.Application.Services;
using MedsupplySystem.Infrastructure.Data;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class DepartmentService(IDbConnectionFactory connectionFactory) : IDepartmentService
{
    private static readonly IReadOnlyDictionary<string, string> Columns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Code"] = "d.code",
        ["Name"] = "d.name",
        ["Description"] = "d.description",
        ["IsActive"] = "d.is_active",
        ["CreatedByName"] = "created_user.full_name",
        ["CreatedDate"] = "d.created_date",
        ["UpdatedByName"] = "updated_user.full_name",
        ["UpdatedDate"] = "d.updated_date"
    };

    private static readonly IReadOnlyList<string> SearchColumns = ["d.code", "d.name", "d.description"];

    public async Task<GridResult<DepartmentDto>> GetItemsAsync(GridQuery query, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var (whereSql, orderSql, parameters) = GridSqlBuilder.Build(query, Columns, "d.code ASC", SearchColumns);
        var fromSql =
            """
            FROM departments d
            INNER JOIN app_users created_user ON created_user.id = d.created_by
            LEFT JOIN app_users updated_user ON updated_user.id = d.updated_by
            """;

        var count = await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) {fromSql} {whereSql}", parameters);
        var rows = (await connection.QueryAsync<DepartmentDto>(
            GridSqlBuilder.PagedSql(SelectSql, fromSql, whereSql, orderSql),
            parameters)).ToList();

        return new GridResult<DepartmentDto>(rows, count);
    }

    public async Task<IReadOnlyList<LookupDto>> GetLookupAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return (await connection.QueryAsync<LookupDto>(
            """
            SELECT id AS Id,
                   code AS Code,
                   name AS Description
            FROM departments
            WHERE is_active = TRUE
            ORDER BY name, code
            """)).ToList();
    }

    public async Task<DepartmentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<DepartmentDto>(
            $"""
            {SelectSql}
            FROM departments d
            INNER JOIN app_users created_user ON created_user.id = d.created_by
            LEFT JOIN app_users updated_user ON updated_user.id = d.updated_by
            WHERE d.id = @Id
            """,
            new { Id = id });
    }

    public async Task<Guid> SaveAsync(DepartmentUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default)
    {
        Validate(request);
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var id = request.Id.GetValueOrDefault(Guid.NewGuid());
        var code = request.Code.Trim().ToUpperInvariant();
        var name = request.Name.Trim();
        var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

        if (request.Id is null)
        {
            await connection.ExecuteAsync(
                """
                INSERT INTO departments (id, code, name, description, is_active, created_by, created_date)
                VALUES (@Id, @Code, @Name, @Description, @IsActive, @ActorId, NOW())
                """,
                new
                {
                    Id = id,
                    Code = code,
                    Name = name,
                    Description = description,
                    request.IsActive,
                    ActorId = actorId
                });
        }
        else
        {
            await connection.ExecuteAsync(
                """
                UPDATE departments
                SET code = @Code,
                    name = @Name,
                    description = @Description,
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
                    Description = description,
                    request.IsActive,
                    ActorId = actorId
                });
        }

        return id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("DELETE FROM departments WHERE id = @Id", new { Id = id });
    }

    private static string SelectSql =>
        """
        SELECT d.id AS Id,
               d.code AS Code,
               d.name AS Name,
               COALESCE(d.description, '') AS Description,
               d.is_active AS IsActive,
               created_user.full_name AS CreatedByName,
               d.created_date AS CreatedDate,
               updated_user.full_name AS UpdatedByName,
               d.updated_date AS UpdatedDate
        """;

    private static void Validate(DepartmentUpsertRequest request)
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
