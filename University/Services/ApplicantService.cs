using AdmissionConsole.Data;
using AdmissionConsole.Interfaces;
using AdmissionConsole.Models;
using Microsoft.EntityFrameworkCore;

namespace AdmissionConsole.Services
{
    // Конкретная реализация работы с абитуриентами.
    // Внедряем контекст через конструктор (Dependency Inversion).
    public class ApplicantService : IApplicantService
    {
        private readonly AppDbContext _db;

        public ApplicantService(AppDbContext db)
        {
            _db = db;
        }

        public Applicant Register(string fullName, string email)
        {
            // Небольшая проверка: не регистрировать однофамильцев точно с таким же email.
            var exists = _db.Applicants.FirstOrDefault(a => a.Email == email);
            if (exists != null)
            {
                // возвращаем существующего, вместо создания дубля.
                return exists;
            }

            var applicant = new Applicant
            {
                FullName = fullName,
                Email = email
            };

            _db.Applicants.Add(applicant);
            _db.SaveChanges();

            return applicant;
        }

        public Applicant GetById(int id) =>
            _db.Applicants.Include(a => a.Applications).Include(a => a.Tickets).FirstOrDefault(a => a.Id == id);

        public IEnumerable<Applicant> GetAll() =>
            _db.Applicants.AsNoTracking().ToList();
    }
}
