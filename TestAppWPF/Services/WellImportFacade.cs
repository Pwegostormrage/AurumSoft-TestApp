using TestAppWPF.Interfaces;
using TestAppWPF.Models;
using TestAppWPF.Services;

namespace WellImport.Application.Services;

public sealed class WellImportFacade
{
    private readonly ICsvWellReader _csvReader;
    private readonly WellValidationService _validationService;
    private readonly WellSummaryService _summaryService;

    public WellImportFacade(
        ICsvWellReader csvReader,
        WellValidationService validationService,
        WellSummaryService summaryService)
    {
        _csvReader = csvReader;
        _validationService = validationService;
        _summaryService = summaryService;
    }

    public async Task<ImportResult> ImportAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        var (rows, parseErrors) = await _csvReader.ReadAsync(path, cancellationToken);
        var validationErrors = _validationService.Validate(rows);

        var invalidLineNumbers = validationErrors
            .Select(e => e.LineNumber)
            .ToHashSet();

        var validRows = rows
            .Where(r => !invalidLineNumbers.Contains(r.LineNumber))
            .ToList();

        var wells = WellBuilder.BuildWells(validRows);
        var summaries = _summaryService.BuildSummaries(wells);

        return new ImportResult
        {
            Summaries = summaries,
            Errors = parseErrors.Concat(validationErrors).ToList()
        };
    }
}