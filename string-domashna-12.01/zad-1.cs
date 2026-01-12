using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace string_domashna_12._01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Въведи низ: ");
            string niz = Console.ReadLine();
            string obyrnatNiz = "";
            for (int i = niz.Length - 1; i >= 0; i--)
            {
                obyrnatNiz += niz[i];
            }
            if (niz.Equals(obyrnatNiz))
            {
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("Низът е палиндром.");
                Console.ResetColor();
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Низът НЕ е палиндром.");
                Console.ResetColor();
            }


        }
    }
}
