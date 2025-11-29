using System.Collections.Generic;
using System.Threading.Tasks;

namespace PolytechActive.Services
{
    public interface IExportService
    {
        Task ExportToExcelAsync<T>(IEnumerable<T> data, string filePath, string sheetName = "Sheet1");
    }
}