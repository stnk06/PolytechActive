using PolytechActive.Models;

namespace PolytechActive.Services
{

    public interface IDialogService
    {

        void ShowMessage(string message, string title);
        bool Confirm(string message, string title);
        bool EditSpecialty(Specialty specialty);
        bool EditStudentGroup(StudentGroup group);
        bool EditEventType(EventType eventType);
        bool EditStudent(Student student);
        bool EditEvent(Event eventItem);
        bool EditParticipation(EventParticipation participation);
    }
}