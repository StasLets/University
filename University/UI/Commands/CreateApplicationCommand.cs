using AdmissionConsole.Interfaces;
using System;

namespace AdmissionConsole.UI.Commands
{
    public class CreateApplicationCommand : IMenuCommand
    {
        private readonly IApplicationService _applications;
        public string Description => "Подать заявление";

        public CreateApplicationCommand(IApplicationService applications)
        {
            _applications = applications;
        }

        public void Execute()
        {
            Console.Write("ID абитуриента: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Специальность: ");
            string specialty = Console.ReadLine();

            var app = _applications.CreateApplication(id, specialty);
            if (app != null)
                Console.WriteLine($"Заявление создано. ID: {app.Id}");
            else
                Console.WriteLine("Абитуриент не найден.");
        }
    }
}
