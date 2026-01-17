using game;
using game.Writes;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.Arm;
internal class Program
{
    private static void Main(string[] args)
    {
    
        Console.ResetColor();
        Console.BackgroundColor = ConsoleColor.DarkGray;
        Console.ForegroundColor = ConsoleColor.White;
        StartGame.Intro();
    }
}