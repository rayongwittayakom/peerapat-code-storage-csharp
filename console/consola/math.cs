using System;

namespace consola
{
    internal class Maths
    {
        static void Main()
        {
            Console.WriteLine("PLEASE ENTER YOUR NUMBER.com");
            string fuckyou = Console.ReadLine();
            if (double.TryParse(fuckyou, out double target))
            {
                Math.Abs(target);
                Math.Sqrt(target);
                Math.Pow(target, 2);
                Console.WriteLine("Result = " +  target);
            } else
            {
                Console.WriteLine("INVALID DATA");
            }
            
        }
    }
}
