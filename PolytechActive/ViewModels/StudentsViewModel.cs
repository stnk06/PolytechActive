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
    public partial class StudentsViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        private readonly IExportService _exportService;
        private readonly IWordExportService _wordService;

        public StudentsViewModel(IDialogService dialogService, IExportService exportService, IWordExportService wordService)
        {
            _dialogService = dialogService;
            _exportService = exportService;
            _wordService = wordService;
            Title = "База студентов";

            LoadData();
        }

        [ObservableProperty]
        private ObservableCollection<Student> _studentsList = new();

        [ObservableProperty]
        private ObservableCollection<StudentGroup> _groupsFilterList = new();

        [ObservableProperty]
        private StudentGroup? _selectedGroupFilter;

        partial void OnSelectedGroupFilterChanged(StudentGroup? value)
        {
            LoadData(reloadFilters: false);
        }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(EditCommand))]
        [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
        [NotifyCanExecuteChangedFor(nameof(GenerateCertificateCommand))]
        private Student? _selectedStudent;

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
                    var groups = await db.StudentGroups.OrderBy(g => g.GroupName).ToListAsync();
                    GroupsFilterList = new ObservableCollection<StudentGroup>(groups);
                }

                IQueryable<Student> query = db.Students
                                              .Include(s => s.Group)
                                              .ThenInclude(g => g.Specialty);

                if (SelectedGroupFilter != null)
                {
                    query = query.Where(s => s.GroupId == SelectedGroupFilter.GroupId);
                }

                var students = await query.ToListAsync();
                StudentsList = new ObservableCollection<Student>(students);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessage($"Ошибка загрузки данных: {ex.Message}", "Ошибка");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void ClearFilter()
        {
            SelectedGroupFilter = null;
        }

        [RelayCommand]
        private async Task Add()
        {
            var newStudent = new Student();

            if (_dialogService.EditStudent(newStudent))
            {
                try
                {
                    using var db = App.CreateDbContext();

                    newStudent.Group = null;

                    db.Students.Add(newStudent);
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
            if (SelectedStudent == null) return;

            if (_dialogService.EditStudent(SelectedStudent))
            {
                try
                {
                    using var db = App.CreateDbContext();

                    SelectedStudent.Group = null;

                    db.Students.Update(SelectedStudent);
                    await db.SaveChangesAsync();
                    LoadData(reloadFilters: false);
                }
                catch (Exception ex)
                {
                    _dialogService.ShowMessage($"Ошибка обновления: {ex.Message}", "Ошибка");
                    LoadData(reloadFilters: false);
                }
            }
            else
            {
                LoadData(reloadFilters: false);
            }
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private async Task Delete()
        {
            if (SelectedStudent == null) return;

            if (_dialogService.Confirm($"Удалить студента {SelectedStudent.LastName} {SelectedStudent.FirstName}?", "Подтверждение"))
            {
                try
                {
                    using var db = App.CreateDbContext();
                    db.Students.Remove(SelectedStudent);
                    await db.SaveChangesAsync();
                    StudentsList.Remove(SelectedStudent);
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
            if (StudentsList == null || StudentsList.Count == 0)
            {
                _dialogService.ShowMessage("Нет данных для экспорта.", "Информация");
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = $"Students_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                IsBusy = true;
                try
                {
                    await _exportService.ExportToExcelAsync(StudentsList, saveFileDialog.FileName, "Students");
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
        private async Task GenerateCertificate()
        {
            if (SelectedStudent == null) return;

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Word documents (*.docx)|*.docx",
                FileName = $"Справка_{SelectedStudent.LastName}_{DateTime.Now:yyyyMMdd}.docx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                IsBusy = true;
                try
                {
                    await _wordService.GenerateStudentCertificateAsync(SelectedStudent, saveFileDialog.FileName);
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

        private bool CanEditOrDelete() => SelectedStudent != null;
    }
}