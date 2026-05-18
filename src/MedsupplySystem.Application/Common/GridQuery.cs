namespace MedsupplySystem.Application.Common;

public sealed class GridQuery
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Search { get; set; }
    public List<GridFilter> Filters { get; set; } = [];
    public List<SortDefinition> Sorts { get; set; } = [];

    public int Offset => (Math.Max(PageNumber, 1) - 1) * Math.Clamp(PageSize, 1, 200);

    public GridQuery Normalize()
    {
        PageNumber = Math.Max(PageNumber, 1);
        PageSize = Math.Clamp(PageSize, 1, 200);
        Filters = Filters
            .Where(filter => !string.IsNullOrWhiteSpace(filter.Field) && !string.IsNullOrWhiteSpace(filter.Value))
            .ToList();
        Sorts = Sorts
            .Where(sort => !string.IsNullOrWhiteSpace(sort.Field))
            .Take(3)
            .ToList();

        return this;
    }
}
