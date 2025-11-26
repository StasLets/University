using AdmissionConsole;
using AdmissionConsole.Data;
using AdmissionConsole.Interfaces;
using AdmissionConsole.Services;
using AdmissionConsole.UI;
using AdmissionConsole.UI.Commands;
using Microsoft.EntityFrameworkCore;

namespace AdmissionConsole;

internal class Program
{
    static void Main(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlite("Data Source=admission.db")
        .Options;


    using var db = new AppDbContext(options);

        // Генерация тестовых данных
        DbSeeder.SeedTestData(db);

        IApplicantService applicantService = new ApplicantService(db);
        INotifier notifier = new ConsoleNotifier();
        IApplicationService applicationService = new ApplicationService(db, notifier);
        ITicketService ticketService = new TicketService(db);

        var commands = new List<IMenuCommand>
        {
            new RegisterApplicantCommand(applicantService),
            new CreateApplicationCommand(applicationService),
            new CheckDocumentsCommand(applicationService),
            new EnterScoreCommand(applicationService),
            new ShowRatingCommand(applicationService),
            new AcceptApplicantCommand(applicationService),
            new CreateTicketCommand(ticketService),
            new ShowTicketsCommand(ticketService)
        };

        var menu = new Menu(commands);
        menu.Run();
    }


}
