using TestAppWPF.Models;

namespace TestAppWPF.Interfaces;

public interface IJsonExportService
{
    Task ExportAsync(
        string path,
        IReadOnlyList<WellSummary> summaries,
        CancellationToken cancellationToken = default);
}