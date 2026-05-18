namespace MedsupplySystem.Application.DTOs;

public sealed class MenuDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string MenuCode { get; set; } = string.Empty;
    public string MenuName { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public List<MenuDto> Children { get; set; } = [];
}

public sealed class MenuUpsertRequest
{
    public Guid? Id { get; set; }
    public Guid? ParentId { get; set; }
    public string MenuCode { get; set; } = string.Empty;
    public string MenuName { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
