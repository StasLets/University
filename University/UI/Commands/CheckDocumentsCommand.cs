using AdmissionConsole.Interfaces;
using System;

namespace AdmissionConsole.UI.Commands
{
    public class CheckDocumentsCommand : IMenuCommand
    {
        private readonly IApplicationService _applications;
        public string Description => "Проверить документы";

        public CheckDocumentsCommand(IApplicationService applications)
        {
            _applications = applications;
        }

        public void Execute()
        {
            Console.Write("ID заявления: ");
            int appId = int.Parse(Console.ReadLine());

            if (_applications.CheckDocuments(appId))
                Console.WriteLine("Документы проверены.");
            else
                Console.WriteLine("Заявление не найдено.");
        }
    }
}
