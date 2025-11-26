using AdmissionConsole.Interfaces;
using System;

namespace AdmissionConsole.UI.Commands
{
    public class RegisterApplicantCommand : IMenuCommand
    {
        private readonly IApplicantService _applicants;
        public string Description => "Регистрация абитуриента";

        public RegisterApplicantCommand(IApplicantService applicants)
        {
            _applicants = applicants;
        }

        public void Execute()
        {
            Console.Write("ФИО: ");
            string name = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            var a = _applicants.Register(name, email);
            Console.WriteLine($"Абитуриент зарегистрирован. ID: {a.Id}");
        }
    }
}
