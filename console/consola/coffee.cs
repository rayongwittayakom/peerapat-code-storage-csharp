using System;

namespace consola
{
    internal class Cofe
    {
        private static void Main()
        {
            const decimal price = 50m;

            Console.WriteLine("Please enter the amount of coffee");
            if (!int.TryParse(Console.ReadLine(), out int coffee) || coffee < 0)
            {
                Console.WriteLine("Please enter a valid, non-negative amount.");
                return;
            }

            Console.WriteLine("Are you a member? (True/False)");
            if (!bool.TryParse(Console.ReadLine(), out bool isMember))
            {
                Console.WriteLine("Invalid input");
                return;
            }

            decimal subtotal = price * coffee;

            if (isMember && coffee >= 3)
            {
                subtotal *= 0.80m;
            }
            else if (coffee >= 3)
            {
                subtotal *= 0.90m;
            } else if (coffee < 3)
            {
                subtotal *= 1.00m;
            }

            Console.WriteLine($"Subtotal is {subtotal}");
        }
    }
}
