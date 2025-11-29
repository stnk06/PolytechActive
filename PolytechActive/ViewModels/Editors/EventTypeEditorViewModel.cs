using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using PolytechActive.Models;

namespace PolytechActive.ViewModels.Editors
{
    public partial class EventTypeEditorViewModel : ObservableValidator
    {
        private readonly EventType _model;

        public EventTypeEditorViewModel(EventType eventType)
        {
            _model = eventType;
            _eventTypeName = eventType.EventTypeName;
            ValidateAllProperties();
        }
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Название вида обязательно")]
        [MinLength(3, ErrorMessage = "Название слишком короткое (минимум 3 символа)")]
        private string _eventTypeName = string.Empty;

        public void ApplyChanges()
        {
            _model.EventTypeName = EventTypeName;
        }
    }
}