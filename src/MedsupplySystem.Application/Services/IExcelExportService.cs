namespace MedsupplySystem.Application.Services;

public interface IExcelExportService
{
    byte[] Export<T>(IEnumerable<T> rows, string sheetName, IReadOnlyDictionary<string, Func<T, object?>> columns);
}
