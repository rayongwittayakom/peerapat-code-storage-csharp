
using System;

namespace consola
{
    internal class Automatic
    {
        static void Main()
        {
            Console.WriteLine("Please insert 10THB coin, one at a time");

            int coinvalue = 0;

            while (coinvalue < 40)
            {
                string tmp = Console.ReadLine();

                if (int.TryParse(tmp, out int value))
                {
                    if (value == 10)
                    {
                        coinvalue += value;
                        Console.WriteLine($"Current balance: {coinvalue} THB");
                    }
                    else
                    {
                        Console.WriteLine("Please insert a 10THB coin.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input.");
                }
            }

            Console.WriteLine("Payment complete!");
        }
    }
}
