using System;
using System.Collections.Generic;
using System.Text;

namespace game
{
    internal class EventRandom
    {
        Random random = new Random();
        CreatureController mob = new CreatureController();
        public void EventRandomize()
        {
            int eventt = random.Next(0,1);
            if (eventt == 0)
            {
               Creature TypeCreature = mob.GetRandomCreature();
                
            }
        }
        
    }
}
