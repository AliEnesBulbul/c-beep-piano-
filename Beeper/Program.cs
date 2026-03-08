using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Beeper
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("1-9 tusları ile muzik calabilirsiniz.");
            Console.WriteLine("You can play music with 1-9 keys on your keyboard.");
            Console.WriteLine("Cıkmak icin esc/To exit press esc.");

            while (true)
            {
                ConsoleKeyInfo Key = Console.ReadKey(true);
                if (Key.Key == ConsoleKey.Escape) break;

                switch (Key.Key)
                {
                    case ConsoleKey.D1:
                        Console.Beep(262, 500); // Do
                        break;

                    case ConsoleKey.D2:
                        Console.Beep(294, 500); // Re
                        break;

                    case ConsoleKey.D3:
                        Console.Beep(330, 500); // Mi
                        break;

                    case ConsoleKey.D4:
                        Console.Beep(349, 500); // Fa
                        break;

                    case ConsoleKey.D5:
                        Console.Beep(392, 500); // Sol
                        break;

                    case ConsoleKey.D6:
                        Console.Beep(440, 500); // La
                        break;

                    case ConsoleKey.D7:
                        Console.Beep(494, 500); // Si
                        break;

                    case ConsoleKey.D8:
                        Console.Beep(523, 500); // Do 
                        break;

                    case ConsoleKey.D9:
                        Console.Beep(587, 500);
                        break;
                }

            }
        }
    }
}
