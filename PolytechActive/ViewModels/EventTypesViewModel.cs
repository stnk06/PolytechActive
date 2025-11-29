using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PolytechActive.Models;
using PolytechActive.Services;
using Microsoft.Win32;

namespace PolytechActive.ViewModels
{
    public partial class EventTypesViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        private readonly IExportService _exportService;

        public EventTypesViewModel(IDialogService dialogService, IExportService exportService)
        {
            _dialogService = dialogService;
            _exportService = exportService;
            Title = "Справочник видов мероприятий";
            LoadData();
        }

        [ObservableProperty]
        private ObservableCollection<EventType> _eventTypesList = new();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(EditCommand))]
        [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
        private EventType? _selectedEventType;

        [ObservableProperty]
        private string _searchText = string.Empty;

        private async void LoadData()
        {
            IsBusy = true;
            try
            {
                using var db = App.CreateDbContext();
                var list = await db.EventTypes.ToListAsync();
                EventTypesList = new ObservableCollection<EventType>(list);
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
            var newType = new EventType();

            if (_dialogService.EditEventType(newType))
            {
                try
                {
                    using var db = App.CreateDbContext();
                    db.EventTypes.Add(newType);
                    await db.SaveChangesAsync();
                    EventTypesList.Add(newType);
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
            if (SelectedEventType == null) return;

            if (_dialogService.EditEventType(SelectedEventType))
            {
                try
                {
                    using var db = App.CreateDbContext();
                    db.EventTypes.Update(SelectedEventType);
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
            if (SelectedEventType == null) return;

            if (_dialogService.Confirm($"Удалить вид мероприятия '{SelectedEventType.EventTypeName}'?", "Подтверждение"))
            {
                try
                {
                    using var db = App.CreateDbContext();
                    db.EventTypes.Remove(SelectedEventType);
                    await db.SaveChangesAsync();
                    EventTypesList.Remove(SelectedEventType);
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка удаления. Возможно, существуют мероприятия этого типа: {ex.Message}", "Ошибка");
                }
            }
        }

        [RelayCommand]
        private async Task Export()
        {
            if (EventTypesList == null || EventTypesList.Count == 0)
            {
                _dialogService.ShowMessage("Нет данных для экспорта.", "Информация");
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = $"EventTypes_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                IsBusy = true;
                try
                {
                    await _exportService.ExportToExcelAsync(EventTypesList, saveFileDialog.FileName, "EventTypes");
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

        private bool CanEditOrDelete() => SelectedEventType != null;
    }
}