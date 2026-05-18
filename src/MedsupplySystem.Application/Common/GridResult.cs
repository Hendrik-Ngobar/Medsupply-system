namespace MedsupplySystem.Application.Common;

public sealed class GridResult<T>
{
    public GridResult()
    {
    }

    public GridResult(IReadOnlyList<T> items, int totalCount)
    {
        Items = items;
        TotalCount = totalCount;
    }

    public IReadOnlyList<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
}
