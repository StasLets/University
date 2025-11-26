using AdmissionConsole.Models;

namespace AdmissionConsole.Data
{
    public static class DbSeeder
    {
        public static void SeedTestData(AppDbContext db)
        {
            if (db.Applicants.Any())
                return; // Уже заполнено

            var rnd = new Random();

            for (int i = 1; i <= 10; i++)
            {
                var applicant = new Applicant
                {
                    FullName = $"Студент Тестовый {i}",
                    Email = $"student{i}@mail.com"
                };

                db.Applicants.Add(applicant);
                db.SaveChanges();

                var app = new Application
                {
                    ApplicantId = applicant.Id,
                    Specialty = rnd.Next(0, 2) == 0 ? "Информатика" : "Математика",
                    DocumentsChecked = true,
                    ExamScore = rnd.Next(40, 100),
                    Status = ApplicationStatus.Submitted
                };

                db.Applications.Add(app);
                
                db.SaveChanges();
            }
            // создаём администратора
            //db.Applicants.Add(new Applicant
            //{
            //    FullName = "Администратор системы",
            //    Email = "admin@mail.com",
            //    Role = "Admin"
            //});
            //db.SaveChanges();

        }
    }


}
