namespace AdmissionConsole.Models
{
    // Тикеты техподдержки — простая модель обращения.
    public class Ticket
    {
        public int Id { get; set; }          // PK
        public int ApplicantId { get; set; } // FK -> Applicant
        public string Message { get; set; }  // Текст обращения
        public string Status { get; set; } = "Open"; // Open/Closed

        public Applicant Applicant { get; set; } // Навигация
    }
}
