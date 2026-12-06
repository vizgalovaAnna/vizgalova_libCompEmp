using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole
{
    public static class ConsoleInput
    {
        public static int ReadInt(string prompt)
        {
            int result;
            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out result))
            {
                Console.WriteLine("Введите целое число.");
                Console.Write(prompt);
            }
            return result;
        }

        public static string? ReadString(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        public static bool Confirm(string prompt = "Продолжить? (y/n): ")
        {
            Console.Write(prompt);
            while (true)
            {
                var input = Console.ReadLine()?.Trim().ToLower();
                if (input == "y" || input == "yes" || input == "да" || input == "д") return true;
                if (input == "n" || input == "no" || input == "нет" || input == "н") return false;
                Console.WriteLine("Введите 'y' да или 'n' нет.");
            }
        }
    }
}