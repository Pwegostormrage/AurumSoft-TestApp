using WellImport.Domain.Models;

namespace WellImport.Application.Interfaces;

public interface IJsonExportService
{
    Task ExportAsync(
        string path,
        IReadOnlyList<WellSummary> summaries,
        CancellationToken cancellationToken = default);
}