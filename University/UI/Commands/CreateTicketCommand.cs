using AdmissionConsole.Interfaces;
using System;

namespace AdmissionConsole.UI.Commands
{
    public class CreateTicketCommand : IMenuCommand
    {
        private readonly ITicketService _tickets;
        public string Description => "Открыть тикет";

        public CreateTicketCommand(ITicketService tickets)
        {
            _tickets = tickets;
        }

        public void Execute()
        {
            Console.Write("ID абитуриента: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Сообщение: ");
            string msg = Console.ReadLine();

            var t = _tickets.CreateTicket(id, msg);
            if (t != null)
                Console.WriteLine($"Тикет создан (ID={t.Id}).");
            else
                Console.WriteLine("Абитуриент не найден.");
        }
    }
}
