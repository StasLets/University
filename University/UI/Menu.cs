using AdmissionConsole.UI.Commands;
using System;
using System.Collections.Generic;

namespace AdmissionConsole.UI
{
    public class Menu
    {
        private readonly List<IMenuCommand> _commands = new();

        public Menu(IEnumerable<IMenuCommand> commands)
        {
            _commands.AddRange(commands);
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("==============================");
                Console.WriteLine(" СИСТЕМА ПРИЕМА АБИТУРИЕНТОВ ");
                Console.WriteLine("==============================");

                for (int i = 0; i < _commands.Count; i++)
                    Console.WriteLine($"{i + 1}. {_commands[i].Description}");
                Console.WriteLine($"{_commands.Count + 1}. Выход");

                Console.Write("Выбор: ");
                var cmdStr = Console.ReadLine();

                if (!int.TryParse(cmdStr, out int choice) || choice < 1 || choice > _commands.Count + 1)
                {
                    Console.WriteLine("Неизвестная команда.");
                    continue;
                }

                if (choice == _commands.Count + 1) return;

                _commands[choice - 1].Execute();
            }
        }
    }
}
