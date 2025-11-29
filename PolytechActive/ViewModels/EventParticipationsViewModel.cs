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
    public partial class EventParticipationsViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        private readonly IExportService _exportService;
        private readonly IWordExportService _wordService;

        public EventParticipationsViewModel(IDialogService dialogService, IExportService exportService, IWordExportService wordService)
        {
            _dialogService = dialogService;
            _exportService = exportService;
            _wordService = wordService;
            Title = "Журнал участия";
            LoadData();
        }

        [ObservableProperty]
        private ObservableCollection<EventParticipation> _participationsList = new();

        [ObservableProperty]
        private ObservableCollection<Event> _eventsFilterList = new();

        [ObservableProperty]
        private Event? _selectedEventFilter;

        partial void OnSelectedEventFilterChanged(Event? value) => LoadData(reloadFilters: false);

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(EditCommand))]
        [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
        [NotifyCanExecuteChangedFor(nameof(GenerateAbsenceCertificateCommand))]
        private EventParticipation? _selectedParticipation;

        [ObservableProperty]
        private string _searchText = string.Empty;

        private async void LoadData(bool reloadFilters = true)
        {
            IsBusy = true;
            try
            {
                using var db = App.CreateDbContext();

                if (reloadFilters)
                {
                    var events = await db.Events.OrderByDescending(e => e.EventDate).ToListAsync();
                    EventsFilterList = new ObservableCollection<Event>(events);
                }

                IQueryable<EventParticipation> query = db.EventParticipations
                    .Include(ep => ep.Student).ThenInclude(s => s.Group)
                    .Include(ep => ep.Event)
                    .Include(ep => ep.Role);

                if (SelectedEventFilter != null)
                {
                    query = query.Where(ep => ep.EventId == SelectedEventFilter.EventId);
                }

                var list = await query.ToListAsync();
                ParticipationsList = new ObservableCollection<EventParticipation>(list);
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
        private void ClearFilter()
        {
            SelectedEventFilter = null;
        }

        [RelayCommand]
        private async Task Add()
        {
            var newParticipation = new EventParticipation();

            if (_dialogService.EditParticipation(newParticipation))
            {
                try
                {
                    using var db = App.CreateDbContext();

                    bool exists = await db.EventParticipations.AnyAsync(ep =>
                        ep.StudentId == newParticipation.StudentId &&
                        ep.EventId == newParticipation.EventId);

                    if (exists)
                    {
                        _dialogService.ShowMessage("Этот студент уже зарегистрирован на данное мероприятие.", "Дубликат");
                        return;
                    }

                    newParticipation.Student = null;
                    newParticipation.Event = null;
                    newParticipation.Role = null;

                    db.EventParticipations.Add(newParticipation);
                    await db.SaveChangesAsync();

                    LoadData(reloadFilters: false);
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
            if (SelectedParticipation == null) return;

            EventParticipation? freshEntity;
            using (var dbCheck = App.CreateDbContext())
            {
                freshEntity = await dbCheck.EventParticipations
                    .Include(ep => ep.Student)
                    .Include(ep => ep.Event)
                    .Include(ep => ep.Role)
                    .FirstOrDefaultAsync(ep => ep.ParticipationId == SelectedParticipation.ParticipationId);
            }

            if (freshEntity == null)
            {
                _dialogService.ShowMessage("Эта запись была удалена или изменена в базе данных. Список будет обновлен.", "Рассинхронизация");
                LoadData(reloadFilters: true);
                return;
            }

            if (_dialogService.EditParticipation(freshEntity))
            {
                try
                {
                    using var db = App.CreateDbContext();

                    var entityToSave = await db.EventParticipations.FindAsync(freshEntity.ParticipationId);
                    if (entityToSave != null)
                    {
                        entityToSave.StudentId = freshEntity.StudentId;
                        entityToSave.EventId = freshEntity.EventId;
                        entityToSave.RoleId = freshEntity.RoleId;

                        await db.SaveChangesAsync();
                        LoadData(reloadFilters: false);
                    }
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка обновления: {ex.Message}", "Ошибка");
                    LoadData(reloadFilters: false);
                }
            }
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private async Task Delete()
        {
            if (SelectedParticipation == null) return;

            if (_dialogService.Confirm("Удалить запись об участии?", "Подтверждение"))
            {
                try
                {
                    using var db = App.CreateDbContext();
                    var entityToDelete = await db.EventParticipations.FindAsync(SelectedParticipation.ParticipationId);

                    if (entityToDelete != null)
                    {
                        db.EventParticipations.Remove(entityToDelete);
                        await db.SaveChangesAsync();
                        ParticipationsList.Remove(SelectedParticipation);
                    }
                    else
                    {
                        _dialogService.ShowMessage("Запись уже была удалена из базы.", "Инфо");
                        ParticipationsList.Remove(SelectedParticipation);
                    }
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
            if (ParticipationsList == null || ParticipationsList.Count == 0)
            {
                _dialogService.ShowMessage("Нет данных для экспорта.", "Информация");
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = $"Participations_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                IsBusy = true;
                try
                {
                    await _exportService.ExportToExcelAsync(ParticipationsList, saveFileDialog.FileName, "Participations");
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

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private async Task GenerateAbsenceCertificate()
        {
            if (SelectedParticipation == null) return;


            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Word documents (*.docx)|*.docx",
                FileName = $"Справка_отсутствие_{SelectedParticipation.Student?.LastName ?? "Студент"}_{DateTime.Now:yyyyMMdd}.docx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                IsBusy = true;
                try
                {
                    await _wordService.GenerateAbsenceCertificateAsync(SelectedParticipation, saveFileDialog.FileName);
                    _dialogService.ShowMessage("Справка успешно создана!", "Успех");
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка при создании документа: {ex.Message}", "Ошибка");
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }

        private bool CanEditOrDelete() => SelectedParticipation != null;
    }
}