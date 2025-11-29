using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PolytechActive.Models;
using PolytechActive.Services;
using Microsoft.Win32;

namespace PolytechActive.ViewModels
{

    public partial class EventsViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        private readonly IExportService _exportService;

        public EventsViewModel(IDialogService dialogService, IExportService exportService)
        {
            _dialogService = dialogService;
            _exportService = exportService;
            Title = "Календарь мероприятий";

            _dateFrom = null;
            _dateTo = null;

            LoadData();
        }

        [ObservableProperty]
        private ObservableCollection<Event> _eventsList = new();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(EditCommand))]
        [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
        private Event? _selectedEvent;

        [ObservableProperty]
        private string _searchText = string.Empty;


        [ObservableProperty]
        private DateTime? _dateFrom;

        [ObservableProperty]
        private DateTime? _dateTo;

        partial void OnDateFromChanged(DateTime? value) => LoadData();
        partial void OnDateToChanged(DateTime? value) => LoadData();

        [RelayCommand]
        private void ClearDateFilter()
        {
            _dateFrom = null;
            _dateTo = null;
            OnPropertyChanged(nameof(DateFrom));
            OnPropertyChanged(nameof(DateTo));

            LoadData();
        }

        private async void LoadData()
        {
            IsBusy = true;
            try
            {
                using var db = App.CreateDbContext();

                IQueryable<Event> query = db.Events
                                            .Include(e => e.EventType)
                                            .OrderByDescending(e => e.EventDate);

                if (DateFrom.HasValue)
                {
                    query = query.Where(e => e.EventDate >= DateFrom.Value);
                }

                if (DateTo.HasValue)
                {
                    var nextDay = DateTo.Value.AddDays(1);
                    query = query.Where(e => e.EventDate < nextDay);
                }

                var list = await query.ToListAsync();
                EventsList = new ObservableCollection<Event>(list);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage($"Ошибка загрузки: {ex.Message}", "Ошибка");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task Add()
        {
            var newEvent = new Event { EventDate = DateTime.Now };

            if (_dialogService.EditEvent(newEvent))
            {
                try
                {
                    using var db = App.CreateDbContext();

                    newEvent.EventType = null;

                    db.Events.Add(newEvent);
                    await db.SaveChangesAsync();
                    LoadData();
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка сохранения: {ex.Message}", "Ошибка");
                }
            }
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private async Task Edit()
        {
            if (SelectedEvent == null) return;

            if (_dialogService.EditEvent(SelectedEvent))
            {
                try
                {
                    using var db = App.CreateDbContext();

                    SelectedEvent.EventType = null;

                    db.Events.Update(SelectedEvent);
                    await db.SaveChangesAsync();
                    LoadData();
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка обновления: {ex.Message}", "Ошибка");
                    LoadData();
                }
            }
            else
            {
                LoadData();
            }
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private async Task Delete()
        {
            if (SelectedEvent == null) return;

            if (_dialogService.Confirm($"Удалить мероприятие '{SelectedEvent.EventName}'?", "Подтверждение"))
            {
                try
                {
                    using var db = App.CreateDbContext();
                    db.Events.Remove(SelectedEvent);
                    await db.SaveChangesAsync();
                    EventsList.Remove(SelectedEvent);
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка удаления: {ex.Message}", "Ошибка");
                }
            }
        }

        [RelayCommand]
        private async Task Export()
        {
            if (EventsList == null || EventsList.Count == 0)
            {
                _dialogService.ShowMessage("Нет данных для экспорта.", "Информация");
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = $"Events_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                IsBusy = true;
                try
                {
                    await _exportService.ExportToExcelAsync(EventsList, saveFileDialog.FileName, "Events");
                    _dialogService.ShowMessage("Данные успешно экспортированы!", "Успех");
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка при экспорте: {ex.Message}", "Ошибка");
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }

        private bool CanEditOrDelete() => SelectedEvent != null;
    }
}