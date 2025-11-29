using System.Threading.Tasks;
using PolytechActive.Models;

namespace PolytechActive.Services
{
    public interface IWordExportService
    {

        Task GenerateStudentCertificateAsync(Student student, string filePath);
        Task GenerateAbsenceCertificateAsync(EventParticipation participation, string filePath);
    }
}