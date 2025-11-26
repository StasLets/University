using AdmissionConsole.Data;
using AdmissionConsole.Interfaces;
using AdmissionConsole.Models;
using Microsoft.EntityFrameworkCore;

namespace AdmissionConsole.Services
{
    // Тикеты — простой CRUD.
    public class TicketService : ITicketService
    {
        private readonly AppDbContext _db;
        public TicketService(AppDbContext db)
        {
            _db = db;
        }

        public Ticket CreateTicket(int applicantId, string message)
        {
            var applicant = _db.Applicants.Find(applicantId);
            if (applicant == null) throw new ArgumentException("Applicant not found");

            var t = new Ticket
            {
                ApplicantId = applicantId,
                Message = message,
                Status = "Open"
            };

            _db.Tickets.Add(t);
            _db.SaveChanges();
            return t;
        }

        public IEnumerable<Ticket> GetOpenTickets() =>
            _db.Tickets.Include(t => t.Applicant).Where(t => t.Status == "Open").AsNoTracking().ToList();

        public bool CloseTicket(int ticketId)
        {
            var t = _db.Tickets.Find(ticketId);
            if (t == null) return false;
            t.Status = "Closed";
            _db.SaveChanges();
            return true;
        }
    }
}
