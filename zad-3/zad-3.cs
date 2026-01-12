using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Въведи текст: ");
            string text = Console.ReadLine();
            text = text.Trim();
            string[] words = text.Split(' ');
            int count = words.Count();
            Console.WriteLine($"Броят на думите е -> {count}");


        }
    }
}
