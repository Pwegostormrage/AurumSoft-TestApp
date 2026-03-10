using System.Windows;
using WellImport.Application.Interfaces;
using WellImport.Application.Services;
using WellImport.Infrastructure.Csv;
using WellImport.Infrastructure.Json;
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