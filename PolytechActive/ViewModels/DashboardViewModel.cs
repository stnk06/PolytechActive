using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PolytechActive.Models;
using PolytechActive.Services;
using PolytechActive.Data;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using Microsoft.Win32;

namespace PolytechActive.ViewModels
{
    public partial class DashboardViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        private readonly IPdfExportService _pdfService;

        public DashboardViewModel(IDialogService dialogService, IPdfExportService pdfService)
        {
            _dialogService = dialogService;
            _pdfService = pdfService;
            Title = "Панель управления";
            LoadStatistics();
        }

        [ObservableProperty] private int _totalStudents;
        [ObservableProperty] private int _totalGroups;
        [ObservableProperty] private int _totalEvents;
        [ObservableProperty] private int _totalParticipations;

        [ObservableProperty] private ObservableCollection<Event> _upcomingEvents = new();
        [ObservableProperty] private ObservableCollection<StudentStatsDto> _topStudents = new();


        private ISeries[] _participationByCourseSeries = Array.Empty<ISeries>();
        public ISeries[] ParticipationByCourseSeries
        {
            get => _participationByCourseSeries;
            set => SetProperty(ref _participationByCourseSeries, value);
        }

        private ISeries[] _activityByMonthSeries = Array.Empty<ISeries>();
        public ISeries[] ActivityByMonthSeries
        {
            get => _activityByMonthSeries;
            set => SetProperty(ref _activityByMonthSeries, value);
        }

        private Axis[] _activityXAxes = Array.Empty<Axis>();
        public Axis[] ActivityXAxes
        {
            get => _activityXAxes;
            set => SetProperty(ref _activityXAxes, value);
        }

        private async void LoadStatistics()
        {
            IsBusy = true;
            try
            {
                using var db = App.CreateDbContext();

                TotalStudents = await db.Students.CountAsync();
                TotalGroups = await db.StudentGroups.CountAsync();
                TotalEvents = await db.Events.CountAsync();
                TotalParticipations = await db.EventParticipations.CountAsync();

                var upcoming = await db.Events
                    .Include(e => e.EventType)
                    .Where(e => e.EventDate >= DateTime.Today)
                    .OrderBy(e => e.EventDate)
                    .Take(5)
                    .ToListAsync();
                UpcomingEvents = new ObservableCollection<Event>(upcoming);

                var topList = await db.EventParticipations
                    .GroupBy(ep => ep.Student)
                    .Select(g => new StudentStatsDto
                    {
                        FullName = g.Key.LastName + " " + g.Key.FirstName,
                        GroupName = g.Key.Group.GroupName,
                        ParticipationCount = g.Count()
                    })
                    .OrderByDescending(dto => dto.ParticipationCount)
                    .Take(5)
                    .ToListAsync();
                TopStudents = new ObservableCollection<StudentStatsDto>(topList);

                PrepareCharts(db);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage($"Ошибка: {ex.Message}", "Ошибка");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void PrepareCharts(PolytechContext db)
        {
            var courseStats = db.EventParticipations
                .Include(ep => ep.Student).ThenInclude(s => s.Group)
                .AsEnumerable()
                .GroupBy(ep => ep.Student.Group.GroupName.Length >= 2 ? ep.Student.Group.GroupName.Substring(0, 2) : "??")
                .Select(g => new { Year = g.Key, Count = g.Count() })
                .ToList();

            ParticipationByCourseSeries = courseStats.Select(x => new PieSeries<int>
            {
                Values = new int[] { x.Count },
                Name = $"Набор 20{x.Year}",
                InnerRadius = 50
            }).ToArray();

            var monthStats = db.Events
                .Where(e => e.EventDate >= DateTime.Today.AddMonths(-6))
                .AsEnumerable()
                .GroupBy(e => e.EventDate.ToString("MMM yyyy"))
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToList();

            if (monthStats.Any())
            {
                ActivityByMonthSeries = new ISeries[]
                {
                    new ColumnSeries<int>
                    {
                        Values = monthStats.Select(x => x.Count).ToArray(),
                        Name = "Мероприятий",
                        Fill = new SolidColorPaint(SKColors.CornflowerBlue)
                    }
                };

                ActivityXAxes = new Axis[]
                {
                    new Axis
                    {
                        Labels = monthStats.Select(x => x.Month).ToArray(),
                        LabelsRotation = 15
                    }
                };
            }
        }

        [RelayCommand]
        private async Task ExportToPdf()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = $"Report_{DateTime.Now:yyyyMMdd}.pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    await _pdfService.GenerateReportAsync(saveFileDialog.FileName, this);
                    _dialogService.ShowMessage("Отчет успешно сохранен в PDF!", "Успех");
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка при создании PDF: {ex.Message}", "Ошибка");
                }
            }
        }
    }

    public class StudentStatsDto
    {
        public string FullName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public int ParticipationCount { get; set; }
    }
}