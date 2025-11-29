using System;
using System.Linq;
using System.Threading.Tasks;
using Xceed.Words.NET;
using Xceed.Document.NET;
using PolytechActive.Models;

namespace PolytechActive.Services
{
    public class WordExportService : IWordExportService
    {
        public Task GenerateStudentCertificateAsync(Student student, string filePath)
        {
            return Task.Run(() =>
            {
                using (var doc = DocX.Create(filePath))
                {
                    var p1 = doc.InsertParagraph("МИНИСТЕРСТВО НАУКИ И ВЫСШЕГО ОБРАЗОВАНИЯ РОССИЙСКОЙ ФЕДЕРАЦИИ");
                    p1.Alignment = Alignment.center;
                    p1.Font("Times New Roman").FontSize(14).Bold();

                    var p2 = doc.InsertParagraph("ФГБОУ ВО «БРЯНСКИЙ ГОСУДАРСТВЕННЫЙ ТЕХНИЧЕСКИЙ УНИВЕРСИТЕТ»");
                    p2.Alignment = Alignment.center;
                    p2.Font("Times New Roman").FontSize(14).Bold();

                    var p3 = doc.InsertParagraph("ПОЛИТЕХНИЧЕСКИЙ КОЛЛЕДЖ");
                    p3.Alignment = Alignment.center;
                    p3.Font("Times New Roman").FontSize(14).Bold();

                    doc.InsertParagraph("");

                    var pHeader = doc.InsertParagraph("СПРАВКА");
                    pHeader.Alignment = Alignment.center;
                    pHeader.Font("Times New Roman").FontSize(14).Bold();

                    var pNumber = doc.InsertParagraph($"№ {DateTime.Now:yyyy/MM-dd}-{student.StudentId}");
                    pNumber.Alignment = Alignment.center;
                    pNumber.Font("Times New Roman").FontSize(14);

                    doc.InsertParagraph("");

                    var pBody = doc.InsertParagraph();
                    pBody.Alignment = Alignment.both;
                    pBody.IndentationFirstLine = 35f;
                    pBody.LineSpacingAfter = 10f;

                    pBody.Append("Дана студенту ")
                         .Font("Times New Roman").FontSize(14);

                    pBody.Append($"{student.LastName} {student.FirstName} {student.MiddleName}")
                         .Font("Times New Roman").FontSize(14).Bold();

                    pBody.Append(" в том, что он(а) действительно обучается в Политехническом колледже БГТУ по очной форме обучения.")
                         .Font("Times New Roman").FontSize(14);

                    doc.InsertParagraph("");

                    var pDetails = doc.InsertParagraph();
                    pDetails.IndentationBefore = 35f;

                    pDetails.Append($"Учебная группа: {student.Group?.GroupName ?? "Не указана"}")
                            .Font("Times New Roman").FontSize(14);
                    pDetails.AppendLine();

                    string specName = student.Group?.Specialty?.SpecialtyName ?? "Не указана";
                    string specCode = student.Group?.Specialty?.Code ?? "";

                    pDetails.Append($"Специальность: {specCode} {specName}")
                            .Font("Times New Roman").FontSize(14);
                    pDetails.AppendLine();

                    pDetails.Append($"Курс: {CalculateCourse(student.Group?.GroupName)}")
                            .Font("Times New Roman").FontSize(14);

                    doc.InsertParagraph("");

                    var pFooter = doc.InsertParagraph("Справка дана для предъявления по месту требования.");
                    pFooter.Font("Times New Roman").FontSize(14);
                    pFooter.IndentationFirstLine = 35f;

                    doc.InsertParagraph("");
                    doc.InsertParagraph("");

                    var table = doc.AddTable(1, 2);
                    table.Design = TableDesign.None;
                    table.Alignment = Alignment.center;

                    table.Rows[0].Cells[0].Paragraphs[0]
                        .Append("Директор ПК БГТУ")
                        .Font("Times New Roman").FontSize(14).Bold();

                    table.Rows[0].Cells[1].Paragraphs[0]
                        .Append("_________________ / С.В. Ползик /")
                        .Font("Times New Roman").FontSize(14)
                        .Alignment = Alignment.right;

                    doc.InsertTable(table);

                    doc.InsertParagraph("");

                    var pDate = doc.InsertParagraph($"Дата выдачи: {DateTime.Now:dd.MM.yyyy}");
                    pDate.Font("Times New Roman").FontSize(12);
                    pDate.Alignment = Alignment.left;

                    doc.Save();
                }
            });
        }

        public Task GenerateAbsenceCertificateAsync(EventParticipation participation, string filePath)
        {
            return Task.Run(() =>
            {
                using (var doc = DocX.Create(filePath))
                {
                    var p1 = doc.InsertParagraph("МИНИСТЕРСТВО НАУКИ И ВЫСШЕГО ОБРАЗОВАНИЯ РОССИЙСКОЙ ФЕДЕРАЦИИ");
                    p1.Alignment = Alignment.center;
                    p1.Font("Times New Roman").FontSize(14).Bold();

                    var p2 = doc.InsertParagraph("ФГБОУ ВО «БРЯНСКИЙ ГОСУДАРСТВЕННЫЙ ТЕХНИЧЕСКИЙ УНИВЕРСИТЕТ»");
                    p2.Alignment = Alignment.center;
                    p2.Font("Times New Roman").FontSize(14).Bold();

                    var p3 = doc.InsertParagraph("ПОЛИТЕХНИЧЕСКИЙ КОЛЛЕДЖ");
                    p3.Alignment = Alignment.center;
                    p3.Font("Times New Roman").FontSize(14).Bold();

                    doc.InsertParagraph("");

                    var pHeader = doc.InsertParagraph("СПРАВКА");
                    pHeader.Alignment = Alignment.center;
                    pHeader.Font("Times New Roman").FontSize(14).Bold();

                    var pNumber = doc.InsertParagraph($"№ {DateTime.Now:yyyy/MM-dd}-{participation.ParticipationId}");
                    pNumber.Alignment = Alignment.center;
                    pNumber.Font("Times New Roman").FontSize(14);

                    doc.InsertParagraph("");

                    var pBody = doc.InsertParagraph();
                    pBody.Alignment = Alignment.both;
                    pBody.IndentationFirstLine = 35f;
                    pBody.LineSpacingAfter = 10f;

                    pBody.Append("Дана студенту группы ")
                         .Font("Times New Roman").FontSize(14);

                    pBody.Append($"{participation.Student?.Group?.GroupName ?? "..."} ")
                         .Font("Times New Roman").FontSize(14).Bold();

                    pBody.Append($"{participation.Student?.LastName} {participation.Student?.FirstName} {participation.Student?.MiddleName}")
                         .Font("Times New Roman").FontSize(14).Bold();

                    pBody.Append(" в том, что он(а) принимал(а) участие в мероприятии ")
                         .Font("Times New Roman").FontSize(14);

                    pBody.Append($"«{participation.Event?.EventName}»")
                         .Font("Times New Roman").FontSize(14).Bold().Italic();

                    doc.InsertParagraph("");

                    var pDetails = doc.InsertParagraph();
                    pDetails.IndentationBefore = 35f;

                    string dateStr = participation.Event?.EventDate.ToString("dd MMMM yyyy г.") ?? "Дата не указана";
                    string locStr = participation.Event?.Location ?? "Место не указано";
                    string roleStr = participation.Role?.RoleName ?? "Участник";

                    pDetails.Append($"Дата проведения: {dateStr}")
                            .Font("Times New Roman").FontSize(14);
                    pDetails.AppendLine();

                    pDetails.Append($"Место проведения: {locStr}")
                            .Font("Times New Roman").FontSize(14);
                    pDetails.AppendLine();

                    pDetails.Append($"Статус участия: {roleStr}")
                            .Font("Times New Roman").FontSize(14);

                    doc.InsertParagraph("");

                    var pFooter = doc.InsertParagraph("Справка дана для подтверждения уважительной причины отсутствия на учебных занятиях.");
                    pFooter.Font("Times New Roman").FontSize(14);
                    pFooter.IndentationFirstLine = 35f;

                    doc.InsertParagraph("");
                    doc.InsertParagraph("");

                    var table = doc.AddTable(1, 2);
                    table.Design = TableDesign.None;
                    table.Alignment = Alignment.center;

                    table.Rows[0].Cells[0].Paragraphs[0]
                        .Append("Зам. директора по ВР")
                        .Font("Times New Roman").FontSize(14).Bold();

                    table.Rows[0].Cells[1].Paragraphs[0]
                        .Append("_________________  Лазарева Л.А.")
                        .Font("Times New Roman").FontSize(14)
                        .Alignment = Alignment.right;

                    doc.InsertTable(table);

                    doc.InsertParagraph("");

                    var pDate = doc.InsertParagraph($"Дата выдачи: {DateTime.Now:dd.MM.yyyy}");
                    pDate.Font("Times New Roman").FontSize(12);
                    pDate.Alignment = Alignment.left;

                    doc.Save();
                }
            });
        }

        private string CalculateCourse(string groupName)
        {
            if (string.IsNullOrEmpty(groupName) || groupName.Length < 2) return "—";

            if (int.TryParse(groupName.Substring(0, 2), out int startYear))
            {
                int currentYear = DateTime.Now.Year;
                int currentMonth = DateTime.Now.Month;
                int fullStartYear = 2000 + startYear;

                int course = (currentYear - fullStartYear) + (currentMonth >= 9 ? 1 : 0);
                if (course <= 0) course = 1;
                return course.ToString();
            }
            return "—";
        }
    }
}