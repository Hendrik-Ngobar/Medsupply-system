namespace MedsupplySystem.Application.Common;

public sealed class ButtonPermission
{
    public bool CanRetrieve { get; set; }
    public bool CanInsert { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
    public bool CanPrint { get; set; }
    public bool CanExport { get; set; }

    public static ButtonPermission None => new();

    public static ButtonPermission Full => new()
    {
        CanRetrieve = true,
        CanInsert = true,
        CanEdit = true,
        CanDelete = true,
        CanPrint = true,
        CanExport = true
    };
}
