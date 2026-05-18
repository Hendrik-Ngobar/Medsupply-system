namespace MedsupplySystem.Domain.Entities;

public sealed class UnitMeasure
{
    public Guid Id { get; set; }
    public string UmCode { get; set; } = string.Empty;
    public string UmName { get; set; } = string.Empty;
    public string? UmDescription { get; set; }
    public bool IsActive { get; set; }
    public Guid AddBy { get; set; }
    public string AddByName { get; set; } = string.Empty;
    public DateTimeOffset AddDate { get; set; }
    public Guid? UpdatedBy { get; set; }
    public string? UpdatedByName { get; set; }
    public DateTimeOffset? UpdatedDate { get; set; }
}
