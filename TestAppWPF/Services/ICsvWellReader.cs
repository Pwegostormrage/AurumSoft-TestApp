using TestAppWPF.Models;

namespace TestAppWPF.Interfaces;

public interface ICsvWellReader
{
    Task<(IReadOnlyList<RawIntervalRow> Rows, IReadOnlyList<ValidationError> Errors)> ReadAsync(
        string path,
        CancellationToken cancellationToken = default);
}