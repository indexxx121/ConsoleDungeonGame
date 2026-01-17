using game.MainGame;
using System;
using System.Collections.Generic;
using System.Text;

namespace game.Writes
{
    internal class StartGame
    {

        public static void Intro()
        {
            Console.ResetColor();
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Clear();
            GameIntro.StartIntro();
            while (true)
            {
                string answer = Console.ReadLine();
                if (answer.ToLower() == "yes")
                {
                    DungeonStart.DG();
                    break;

                }
                else if (answer.ToLower() == "no")
                {
                    Prison.SendPrison();
                    break;
                }

                else
                {
                    Console.Clear();
                    Console.WriteLine("Huh? Can you repeat that? Yes or no?!");
                }
            }
        }
    }
}
