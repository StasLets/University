using AdmissionConsole.Models;

namespace AdmissionConsole.Interfaces
{
    // Интерфейс для работы с абитуриентами.
    
    public interface IApplicantService
    {
        Applicant Register(string fullName, string email);
        Applicant GetById(int id);
        IEnumerable<Applicant> GetAll();
    }
}
