using AdmissionConsole.Data;
using AdmissionConsole.Interfaces;
using AdmissionConsole.Models;
using Microsoft.EntityFrameworkCore;

namespace AdmissionConsole.Services
{
    // Логика управления заявлениями.
    public class ApplicationService : IApplicationService
    {
        private readonly AppDbContext _db;
        private readonly INotifier _notifier;

        public ApplicationService(AppDbContext db, INotifier notifier)
        {
            _db = db;
            _notifier = notifier;
        }

        public Application CreateApplication(int applicantId, string specialty)
        {
            // Простая валидация: абитуриент должен существовать.
            var applicant = _db.Applicants.Find(applicantId);
            if (applicant == null) throw new ArgumentException("Applicant not found");

            var app = new Application
            {
                ApplicantId = applicantId,
                Specialty = specialty,
                Status = ApplicationStatus.Submitted,
                DocumentsChecked = false,
                ExamScore = 0
            };

            _db.Applications.Add(app);
            _db.SaveChanges();

            // уведомление абитуриента (имитация)
            _notifier.Notify(applicant.Email, "Заявление получено", $"Ваше заявление на {specialty} зарегистрировано (ID={app.Id}).");

            return app;
        }

        public bool CheckDocuments(int applicationId)
        {
            var app = _db.Applications.Find(applicationId);
            if (app == null) return false;
            app.DocumentsChecked = true;
            _db.SaveChanges();
            return true;
        }

        public bool EnterExamScore(int applicationId, int score)
        {
            var app = _db.Applications.Find(applicationId);
            if (app == null) return false;
            app.ExamScore = score;
            _db.SaveChanges();
            return true;
        }

        public IEnumerable<Application> GetRating()
        {
            // Возвращаем только те заявления, у которых документы проверены,
            // отсортированные по убыванию балла.
            return _db.Applications
                      .Include(a => a.Applicant)
                      .Where(a => a.DocumentsChecked)
                      .OrderByDescending(a => a.ExamScore)
                      .AsNoTracking()
                      .ToList();
        }

        public bool Accept(int applicationId)
        {
            var app = _db.Applications.Include(a => a.Applicant).FirstOrDefault(a => a.Id == applicationId);
            if (app == null) return false;

            app.Status = ApplicationStatus.Accepted;
            _db.SaveChanges();

            _notifier.Notify(app.Applicant.Email, "Вы зачислены", $"Поздравляем! Вы зачислены на {app.Specialty} (ID заявки {app.Id}).");
            return true;
        }

        public Application GetById(int id) =>
            _db.Applications.Include(a => a.Applicant).FirstOrDefault(a => a.Id == id);
    }
}
