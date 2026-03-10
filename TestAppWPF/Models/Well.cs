namespace WellImport.Domain.Entities;

public sealed class Well
{
    public string WellId { get; init; } = string.Empty;
    public double X { get; init; }
    public double Y { get; init; }
    public List<Interval> Intervals { get; } = new();
}