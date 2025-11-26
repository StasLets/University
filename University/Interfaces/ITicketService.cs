using AdmissionConsole.Models;

namespace AdmissionConsole.Interfaces
{
    public interface ITicketService
    {
        Ticket CreateTicket(int applicantId, string message);
        IEnumerable<Ticket> GetOpenTickets();
        bool CloseTicket(int ticketId);
    }
}
