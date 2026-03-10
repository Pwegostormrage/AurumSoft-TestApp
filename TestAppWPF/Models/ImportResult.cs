using WellImport.Domain.Models;

namespace WellImport.Application.Models;

public sealed class ImportResult
{
    public IReadOnlyList<WellSummary> Summaries { get; init; } = [];
    public IReadOnlyList<ValidationError> Errors { get; init; } = [];
}