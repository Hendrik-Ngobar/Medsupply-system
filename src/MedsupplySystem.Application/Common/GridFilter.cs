namespace MedsupplySystem.Application.Common;

public sealed class GridFilter
{
    public string Field { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string Operator { get; set; } = "contains";
}
