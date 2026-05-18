namespace MedsupplySystem.Domain.Entities;

public sealed class RoleMenuPermission
{
    public Guid RoleId { get; set; }
    public Guid MenuId { get; set; }
    public bool CanRetrieve { get; set; }
    public bool CanInsert { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
    public bool CanPrint { get; set; }
    public bool CanExport { get; set; }
}
