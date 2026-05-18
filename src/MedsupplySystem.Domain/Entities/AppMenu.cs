namespace MedsupplySystem.Domain.Entities;

public sealed class AppMenu
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string MenuCode { get; set; } = string.Empty;
    public string MenuName { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}
