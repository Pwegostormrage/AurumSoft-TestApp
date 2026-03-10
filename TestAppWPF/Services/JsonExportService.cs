using System.IO;
using System.Text.Json;
using WellImport.Application.Interfaces;
using WellImport.Domain.Models;

namespace WellImport.Infrastructure.Json;

public sealed class JsonExportService : IJsonExportService
{
    public async Task ExportAsync(
        string path,
        IReadOnlyList<WellSummary> summaries,
        CancellationToken cancellationToken = default)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, summaries, options, cancellationToken);
    }
}