using Microsoft.EntityFrameworkCore;
using AdmissionConsole.Models;

namespace AdmissionConsole.Data
{
    // Контекст EF Core — отвечает за доступ к БД.
    // Конфигурация подключения будет задаваться в Program.cs через DI.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Applicant> Applicants => Set<Applicant>();
        public DbSet<Application> Applications => Set<Application>();
        public DbSet<Ticket> Tickets => Set<Ticket>();

        // Конфигурация схемы
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Applicant>()
                .HasMany(a => a.Applications)
                .WithOne(app => app.Applicant)
                .HasForeignKey(app => app.ApplicantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Applicant>()
                .HasMany(a => a.Tickets)
                .WithOne(t => t.Applicant)
                .HasForeignKey(t => t.ApplicantId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
