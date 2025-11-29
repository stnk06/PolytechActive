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
    public partial class StudentGroupsViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        private readonly IExportService _exportService;

        public StudentGroupsViewModel(IDialogService dialogService, IExportService exportService)
        {
            _dialogService = dialogService;
            _exportService = exportService;
            Title = "Справочник учебных групп";
            LoadData();
        }

        [ObservableProperty]
        private ObservableCollection<StudentGroup> _groupsList = new();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(EditCommand))]
        [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
        private StudentGroup? _selectedGroup;

        [ObservableProperty]
        private string _searchText = string.Empty;

        private async void LoadData()
        {
            IsBusy = true;
            try
            {
                using var db = App.CreateDbContext();

                var list = await db.StudentGroups
                                   .Include(g => g.Specialty)
                                   .ToListAsync();

                GroupsList = new ObservableCollection<StudentGroup>(list);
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
            var newGroup = new StudentGroup();

            if (_dialogService.EditStudentGroup(newGroup))
            {
                try
                {
                    using var db = App.CreateDbContext();

                    newGroup.Specialty = null;

                    db.StudentGroups.Add(newGroup);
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
            if (SelectedGroup == null) return;

            if (_dialogService.EditStudentGroup(SelectedGroup))
            {
                try
                {
                    using var db = App.CreateDbContext();

                    SelectedGroup.Specialty = null;

                    db.StudentGroups.Update(SelectedGroup);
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
            if (SelectedGroup == null) return;

            if (_dialogService.Confirm($"Удалить группу '{SelectedGroup.GroupName}'?", "Подтверждение"))
            {
                try
                {
                    using var db = App.CreateDbContext();
                    db.StudentGroups.Remove(SelectedGroup);
                    await db.SaveChangesAsync();
                    GroupsList.Remove(SelectedGroup);
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка удаления (возможно, в группе есть студенты): {ex.Message}", "Ошибка");
                }
            }
        }

        [RelayCommand]
        private async Task Export()
        {
            if (GroupsList == null || GroupsList.Count == 0)
            {
                _dialogService.ShowMessage("Нет данных для экспорта.", "Информация");
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = $"StudentGroups_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                IsBusy = true;
                try
                {
                    await _exportService.ExportToExcelAsync(GroupsList, saveFileDialog.FileName, "StudentGroups");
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

        private bool CanEditOrDelete() => SelectedGroup != null;
    }
}