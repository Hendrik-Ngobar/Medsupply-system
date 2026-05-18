using System.Text;
using Dapper;
using MedsupplySystem.Application.Common;

namespace MedsupplySystem.Infrastructure.Data;

internal static class GridSqlBuilder
{
    public static (string WhereSql, string OrderSql, DynamicParameters Parameters) Build(
        GridQuery query,
        IReadOnlyDictionary<string, string> columns,
        string defaultOrder,
        IReadOnlyList<string>? searchColumns = null)
    {
        query.Normalize();
        var parameters = new DynamicParameters();
        var where = new List<string>();

        if (!string.IsNullOrWhiteSpace(query.Search) && searchColumns is { Count: > 0 })
        {
            parameters.Add("search", $"%{query.Search.Trim()}%");
            var searchSql = string.Join(" OR ", searchColumns.Select(column => $"COALESCE({column}::text, '') ILIKE @search"));
            where.Add($"({searchSql})");
        }

        for (var index = 0; index < query.Filters.Count; index++)
        {
            var filter = query.Filters[index];
            if (!columns.TryGetValue(filter.Field, out var column))
            {
                continue;
            }

            var parameterName = $"filter{index}";
            var rawValue = filter.Value?.Trim() ?? string.Empty;
            if (bool.TryParse(rawValue, out var boolValue) && filter.Operator.Equals("equals", StringComparison.OrdinalIgnoreCase))
            {
                where.Add($"{column} = @{parameterName}");
                parameters.Add(parameterName, boolValue);
                continue;
            }

            parameters.Add(parameterName, $"%{rawValue}%");
            where.Add($"COALESCE({column}::text, '') ILIKE @{parameterName}");
        }

        var orderParts = query.Sorts
            .Where(sort => columns.ContainsKey(sort.Field))
            .Select(sort => $"{columns[sort.Field]} {(sort.Descending ? "DESC" : "ASC")}")
            .ToList();

        var orderSql = orderParts.Count == 0 ? $"ORDER BY {defaultOrder}" : $"ORDER BY {string.Join(", ", orderParts)}";
        var whereSql = where.Count == 0 ? string.Empty : $"WHERE {string.Join(" AND ", where)}";
        parameters.Add("limit", query.PageSize);
        parameters.Add("offset", query.Offset);

        return (whereSql, orderSql, parameters);
    }

    public static string PagedSql(string selectSql, string fromSql, string whereSql, string orderSql)
    {
        var builder = new StringBuilder();
        builder.AppendLine(selectSql);
        builder.AppendLine(fromSql);
        if (!string.IsNullOrWhiteSpace(whereSql))
        {
            builder.AppendLine(whereSql);
        }

        builder.AppendLine(orderSql);
        builder.AppendLine("LIMIT @limit OFFSET @offset");
        return builder.ToString();
    }
}
