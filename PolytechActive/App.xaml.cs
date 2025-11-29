using System.Windows;
using Microsoft.EntityFrameworkCore;
using PolytechActive.Data;
using PolytechActive.Services;
using PolytechActive.ViewModels;

namespace PolytechActive
{

    public partial class App : Application
    {

        public static PolytechContext CreateDbContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<PolytechContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=PolytechActiveDB;Trusted_Connection=True;TrustServerCertificate=True;");

            return new PolytechContext(optionsBuilder.Options);
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            DispatcherUnhandledException += (s, args) =>
            {
                MessageBox.Show($"Критическая ошибка: {args.Exception.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };

            IDialogService dialogService = new DialogService();
            IExportService exportService = new ExportService();
            IPdfExportService pdfService = new PdfExportService();
            IWordExportService wordService = new WordExportService();
            var mainViewModel = new MainViewModel(dialogService, exportService, pdfService, wordService);

            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };

            mainWindow.Show();
        }
    }
}