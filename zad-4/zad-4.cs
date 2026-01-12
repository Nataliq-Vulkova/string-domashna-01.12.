using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Въведи низ с главни букви: ");
            string text = Console.ReadLine().ToUpper();   
            string lowerText = text.ToLower();
            Console.WriteLine($"Низът с малки букви е:");
            Console.WriteLine(lowerText);
        }
    }
}
