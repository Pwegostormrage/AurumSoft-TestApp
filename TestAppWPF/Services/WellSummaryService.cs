using WellImport.Domain.Entities;
using WellImport.Domain.Models;

namespace WellImport.Application.Services;

public sealed class WellSummaryService
{
    public IReadOnlyList<WellSummary> BuildSummaries(IEnumerable<Well> wells)
    {
        return wells
            .Select(well =>
            {
                var totalThickness = well.Intervals.Sum(i => i.Thickness);

                var averagePorosity = totalThickness <= 0
                    ? 0
                    : well.Intervals.Sum(i => i.Porosity * i.Thickness) / totalThickness;

                var mostCommonRock = well.Intervals
                    .GroupBy(i => i.Rock)
                    .Select(g => new
                    {
                        Rock = g.Key,
                        TotalThickness = g.Sum(x => x.Thickness)
                    })
                    .OrderByDescending(x => x.TotalThickness)
                    .ThenBy(x => x.Rock)
                    .FirstOrDefault()?.Rock ?? string.Empty;

                return new WellSummary
                {
                    WellId = well.WellId,
                    X = well.X,
                    Y = well.Y,
                    TotalDepth = well.Intervals.Count == 0 ? 0 : well.Intervals.Max(i => i.DepthTo),
                    IntervalCount = well.Intervals.Count,
                    AveragePorosity = averagePorosity,
                    MostCommonRock = mostCommonRock
                };
            })
            .OrderBy(x => x.WellId)
            .ToList();
    }
}