using WellImport.Domain.Models;

namespace WellImport.Application.Interfaces;

public interface ICsvWellReader
{
    Task<(IReadOnlyList<RawIntervalRow> Rows, IReadOnlyList<ValidationError> Errors)> ReadAsync(
        string path,
        CancellationToken cancellationToken = default);
}