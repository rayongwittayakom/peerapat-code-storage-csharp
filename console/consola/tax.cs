using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace consola
{
    internal class ZTax
    {
        private static void Main()
        {
            Console.WriteLine("Please enter the price");
            if (!float.TryParse(Console.ReadLine(), out float price))
            {
                Console.WriteLine("Invalid input");
                return;
            }
            Console.WriteLine("Please enter the tax rate");
            if (!float.TryParse(Console.ReadLine(), out float taxrate))
            {
                Console.WriteLine("Invalid input");
                return;
            }
            float result = price + (price * taxrate) / 100;
            Console.WriteLine($"Result is {result}");
        }
    }
}
