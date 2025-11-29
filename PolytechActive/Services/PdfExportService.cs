using System;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PolytechActive.ViewModels;

namespace PolytechActive.Services
{
    public class PdfExportService : IPdfExportService
    {
        public PdfExportService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public Task GenerateReportAsync(string filePath, DashboardViewModel stats)
        {
            return Task.Run(() =>
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);

                        page.DefaultTextStyle(x => x.FontSize(12).FontFamily("Arial"));

                        page.Header()
                            .AlignCenter()
                            .Text("Отчет о деятельности Политехнического колледжа")
                            .SemiBold().FontSize(20).FontColor(Colors.Blue.Darken2);

                        page.Content()
                            .PaddingVertical(1, Unit.Centimetre)
                            .Column(x =>
                            {
                                x.Spacing(20);

                                x.Item().Text($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
                                x.Item().Text("Общая статистика").FontSize(16).SemiBold();

                                x.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                    });

                                    table.Cell().Text("Всего студентов:");
                                    table.Cell().Text(stats.TotalStudents.ToString()).Bold();

                                    table.Cell().Text("Всего групп:");
                                    table.Cell().Text(stats.TotalGroups.ToString()).Bold();

                                    table.Cell().Text("Проведено мероприятий:");
                                    table.Cell().Text(stats.TotalEvents.ToString()).Bold();

                                    table.Cell().Text("Записей об участии:");
                                    table.Cell().Text(stats.TotalParticipations.ToString()).Bold();
                                });

                                x.Item().Text("Топ-5 активных студентов").FontSize(16).SemiBold();

                                x.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(30);
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Element(CellStyle).Text("#");
                                        header.Cell().Element(CellStyle).Text("ФИО");
                                        header.Cell().Element(CellStyle).Text("Группа");
                                        header.Cell().Element(CellStyle).Text("Активность");

                                        static IContainer CellStyle(IContainer container)
                                        {
                                            return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                                        }
                                    });

                                    int i = 1;
                                    foreach (var student in stats.TopStudents)
                                    {
                                        table.Cell().Element(CellStyle).Text(i++.ToString());
                                        table.Cell().Element(CellStyle).Text(student.FullName);
                                        table.Cell().Element(CellStyle).Text(student.GroupName);
                                        table.Cell().Element(CellStyle).Text(student.ParticipationCount.ToString());

                                        static IContainer CellStyle(IContainer container)
                                        {
                                            return container.PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
                                        }
                                    }
                                });
                            });

                        page.Footer()
                            .AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Страница ");
                                x.CurrentPageNumber();
                            });
                    });
                })
                .GeneratePdf(filePath);
            });
        }
    }
}