namespace AdmissionConsole.Interfaces
{
    // Абстракция для отправки уведомлений.
    // консольная реализация
    public interface INotifier
    {
        void Notify(string to, string subject, string body);
    }
}
