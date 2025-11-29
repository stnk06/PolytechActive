using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using PolytechActive.Models;

namespace PolytechActive.ViewModels.Editors
{
    public partial class EventParticipationEditorViewModel : ObservableValidator
    {
        private readonly EventParticipation _model;

        public EventParticipationEditorViewModel(
            EventParticipation model,
            List<Student> students,
            List<Event> events,
            List<ParticipationRole> roles)
        {
            _model = model;
            AvailableStudents = students;
            AvailableEvents = events;
            AvailableRoles = roles;

            if (model.StudentId != 0)
            {
                _selectedStudent = AvailableStudents.FirstOrDefault(s => s.StudentId == model.StudentId);
            }

            if (model.EventId != 0)
            {
                _selectedEvent = AvailableEvents.FirstOrDefault(e => e.EventId == model.EventId);
            }

            if (model.RoleId != 0)
            {
                _selectedRole = AvailableRoles.FirstOrDefault(r => r.RoleId == model.RoleId);
            }


            ValidateAllProperties();
        }

        public List<Student> AvailableStudents { get; }
        public List<Event> AvailableEvents { get; }
        public List<ParticipationRole> AvailableRoles { get; }

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Необходимо выбрать студента")]
        private Student? _selectedStudent;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Необходимо выбрать мероприятие")]
        private Event? _selectedEvent;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Необходимо указать роль/результат")]
        private ParticipationRole? _selectedRole;

        public void ApplyChanges()
        {
            if (SelectedStudent != null)
            {
                _model.StudentId = SelectedStudent.StudentId;
                _model.Student = SelectedStudent;
            }

            if (SelectedEvent != null)
            {
                _model.EventId = SelectedEvent.EventId;
                _model.Event = SelectedEvent;
            }

            if (SelectedRole != null)
            {
                _model.RoleId = SelectedRole.RoleId;
                _model.Role = SelectedRole;
            }
        }
    }
}