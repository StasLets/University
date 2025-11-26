using AdmissionConsole.Interfaces;
using System;

namespace AdmissionConsole.UI.Commands
{
    public class ShowTicketsCommand : IMenuCommand
    {
        private readonly ITicketService _tickets;
        public string Description => "Список открытых тикетов";

        public ShowTicketsCommand(ITicketService tickets)
        {
            _tickets = tickets;
        }

        public void Execute()
        {
            var tickets = _tickets.GetOpenTickets();
            foreach (var t in tickets)
                Console.WriteLine($"#{t.Id} [{t.Status}] — {t.Applicant.FullName}: {t.Message}");
        }
    }
}
