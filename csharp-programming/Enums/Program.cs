using System;

namespace Enums
{
    // Top-level enum: internal by default.
    enum Level
    {
        Low,
        Mid,
        Hard
    }

    internal class Program
    {
        // Nested enum: private by default.
        enum Colors
        {
            Red,
            Green,
            Blue
        }

        static void Main(string[] args)
        {
            Level lvl = Level.Mid;

            Console.WriteLine(lvl);
            Console.WriteLine((int)lvl);

            Colors color = Colors.Red;

            Console.WriteLine(color);
            Console.WriteLine((int)color);
        }
    }
}