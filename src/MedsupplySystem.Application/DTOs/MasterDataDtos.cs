namespace MedsupplySystem.Application.DTOs;

public sealed class SimpleMasterDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTimeOffset CreatedDate { get; set; }
    public string? UpdatedByName { get; set; }
    public DateTimeOffset? UpdatedDate { get; set; }
}

public sealed class SimpleMasterUpsertRequest
{
    public Guid? Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public sealed class LookupDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public sealed class ItemMasterDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public string? CategoryDescription { get; set; }
    public Guid? TypeId { get; set; }
    public string? TypeDescription { get; set; }
    public string InventoryStatus { get; set; } = "I";
    public string InventoryStatusName => InventoryStatus == "E" ? "Expense" : "Inventory";
    public Guid? UnitMeasureId { get; set; }
    public string? UnitMeasureDescription { get; set; }
    public decimal MaximumStock { get; set; }
    public decimal ReorderPoint { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal SafetyStock { get; set; }
    public bool IsActive { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTimeOffset CreatedDate { get; set; }
    public string? UpdatedByName { get; set; }
    public DateTimeOffset? UpdatedDate { get; set; }
}

public sealed class ItemMasterUpsertRequest
{
    public Guid? Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public Guid? TypeId { get; set; }
    public string InventoryStatus { get; set; } = "I";
    public Guid? UnitMeasureId { get; set; }
    public decimal MaximumStock { get; set; }
    public decimal ReorderPoint { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal SafetyStock { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class DepartmentDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTimeOffset CreatedDate { get; set; }
    public string? UpdatedByName { get; set; }
    public DateTimeOffset? UpdatedDate { get; set; }
}

public sealed class DepartmentUpsertRequest
{
    public Guid? Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public sealed class EmployeeDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public bool IsActive { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTimeOffset CreatedDate { get; set; }
    public string? UpdatedByName { get; set; }
    public DateTimeOffset? UpdatedDate { get; set; }
}

public sealed class EmployeeUpsertRequest
{
    public Guid? Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid? DepartmentId { get; set; }
    public bool IsActive { get; set; } = true;
}
