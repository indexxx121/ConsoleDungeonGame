using System;
using System.Collections.Generic;
using System.Text;

namespace game.Writes
{
    internal class Prison
    {
        public static void SendPrison()
        {
            Console.Clear();
            Tools.Transition();
            Tools.Message("You fool! For your disobedience you shall be sentenced to death! Enjoy rotting, MUAHAHHA!");
            Tools.Message("You died.");
            Environment.Exit(0);

        }


    }
}
