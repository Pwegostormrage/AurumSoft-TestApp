namespace WellImport.Domain.Entities;

public sealed class Interval
{
    public double DepthFrom { get; init; }
    public double DepthTo { get; init; }
    public string Rock { get; init; } = string.Empty;
    public double Porosity { get; init; }

    public double Thickness => DepthTo - DepthFrom;
}