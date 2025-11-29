using System.Threading.Tasks;
using PolytechActive.ViewModels;

namespace PolytechActive.Services
{
    public interface IPdfExportService
    {
        Task GenerateReportAsync(string filePath, DashboardViewModel stats);
    }
}