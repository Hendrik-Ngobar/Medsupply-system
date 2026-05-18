using ClosedXML.Excel;
using MedsupplySystem.Application.Services;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class ExcelExportService : IExcelExportService
{
    public byte[] Export<T>(IEnumerable<T> rows, string sheetName, IReadOnlyDictionary<string, Func<T, object?>> columns)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add(string.IsNullOrWhiteSpace(sheetName) ? "Data" : sheetName);

        var columnIndex = 1;
        foreach (var column in columns)
        {
            worksheet.Cell(1, columnIndex).Value = column.Key;
            worksheet.Cell(1, columnIndex).Style.Font.Bold = true;
            columnIndex++;
        }

        var rowIndex = 2;
        foreach (var row in rows)
        {
            columnIndex = 1;
            foreach (var column in columns)
            {
                worksheet.Cell(rowIndex, columnIndex).Value = XLCellValue.FromObject(column.Value(row) ?? string.Empty);
                columnIndex++;
            }

            rowIndex++;
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
