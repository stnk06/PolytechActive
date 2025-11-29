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
    public partial class SpecialtiesViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        private readonly IExportService _exportService;

        public SpecialtiesViewModel(IDialogService dialogService, IExportService exportService)
        {
            _dialogService = dialogService;
            _exportService = exportService;
            Title = "Справочник специальностей";
            LoadData();
        }

        [ObservableProperty]
        private ObservableCollection<Specialty> _specialtiesList = new();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(EditCommand))]
        [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
        private Specialty? _selectedSpecialty;

        [ObservableProperty]
        private string _searchText = string.Empty;

        private async void LoadData()
        {
            IsBusy = true;
            try
            {
                using var db = App.CreateDbContext();

                var list = await db.Specialties.ToListAsync();

                SpecialtiesList = new ObservableCollection<Specialty>(list);
            }
            catch (System.Exception ex)
            {
                _dialogService.ShowMessage($"Ошибка при загрузке данных: {ex.Message}", "Ошибка");
            }
            finally
            {
                IsBusy = false;
            }
        }


        [RelayCommand]
        private async Task Add()
        {
            var newSpecialty = new Specialty();

            if (_dialogService.EditSpecialty(newSpecialty))
            {
                try
                {
                    using var db = App.CreateDbContext();

                    db.Specialties.Add(newSpecialty);
                    await db.SaveChangesAsync();
                    SpecialtiesList.Add(newSpecialty);
                }
                catch (System.Exception ex)
                {
                    _dialogService.ShowMessage($"Не удалось сохранить специальность: {ex.Message}", "Ошибка БД");
                }
            }
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private async Task Edit()
        {
            if (SelectedSpecialty == null) return;

            if (_dialogService.EditSpecialty(SelectedSpecialty))
            {
                try
                {
                    using var db = App.CreateDbContext();
                    db.Specialties.Update(SelectedSpecialty);
                    await db.SaveChangesAsync();

                    LoadData();
                }
                catch (System.Exception ex)
                {
                    _dialogService.ShowMessage($"Не удалось обновить запись: {ex.Message}", "Ошибка БД");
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
            if (SelectedSpecialty == null) return;

            if (_dialogService.Confirm($"Вы действительно хотите удалить специальность '{SelectedSpecialty.SpecialtyName}'?", "Подтверждение удаления"))
            {
                try
                {
                    using var db = App.CreateDbContext();

                    db.Specialties.Remove(SelectedSpecialty);

                    await db.SaveChangesAsync();

                    SpecialtiesList.Remove(SelectedSpecialty);
                }
                catch (System.Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка удаления. Возможно, существуют группы, привязанные к этой специальности, что запрещает удаление.\n\nПодробности: {ex.Message}", "Ошибка БД");
                }
            }
        }

        [RelayCommand]
        private async Task Export()
        {
            if (SpecialtiesList == null || SpecialtiesList.Count == 0)
            {
                _dialogService.ShowMessage("Нет данных для экспорта.", "Информация");
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = $"Specialties_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                IsBusy = true;
                try
                {
                    await _exportService.ExportToExcelAsync(SpecialtiesList, saveFileDialog.FileName, "Specialties");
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
        private bool CanEditOrDelete()
        {
            return SelectedSpecialty != null;
        }
    }
}