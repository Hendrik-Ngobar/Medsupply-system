using Dapper;
using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;
using MedsupplySystem.Application.Services;
using MedsupplySystem.Infrastructure.Data;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class UnitMeasureService(IDbConnectionFactory connectionFactory) : IUnitMeasureService
{
    private static readonly IReadOnlyDictionary<string, string> Columns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["UmCode"] = "um.um_code",
        ["UmName"] = "um.um_name",
        ["UmDescription"] = "um.um_description",
        ["IsActive"] = "um.is_active",
        ["AddByName"] = "add_user.full_name",
        ["AddDate"] = "um.add_date",
        ["UpdatedByName"] = "update_user.full_name",
        ["UpdatedDate"] = "um.updated_date"
    };

    private static readonly IReadOnlyList<string> SearchColumns = ["um.um_code", "um.um_name", "um.um_description"];

    public async Task<GridResult<UnitMeasureDto>> GetUnitMeasuresAsync(GridQuery query, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var (whereSql, orderSql, parameters) = GridSqlBuilder.Build(query, Columns, "um.um_code ASC", SearchColumns);

        var fromSql =
            """
            FROM unit_measures um
            INNER JOIN app_users add_user ON add_user.id = um.add_by
            LEFT JOIN app_users update_user ON update_user.id = um.updated_by
            """;

        var count = await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) {fromSql} {whereSql}", parameters);
        var rows = (await connection.QueryAsync<UnitMeasureDto>(
            GridSqlBuilder.PagedSql(
                """
                SELECT um.id AS Id,
                       um.um_code AS UmCode,
                       um.um_name AS UmName,
                       um.um_description AS UmDescription,
                       um.is_active AS IsActive,
                       add_user.full_name AS AddByName,
                       um.add_date AS AddDate,
                       update_user.full_name AS UpdatedByName,
                       um.updated_date AS UpdatedDate
                """,
                fromSql,
                whereSql,
                orderSql),
            parameters)).ToList();

        return new GridResult<UnitMeasureDto>(rows, count);
    }

    public async Task<IReadOnlyList<LookupDto>> GetLookupAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return (await connection.QueryAsync<LookupDto>(
            """
            SELECT id AS Id,
                   um_code AS Code,
                   COALESCE(NULLIF(um_description, ''), um_code) AS Description
            FROM unit_measures
            WHERE is_active = TRUE
            ORDER BY COALESCE(NULLIF(um_description, ''), um_code), um_code
            """)).ToList();
    }

    public async Task<UnitMeasureDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<UnitMeasureDto>(
            """
            SELECT um.id AS Id,
                   um.um_code AS UmCode,
                   um.um_name AS UmName,
                   um.um_description AS UmDescription,
                   um.is_active AS IsActive,
                   add_user.full_name AS AddByName,
                   um.add_date AS AddDate,
                   update_user.full_name AS UpdatedByName,
                   um.updated_date AS UpdatedDate
            FROM unit_measures um
            INNER JOIN app_users add_user ON add_user.id = um.add_by
            LEFT JOIN app_users update_user ON update_user.id = um.updated_by
            WHERE um.id = @Id
            """,
            new { Id = id });
    }

    public async Task<Guid> SaveAsync(UnitMeasureUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default)
    {
        Validate(request);
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var id = request.Id.GetValueOrDefault(Guid.NewGuid());
        var umCode = request.UmCode.Trim().ToUpperInvariant();
        var umName = string.IsNullOrWhiteSpace(request.UmName) ? umCode : request.UmName.Trim();

        if (request.Id is null)
        {
            await connection.ExecuteAsync(
                """
                INSERT INTO unit_measures (id, um_code, um_name, um_description, is_active, add_by, add_date)
                VALUES (@Id, @UmCode, @UmName, @UmDescription, @IsActive, @ActorId, NOW())
                """,
                new
                {
                    Id = id,
                    UmCode = umCode,
                    UmName = umName,
                    UmDescription = NormalizeNullable(request.UmDescription),
                    request.IsActive,
                    ActorId = actorId
                });
        }
        else
        {
            await connection.ExecuteAsync(
                """
                UPDATE unit_measures
                SET um_code = @UmCode,
                    um_name = @UmName,
                    um_description = @UmDescription,
                    is_active = @IsActive,
                    updated_by = @ActorId,
                    updated_date = NOW()
                WHERE id = @Id
                """,
                new
                {
                    Id = id,
                    UmCode = umCode,
                    UmName = umName,
                    UmDescription = NormalizeNullable(request.UmDescription),
                    request.IsActive,
                    ActorId = actorId
                });
        }

        return id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("DELETE FROM unit_measures WHERE id = @Id", new { Id = id });
    }

    private static void Validate(UnitMeasureUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UmCode))
        {
            throw new InvalidOperationException("UM Code wajib diisi.");
        }
    }

    private static string? NormalizeNullable(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
