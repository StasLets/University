using AdmissionConsole.Interfaces;

namespace AdmissionConsole.Services
{
    // Простейшая реализация уведомлений — печать в консоль.
    
    public class ConsoleNotifier : INotifier
    {
        public void Notify(string to, string subject, string body)
        {
            Console.WriteLine($"[NOTIFY] To: {to}; Subject: {subject}");
            Console.WriteLine($"        {body}");
        }
    }
}
