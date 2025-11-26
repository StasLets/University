using AdmissionConsole.Interfaces;
using System;

namespace AdmissionConsole.UI.Commands
{
    public class ShowRatingCommand : IMenuCommand
    {
        private readonly IApplicationService _applications;
        public string Description => "Показать рейтинг";

        public ShowRatingCommand(IApplicationService applications)
        {
            _applications = applications;
        }

        public void Execute()
        {
            var list = _applications.GetRating();
            foreach (var a in list)
                Console.WriteLine($"{a.Id}. {a.Applicant.FullName} — {a.Specialty}, балл {a.ExamScore}");
        }
    }
}
