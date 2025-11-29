using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PolytechActive.Services;

namespace PolytechActive.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        private readonly IDialogService _dialogService;
        private readonly IExportService _exportService;
        private readonly IPdfExportService _pdfService;
        private readonly IWordExportService _wordService;

        [ObservableProperty]
        private ViewModelBase? _currentViewModel;

        public MainViewModel(IDialogService dialogService, IExportService exportService, IPdfExportService pdfService, IWordExportService wordService)
        {
            _dialogService = dialogService;
            _exportService = exportService;
            _pdfService = pdfService;
            _wordService = wordService;

            Title = "Polytech Active - Главная";

            NavigateToDashboard();
        }

        [RelayCommand]
        private void NavigateToDashboard()
        {
            Title = "Панель управления";
            CurrentViewModel = new DashboardViewModel(_dialogService, _pdfService);
        }

        [RelayCommand]
        private void NavigateToSpecialties()
        {
            Title = "Управление специальностями";
            CurrentViewModel = new SpecialtiesViewModel(_dialogService, _exportService);
        }

        [RelayCommand]
        private void NavigateToStudentGroups()
        {
            Title = "Учебные группы";
            CurrentViewModel = new StudentGroupsViewModel(_dialogService, _exportService);
        }

        [RelayCommand]
        private void NavigateToEventTypes()
        {
            Title = "Справочник видов мероприятий";
            CurrentViewModel = new EventTypesViewModel(_dialogService, _exportService);
        }

        [RelayCommand]
        private void NavigateToStudents()
        {
            Title = "База студентов";
            CurrentViewModel = new StudentsViewModel(_dialogService, _exportService, _wordService);
        }

        [RelayCommand]
        private void NavigateToEvents()
        {
            Title = "Календарь мероприятий";
            CurrentViewModel = new EventsViewModel(_dialogService, _exportService);
        }

        [RelayCommand]
        private void NavigateToParticipations()
        {
            Title = "Журнал участия студентов";
            CurrentViewModel = new EventParticipationsViewModel(_dialogService, _exportService, _wordService);
        }
    }
}