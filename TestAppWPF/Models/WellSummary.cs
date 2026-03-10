namespace WellImport.Domain.Models;

public sealed class WellSummary
{
    public string WellId { get; init; } = string.Empty;
    public double X { get; init; }
    public double Y { get; init; }
    public double TotalDepth { get; init; }
    public int IntervalCount { get; init; }
    public double AveragePorosity { get; init; }
    public string MostCommonRock { get; init; } = string.Empty;
}