using MedsupplySystem.Application.Common;

namespace MedsupplySystem.Tests;

public sealed class GridQueryTests
{
    [Fact]
    public void Normalize_ClampsPagingAndRemovesEmptyFilters()
    {
        var query = new GridQuery
        {
            PageNumber = -10,
            PageSize = 500,
            Filters =
            [
                new GridFilter { Field = "UmCode", Value = "PCS" },
                new GridFilter { Field = "", Value = "ignored" },
                new GridFilter { Field = "UmName", Value = " " }
            ],
            Sorts =
            [
                new SortDefinition { Field = "UmCode" },
                new SortDefinition { Field = "UmName" },
                new SortDefinition { Field = "AddDate" },
                new SortDefinition { Field = "Extra" }
            ]
        };

        query.Normalize();

        Assert.Equal(1, query.PageNumber);
        Assert.Equal(200, query.PageSize);
        Assert.Single(query.Filters);
        Assert.Equal(3, query.Sorts.Count);
        Assert.Equal(0, query.Offset);
    }

    [Fact]
    public void ButtonPermission_Full_EnablesAllGlobalActions()
    {
        var permission = ButtonPermission.Full;

        Assert.True(permission.CanRetrieve);
        Assert.True(permission.CanInsert);
        Assert.True(permission.CanEdit);
        Assert.True(permission.CanDelete);
        Assert.True(permission.CanPrint);
        Assert.True(permission.CanExport);
    }
}
