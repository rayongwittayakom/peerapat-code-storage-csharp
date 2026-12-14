using System;

namespace consola
{
    internal class write
    {
        public static void Write(string text)
        {
            Console.WriteLine(text);
        }
        static void Main()
        {
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            Write("What is your favorite movie?");
            string movie = Console.ReadLine();
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
            Write("What is your favorite food?");
            string favfood = Console.ReadLine();
            Write($"Your favorite movie is {movie} and your favorite food is {favfood}");
        }
    }
}
