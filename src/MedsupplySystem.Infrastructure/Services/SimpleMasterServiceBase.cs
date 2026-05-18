using Dapper;
using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;
using MedsupplySystem.Application.Services;
using MedsupplySystem.Infrastructure.Data;

namespace MedsupplySystem.Infrastructure.Services;

public abstract class SimpleMasterServiceBase(IDbConnectionFactory connectionFactory, string tableName)
{
    private static readonly IReadOnlyDictionary<string, string> Columns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Code"] = "m.code",
        ["Description"] = "m.description",
        ["IsActive"] = "m.is_active",
        ["CreatedByName"] = "created_user.full_name",
        ["CreatedDate"] = "m.created_date",
        ["UpdatedByName"] = "updated_user.full_name",
        ["UpdatedDate"] = "m.updated_date"
    };

    private static readonly IReadOnlyList<string> SearchColumns = ["m.code", "m.description"];

    public async Task<GridResult<SimpleMasterDto>> GetItemsAsync(GridQuery query, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var (whereSql, orderSql, parameters) = GridSqlBuilder.Build(query, Columns, "m.code ASC", SearchColumns);
        var fromSql =
            $"""
            FROM {tableName} m
            INNER JOIN app_users created_user ON created_user.id = m.created_by
            LEFT JOIN app_users updated_user ON updated_user.id = m.updated_by
            """;

        var count = await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) {fromSql} {whereSql}", parameters);
        var rows = (await connection.QueryAsync<SimpleMasterDto>(
            GridSqlBuilder.PagedSql(
                """
                SELECT m.id AS Id,
                       m.code AS Code,
                       m.description AS Description,
                       m.is_active AS IsActive,
                       created_user.full_name AS CreatedByName,
                       m.created_date AS CreatedDate,
                       updated_user.full_name AS UpdatedByName,
                       m.updated_date AS UpdatedDate
                """,
                fromSql,
                whereSql,
                orderSql),
            parameters)).ToList();

        return new GridResult<SimpleMasterDto>(rows, count);
    }

    public async Task<IReadOnlyList<LookupDto>> GetLookupAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return (await connection.QueryAsync<LookupDto>(
            $"""
            SELECT id AS Id,
                   code AS Code,
                   description AS Description
            FROM {tableName}
            WHERE is_active = TRUE
            ORDER BY description, code
            """)).ToList();
    }

    public async Task<SimpleMasterDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<SimpleMasterDto>(
            $"""
            SELECT m.id AS Id,
                   m.code AS Code,
                   m.description AS Description,
                   m.is_active AS IsActive,
                   created_user.full_name AS CreatedByName,
                   m.created_date AS CreatedDate,
                   updated_user.full_name AS UpdatedByName,
                   m.updated_date AS UpdatedDate
            FROM {tableName} m
            INNER JOIN app_users created_user ON created_user.id = m.created_by
            LEFT JOIN app_users updated_user ON updated_user.id = m.updated_by
            WHERE m.id = @Id
            """,
            new { Id = id });
    }

    public async Task<Guid> SaveAsync(SimpleMasterUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default)
    {
        Validate(request);
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var id = request.Id.GetValueOrDefault(Guid.NewGuid());
        var code = request.Code.Trim().ToUpperInvariant();
        var description = request.Description.Trim();

        if (request.Id is null)
        {
            await connection.ExecuteAsync(
                $"""
                INSERT INTO {tableName} (id, code, description, is_active, created_by, created_date)
                VALUES (@Id, @Code, @Description, @IsActive, @ActorId, NOW())
                """,
                new
                {
                    Id = id,
                    Code = code,
                    Description = description,
                    request.IsActive,
                    ActorId = actorId
                });
        }
        else
        {
            await connection.ExecuteAsync(
                $"""
                UPDATE {tableName}
                SET code = @Code,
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
        await connection.ExecuteAsync($"DELETE FROM {tableName} WHERE id = @Id", new { Id = id });
    }

    private static void Validate(SimpleMasterUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            throw new InvalidOperationException("Code wajib diisi.");
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            throw new InvalidOperationException("Description wajib diisi.");
        }
    }
}
