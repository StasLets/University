using AdmissionConsole.Models;

namespace AdmissionConsole.Interfaces
{
    public interface IApplicationService
    {
        Application CreateApplication(int applicantId, string specialty);
        bool CheckDocuments(int applicationId);
        bool EnterExamScore(int applicationId, int score);
        IEnumerable<Application> GetRating();            // Сортированный список по баллам
        bool Accept(int applicationId);
        Application GetById(int id);
    }
}
