using System.Windows;
using TestAppWPF.Interfaces;
using TestAppWPF.Json;
using TestAppWPF.Services;
using WellImport.Application.Services;
using WellImport.Infrastructure.Csv;
using WellImport.Wpf.ViewModels;

namespace WellImport.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        ICsvWellReader csvReader = new CsvWellReader();
        IJsonExportService jsonExportService = new JsonExportService();
        var validationService = new WellValidationService();
        var summaryService = new WellSummaryService();
        var facade = new WellImportFacade(csvReader, validationService, summaryService);

        DataContext = new MainViewModel(facade, jsonExportService);
    }
}