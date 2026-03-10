namespace WellImport.Domain.Models;

public sealed class RawIntervalRow
{
    public int LineNumber { get; init; }
    public string WellId { get; init; } = string.Empty;
    public double X { get; init; }
    public double Y { get; init; }
    public double DepthFrom { get; init; }
    public double DepthTo { get; init; }
    public string Rock { get; init; } = string.Empty;
    public double Porosity { get; init; }
}