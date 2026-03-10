namespace WellImport.Domain.Models;

public sealed class ValidationError
{
    public int LineNumber { get; init; }
    public string WellId { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;

    public override string ToString()
        => $"Line {LineNumber}, WellId={WellId}: {Message}";
}