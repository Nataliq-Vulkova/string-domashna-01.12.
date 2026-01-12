using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_5
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            Console.Write("Въведи низ №1: ");
            string S1 = Console.ReadLine();
            Console.Write("Въведи низ №2: ");
            string S2 = Console.ReadLine();
            string result = "";
            for (int i = 0; i < S1.Length; i++)
            {
                char c = S1[i];
                if (c >= 'a' && c <= 'z' && !S2.Contains(c.ToString()))
                {
                    result += c;
                }

            }
            Console.WriteLine($"Резултат -> {result}");

        }
    }
}
