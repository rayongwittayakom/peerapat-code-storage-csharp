using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace consola
{
    internal class square
    {
        private static void Main()
        {
            Console.WriteLine("Please enter the width");
            if (!double.TryParse(Console.ReadLine(), out double width))
            {
                Console.WriteLine("Invalid input");
            }
            Console.WriteLine("Please enter the length");
            if (!double.TryParse(Console.ReadLine(), out double length))
            {
                Console.WriteLine("Invalid input");
            }
            double result = length * width;
            Console.WriteLine($"Result is {result}");
        }
    }
}
