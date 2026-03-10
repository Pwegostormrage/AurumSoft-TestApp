using System.Linq;
using TestAppWPF.Models;
using TestAppWPF.Services;
using Xunit;

namespace TestAppWPF.Tests;

public sealed class WellSummaryServiceTests
{
    [Fact]
    public void BuildSummaries_ShouldCalculateWeightedAveragePorosity()
    {
        var well = new Well
        {
            WellId = "A-001",
            X = 10,
            Y = 20
        };

        well.Intervals.Add(new Interval
        {
            DepthFrom = 0,
            DepthTo = 10,
            Rock = "Sandstone",
            Porosity = 0.20
        });

        well.Intervals.Add(new Interval
        {
            DepthFrom = 10,
            DepthTo = 30,
            Rock = "Limestone",
            Porosity = 0.10
        });

        var service = new WellSummaryService();

        var result = service.BuildSummaries(new[] { well }).Single();

        Assert.Equal("A-001", result.WellId);
        Assert.Equal(30, result.TotalDepth);
        Assert.Equal(2, result.IntervalCount);
        Assert.Equal(0.133, result.AveragePorosity, 3);
    }
}