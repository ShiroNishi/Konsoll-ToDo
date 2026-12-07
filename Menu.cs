using System;
using System.Collections.Generic;
using System.Text;

namespace Konsoll_ToDo
{
    internal class Menu
    {
        public void Show()
        {
            Console.WriteLine("\nHva vil du gjøre?");
            Console.WriteLine("Tast inn tall for å velge:");
            Console.WriteLine("  1. Legg til ny oppgave");
            Console.WriteLine("  2. Se beskrivelse og detaljer");
            Console.WriteLine("  3. Slett oppgave fra liste");
            var choice = Console.ReadLine();
        }
    }
}
