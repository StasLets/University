using AdmissionConsole.Interfaces;
using System;

namespace AdmissionConsole.UI.Commands
{
    public class AcceptApplicantCommand : IMenuCommand
    {
        private readonly IApplicationService _applications;
        public string Description => "Зачислить абитуриента";

        public AcceptApplicantCommand(IApplicationService applications)
        {
            _applications = applications;
        }

        public void Execute()
        {
            Console.Write("ID заявления: ");
            int appId = int.Parse(Console.ReadLine());

            if (_applications.Accept(appId))
                Console.WriteLine("Абитуриент зачислен.");
            else
                Console.WriteLine("Ошибка: заявление не найдено.");
        }
    }
}
