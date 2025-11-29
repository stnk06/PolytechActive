using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using PolytechActive.Models;
using PolytechActive.ViewModels.Editors;
using PolytechActive.Views.Windows;

namespace PolytechActive.Services
{
    public class DialogService : IDialogService
    {
        public void ShowMessage(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public bool Confirm(string message, string title)
        {
            return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

        public bool EditSpecialty(Specialty specialty)
        {
            var editorVm = new SpecialtyEditorViewModel(specialty);
            var window = new SpecialtyEditWindow { DataContext = editorVm };
            return window.ShowDialog() == true;
        }

        public bool EditStudentGroup(StudentGroup group)
        {
            using var db = App.CreateDbContext();
            var specialties = db.Specialties.ToList();

            if (!specialties.Any())
            {
                if (MessageBox.Show("Справочник специальностей пуст. Продолжить?", "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No)
                    return false;
            }

            var editorVm = new StudentGroupEditorViewModel(group, specialties);
            var window = new StudentGroupEditWindow { DataContext = editorVm };
            return window.ShowDialog() == true;
        }

        public bool EditEventType(EventType eventType)
        {
            var editorVm = new EventTypeEditorViewModel(eventType);
            var window = new EventTypeEditWindow { DataContext = editorVm };
            return window.ShowDialog() == true;
        }

        public bool EditStudent(Student student)
        {
            using var db = App.CreateDbContext();
            var groups = db.StudentGroups.OrderBy(g => g.GroupName).ToList();

            if (!groups.Any())
            {
                if (MessageBox.Show("Справочник учебных групп пуст. Продолжить?", "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No)
                    return false;
            }

            var editorVm = new StudentEditorViewModel(student, groups);
            var window = new StudentEditWindow { DataContext = editorVm };
            return window.ShowDialog() == true;
        }

        public bool EditEvent(Event eventItem)
        {
            using var db = App.CreateDbContext();
            var types = db.EventTypes.ToList();

            if (!types.Any())
            {
                if (MessageBox.Show("Справочник типов мероприятий пуст. Продолжить?", "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No)
                    return false;
            }

            var editorVm = new EventEditorViewModel(eventItem, types);
            var window = new EventEditWindow { DataContext = editorVm };
            return window.ShowDialog() == true;
        }

        public bool EditParticipation(EventParticipation participation)
        {
            using var db = App.CreateDbContext();

            var students = db.Students
                .Include(s => s.Group)
                .OrderBy(s => s.LastName)
                .ToList();

            var events = db.Events.OrderByDescending(e => e.EventDate).ToList();
            var roles = db.ParticipationRoles.ToList();

            string errors = "";
            if (!students.Any()) errors += "- Список студентов пуст\n";
            if (!events.Any()) errors += "- Список мероприятий пуст\n";
            if (!roles.Any()) errors += "- Справочник ролей пуст\n";

            if (!string.IsNullOrEmpty(errors))
            {
                if (MessageBox.Show($"Обнаружены пустые справочники:\n{errors}\nВы уверены, что хотите продолжить добавление?",
                    "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No)
                {
                    return false;
                }
            }

            if (participation.ParticipationId != 0)
            {
                if (!students.Any(s => s.StudentId == participation.StudentId))
                {
                    participation.StudentId = 0;
                    participation.Student = null;
                }

                if (!events.Any(e => e.EventId == participation.EventId))
                {
                    participation.EventId = 0;
                    participation.Event = null;
                }

                if (!roles.Any(r => r.RoleId == participation.RoleId))
                {
                    participation.RoleId = 0;
                    participation.Role = null;
                }
            }

            var editorVm = new EventParticipationEditorViewModel(participation, students, events, roles);
            var window = new EventParticipationEditWindow
            {
                DataContext = editorVm
            };

            return window.ShowDialog() == true;
        }
    }
}