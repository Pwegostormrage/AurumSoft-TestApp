using System.Globalization;
using System.IO;
using WellImport.Application.Interfaces;
using WellImport.Domain.Models;

namespace WellImport.Infrastructure.Csv;

public sealed class CsvWellReader : ICsvWellReader
{
    public async Task<(IReadOnlyList<RawIntervalRow> Rows, IReadOnlyList<ValidationError> Errors)> ReadAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        var rows = new List<RawIntervalRow>();
        var errors = new List<ValidationError>();

        using var reader = new StreamReader(path);

        string? line;
        int lineNumber = 0;

        while ((line = await reader.ReadLineAsync()) is not null)
        {
            cancellationToken.ThrowIfCancellationRequested();
            lineNumber++;

            if (lineNumber == 1)
                continue;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            var parts = line.Split(';');
            if (parts.Length != 7)
            {
                errors.Add(new ValidationError
                {
                    LineNumber = lineNumber,
                    WellId = string.Empty,
                    Message = $"Invalid column count. Expected 7, got {parts.Length}."
                });
                continue;
            }

            var wellId = parts[0].Trim();
            var rock = parts[5].Trim();

            if (!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var x) ||
                !double.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var y) ||
                !double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var depthFrom) ||
                !double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out var depthTo) ||
                !double.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out var porosity))
            {
                errors.Add(new ValidationError
                {
                    LineNumber = lineNumber,
                    WellId = wellId,
                    Message = "Failed to parse numeric fields."
                });
                continue;
            }

            rows.Add(new RawIntervalRow
            {
                LineNumber = lineNumber,
                WellId = wellId,
                X = x,
                Y = y,
                DepthFrom = depthFrom,
                DepthTo = depthTo,
                Rock = rock,
                Porosity = porosity
            });
        }

        return (rows, errors);
    }
}