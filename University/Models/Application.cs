namespace AdmissionConsole.Models
{
    // Заявление абитуриента на конкретную специальность.
    public class Application
    {
        public int Id { get; set; }             // PK
        public int ApplicantId { get; set; }    // FK -> Applicant
        public string Specialty { get; set; }   // Название специальности

        public bool DocumentsChecked { get; set; } = false; // Была ли проверка документов
        public int ExamScore { get; set; } = 0;            // Балл по вступительному
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;  // Статус: Submitted/Accepted/Rejected

        public Applicant Applicant { get; set; } // Навигационное свойство

    }
}
