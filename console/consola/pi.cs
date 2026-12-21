using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace consola
{
    internal class Pi
    {
        public static double pi = 3.145;

        private static void Main()
        {
            Console.WriteLine("Please enter the circumference");
            double.TryParse(Console.ReadLine(), out double circumference);
            double radius = circumference / (2 * Math.PI);
            double res = Math.Pow(radius, 2);
            double result = res * pi;
            Console.WriteLine($"Result is {result}");
        }
    }
}
