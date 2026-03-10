using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using TestAppWPF.Interfaces;
using TestAppWPF.Models;
using TestAppWPF.ViewModels;
using WellImport.Application.Services;

namespace WellImport.Wpf.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly WellImportFacade _importFacade;
    private readonly IJsonExportService _jsonExportService;

    private string _filePath = string.Empty;
    private bool _isBusy;
    private string _statusMessage = "Ready";

    public string FilePath
    {
        get => _filePath;
        set
        {
            if (SetProperty(ref _filePath, value))
                RaiseCommandStates();
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
                RaiseCommandStates();
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public ObservableCollection<WellSummary> Summaries { get; } = new();
    public ObservableCollection<ValidationError> Errors { get; } = new();

    public RelayCommand BrowseCommand { get; }
    public AsyncRelayCommand ImportCommand { get; }
    public AsyncRelayCommand ExportJsonCommand { get; }

    public MainViewModel(
        WellImportFacade importFacade,
        IJsonExportService jsonExportService)
    {
        _importFacade = importFacade;
        _jsonExportService = jsonExportService;

        BrowseCommand = new RelayCommand(Browse);
        ImportCommand = new AsyncRelayCommand(ImportAsync, CanImport);
        ExportJsonCommand = new AsyncRelayCommand(ExportJsonAsync, CanExport);
    }

    private bool CanImport()
        => !IsBusy && !string.IsNullOrWhiteSpace(FilePath);

    private bool CanExport()
        => !IsBusy && Summaries.Count > 0;

    private void Browse()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select CSV file",
            Filter = "CSV files (*.csv)|*.csv",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog() == true)
        {
            FilePath = dialog.FileName;
            StatusMessage = "File selected.";
        }
    }

    private async Task ImportAsync()
    {
        if (string.IsNullOrWhiteSpace(FilePath))
        {
            MessageBox.Show("Please select a CSV file.", "Import", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (!File.Exists(FilePath))
        {
            MessageBox.Show("Selected file does not exist.", "Import", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Importing data...";

            var result = await _importFacade.ImportAsync(FilePath);

            ReplaceCollection(Summaries, result.Summaries);
            ReplaceCollection(Errors, result.Errors);

            StatusMessage = $"Import completed. Wells: {Summaries.Count}, Errors: {Errors.Count}.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Import failed.";
            MessageBox.Show(ex.Message, "Import error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsBusy = false;
            RaiseCommandStates();
        }
    }

    private async Task ExportJsonAsync()
    {
        if (Summaries.Count == 0)
        {
            MessageBox.Show("There is no summary data to export.", "Export JSON", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            var dialog = new SaveFileDialog
            {
                Title = "Export summary to JSON",
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                FileName = "summary.json",
                OverwritePrompt = true
            };

            if (dialog.ShowDialog() != true)
                return;

            IsBusy = true;
            StatusMessage = "Exporting JSON...";

            await _jsonExportService.ExportAsync(dialog.FileName, Summaries.ToList());

            StatusMessage = $"JSON exported: {dialog.FileName}";
            MessageBox.Show("Summary exported successfully.", "Export JSON", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            StatusMessage = "Export failed.";
            MessageBox.Show(ex.Message, "Export error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsBusy = false;
            RaiseCommandStates();
        }
    }

    private static void ReplaceCollection<T>(ObservableCollection<T> target, IEnumerable<T> source)
    {
        target.Clear();

        foreach (var item in source)
            target.Add(item);
    }

    private void RaiseCommandStates()
    {
        BrowseCommand.RaiseCanExecuteChanged();
        ImportCommand.RaiseCanExecuteChanged();
        ExportJsonCommand.RaiseCanExecuteChanged();
    }
}