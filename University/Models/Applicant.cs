using System.Collections.Generic;
using System.Net.Sockets;
using static System.Net.Mime.MediaTypeNames;

namespace AdmissionConsole.Models
{
    // Модель абитуриента — только данные.
    public class Applicant
    {
        
        public int Id { get; set; }               // PK
        public string FullName { get; set; }     // ФИО
        public string Email { get; set; }        // Email для уведомлений

        //public string Role { get; set; } = "Applicant";

        // Навигационные свойства EF
        public List<Application> Applications { get; set; } = new();
        public List<Ticket> Tickets { get; set; } = new();
        

    }
}
