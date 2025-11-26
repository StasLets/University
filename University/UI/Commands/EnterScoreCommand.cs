using AdmissionConsole.Interfaces;
using System;

namespace AdmissionConsole.UI.Commands
{
    public class EnterScoreCommand : IMenuCommand
    {
        private readonly IApplicationService _applications;
        public string Description => "Ввести баллы экзамена";

        public EnterScoreCommand(IApplicationService applications)
        {
            _applications = applications;
        }

        public void Execute()
        {
            Console.Write("ID заявления: ");
            int appId = int.Parse(Console.ReadLine());

            Console.Write("Балл: ");
            int score = int.Parse(Console.ReadLine());

            if (_applications.EnterExamScore(appId, score))
                Console.WriteLine("Балл сохранён.");
            else
                Console.WriteLine("Ошибка: заявление не найдено.");
        }
    }
}
