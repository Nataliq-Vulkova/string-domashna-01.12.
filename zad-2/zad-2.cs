using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи низ: ");
            string text = Console.ReadLine();
            char[] simvoli = {'!','?',',','.',':' };
            foreach (char c in simvoli)
            {
                int count = 0;
                for (int i = 0; i < text.Length; i++)
                {
                    if (text[i] == c)
                    {
                        count++;
                    }
                }

                Console.WriteLine($"Символ '{c}' се среща {count} пъти.");
            }


        }
    }
}
