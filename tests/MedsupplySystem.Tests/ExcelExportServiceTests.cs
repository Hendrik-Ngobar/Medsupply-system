using MedsupplySystem.Infrastructure.Services;

namespace MedsupplySystem.Tests;

public sealed class ExcelExportServiceTests
{
    [Fact]
    public void Export_CreatesNonEmptyWorkbook()
    {
        var service = new ExcelExportService();
        var rows = new[] { new SampleRow("PCS", "Pieces") };

        var bytes = service.Export(rows, "Unit Measure", new Dictionary<string, Func<SampleRow, object?>>
        {
            ["Code"] = row => row.Code,
            ["Name"] = row => row.Name
        });

        Assert.NotEmpty(bytes);
        Assert.True(bytes.Length > 1000);
    }

    private sealed record SampleRow(string Code, string Name);
}
