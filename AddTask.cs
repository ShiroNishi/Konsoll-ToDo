using System;
using System.Collections.Generic;
using System.Text;

namespace Konsoll_ToDo
{
    internal class AddTask
    {
        public void Add()
        {
            var title = AddName();
        }

        public string AddName()
        {
            Console.WriteLine("Skriv navn på oppgaven");
            string? title = Console.ReadLine();
            return title;
        }
    }
}
