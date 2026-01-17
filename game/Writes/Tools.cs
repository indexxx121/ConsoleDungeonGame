using System;
using System.Collections.Generic;
using System.Text;

namespace game.Writes
{
    internal class Tools
    {
        public static void Message(string message)
        {
            Console.WriteLine(message);
            Console.ReadLine();
            Console.Clear();
        }
        public static void Transition()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.White;
            Console.Clear();
            Thread.Sleep(1000);
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.Clear();
            Thread.Sleep(1000);
            Console.BackgroundColor = ConsoleColor.DarkGray;
            Console.Clear();
            Thread.Sleep(1000);
            Console.ResetColor();
            Console.Clear();
        }
        public static void Actions()
        {
         
        }
    }
}
