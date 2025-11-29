using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace PolytechActive.Services
{

    public class ExportService : IExportService
    {
        public Task ExportToExcelAsync<T>(IEnumerable<T> data, string filePath, string sheetName = "Sheet1")
        {
            return Task.Run(() =>
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add(sheetName);

                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

                for (int i = 0; i < properties.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = properties[i].Name;
                }

                var headerRange = worksheet.Range(1, 1, 1, properties.Length);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                int row = 2;
                foreach (var item in data)
                {
                    for (int i = 0; i < properties.Length; i++)
                    {
                        var value = properties[i].GetValue(item);

                        if (value != null)
                        {
                            worksheet.Cell(row, i + 1).Value = XLCellValue.FromObject(value);
                        }
                    }
                    row++;
                }

                worksheet.Columns().AdjustToContents();

                workbook.SaveAs(filePath);
            });
        }
    }
}