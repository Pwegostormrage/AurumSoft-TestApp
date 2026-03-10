using WellImport.Domain.Entities;
using WellImport.Domain.Models;

namespace WellImport.Application.Services;

public static class WellBuilder
{
    public static IReadOnlyList<Well> BuildWells(IEnumerable<RawIntervalRow> validRows)
    {
        return validRows
            .GroupBy(r => new { r.WellId, r.X, r.Y })
            .Select(group =>
            {
                var well = new Well
                {
                    WellId = group.Key.WellId,
                    X = group.Key.X,
                    Y = group.Key.Y
                };

                foreach (var row in group.OrderBy(x => x.DepthFrom))
                {
                    well.Intervals.Add(new Interval
                    {
                        DepthFrom = row.DepthFrom,
                        DepthTo = row.DepthTo,
                        Rock = row.Rock,
                        Porosity = row.Porosity
                    });
                }

                return well;
            })
            .OrderBy(w => w.WellId)
            .ToList();
    }
}