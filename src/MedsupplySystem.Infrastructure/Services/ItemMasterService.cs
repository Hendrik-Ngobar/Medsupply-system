using Dapper;
using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;
using MedsupplySystem.Application.Services;
using MedsupplySystem.Infrastructure.Data;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class ItemMasterService(IDbConnectionFactory connectionFactory) : IItemMasterService
{
    private static readonly IReadOnlyDictionary<string, string> Columns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Code"] = "m.code",
        ["Description"] = "m.description",
        ["CategoryDescription"] = "category.description",
        ["TypeDescription"] = "item_type.description",
        ["InventoryStatus"] = "m.inventory_status",
        ["UnitMeasureDescription"] = "COALESCE(NULLIF(um.um_description, ''), um.um_code)",
        ["MaximumStock"] = "m.maximum_stock",
        ["ReorderPoint"] = "m.reorder_point",
        ["MinimumStock"] = "m.minimum_stock",
        ["SafetyStock"] = "m.safety_stock",
        ["IsActive"] = "m.is_active",
        ["CreatedByName"] = "created_user.full_name",
        ["CreatedDate"] = "m.created_date",
        ["UpdatedByName"] = "updated_user.full_name",
        ["UpdatedDate"] = "m.updated_date"
    };

    private static readonly IReadOnlyList<string> SearchColumns =
    [
        "m.code",
        "m.description",
        "category.description",
        "item_type.description",
        "COALESCE(NULLIF(um.um_description, ''), um.um_code)"
    ];

    public async Task<GridResult<ItemMasterDto>> GetItemsAsync(GridQuery query, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var (whereSql, orderSql, parameters) = GridSqlBuilder.Build(query, Columns, "m.code ASC", SearchColumns);
        var fromSql =
            """
            FROM item_masters m
            LEFT JOIN item_categories category ON category.id = m.category_id
            LEFT JOIN item_types item_type ON item_type.id = m.type_id
            LEFT JOIN unit_measures um ON um.id = m.unit_measure_id
            INNER JOIN app_users created_user ON created_user.id = m.created_by
            LEFT JOIN app_users updated_user ON updated_user.id = m.updated_by
            """;

        var count = await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) {fromSql} {whereSql}", parameters);
        var rows = (await connection.QueryAsync<ItemMasterDto>(
            GridSqlBuilder.PagedSql(SelectSql, fromSql, whereSql, orderSql),
            parameters)).ToList();

        return new GridResult<ItemMasterDto>(rows, count);
    }

    public async Task<ItemMasterDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<ItemMasterDto>(
            $"""
            {SelectSql}
            FROM item_masters m
            LEFT JOIN item_categories category ON category.id = m.category_id
            LEFT JOIN item_types item_type ON item_type.id = m.type_id
            LEFT JOIN unit_measures um ON um.id = m.unit_measure_id
            INNER JOIN app_users created_user ON created_user.id = m.created_by
            LEFT JOIN app_users updated_user ON updated_user.id = m.updated_by
            WHERE m.id = @Id
            """,
            new { Id = id });
    }

    public async Task<Guid> SaveAsync(ItemMasterUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default)
    {
        Validate(request);
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var id = request.Id.GetValueOrDefault(Guid.NewGuid());
        var code = request.Code.Trim().ToUpperInvariant();
        var description = request.Description.Trim();
        var inventoryStatus = request.InventoryStatus.Trim().ToUpperInvariant();

        if (request.Id is null)
        {
            await connection.ExecuteAsync(
                """
                INSERT INTO item_masters
                    (id, code, description, category_id, type_id, inventory_status, unit_measure_id,
                     maximum_stock, reorder_point, minimum_stock, safety_stock, is_active, created_by, created_date)
                VALUES
                    (@Id, @Code, @Description, @CategoryId, @TypeId, @InventoryStatus, @UnitMeasureId,
                     @MaximumStock, @ReorderPoint, @MinimumStock, @SafetyStock, @IsActive, @ActorId, NOW())
                """,
                new
                {
                    Id = id,
                    Code = code,
                    Description = description,
                    request.CategoryId,
                    request.TypeId,
                    InventoryStatus = inventoryStatus,
                    request.UnitMeasureId,
                    request.MaximumStock,
                    request.ReorderPoint,
                    request.MinimumStock,
                    request.SafetyStock,
                    request.IsActive,
                    ActorId = actorId
                });
        }
        else
        {
            await connection.ExecuteAsync(
                """
                UPDATE item_masters
                SET code = @Code,
                    description = @Description,
                    category_id = @CategoryId,
                    type_id = @TypeId,
                    inventory_status = @InventoryStatus,
                    unit_measure_id = @UnitMeasureId,
                    maximum_stock = @MaximumStock,
                    reorder_point = @ReorderPoint,
                    minimum_stock = @MinimumStock,
                    safety_stock = @SafetyStock,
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
                    request.CategoryId,
                    request.TypeId,
                    InventoryStatus = inventoryStatus,
                    request.UnitMeasureId,
                    request.MaximumStock,
                    request.ReorderPoint,
                    request.MinimumStock,
                    request.SafetyStock,
                    request.IsActive,
                    ActorId = actorId
                });
        }

        return id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("DELETE FROM item_masters WHERE id = @Id", new { Id = id });
    }

    private static string SelectSql =>
        """
        SELECT m.id AS Id,
               m.code AS Code,
               m.description AS Description,
               m.category_id AS CategoryId,
               category.description AS CategoryDescription,
               m.type_id AS TypeId,
               item_type.description AS TypeDescription,
               m.inventory_status AS InventoryStatus,
               m.unit_measure_id AS UnitMeasureId,
               COALESCE(NULLIF(um.um_description, ''), um.um_code) AS UnitMeasureDescription,
               m.maximum_stock AS MaximumStock,
               m.reorder_point AS ReorderPoint,
               m.minimum_stock AS MinimumStock,
               m.safety_stock AS SafetyStock,
               m.is_active AS IsActive,
               created_user.full_name AS CreatedByName,
               m.created_date AS CreatedDate,
               updated_user.full_name AS UpdatedByName,
               m.updated_date AS UpdatedDate
        """;

    private static void Validate(ItemMasterUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            throw new InvalidOperationException("Code wajib diisi.");
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            throw new InvalidOperationException("Description wajib diisi.");
        }

        var status = request.InventoryStatus.Trim().ToUpperInvariant();
        if (status is not ("I" or "E"))
        {
            throw new InvalidOperationException("Inventory Status wajib Inventory atau Expense.");
        }

        if (request.MaximumStock < 0 || request.ReorderPoint < 0 || request.MinimumStock < 0 || request.SafetyStock < 0)
        {
            throw new InvalidOperationException("Stock tidak boleh negatif.");
        }
    }
}
