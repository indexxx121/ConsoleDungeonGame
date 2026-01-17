using System;
using System.Collections.Generic;
using System.Text;

namespace game
{
    internal class CreatureController
    {
        List<Creature> creatures = new List<Creature>();
        Random random = new Random();

        public Creature GetRandomCreature()
        {
            Creature slime = new Creature("Slime", "Goo", 10, 5, false, false);
            creatures.Add(slime);
            Creature werewolf = new Creature("Werewolf", "The big bad wolf", 20, 5, true, false);
            creatures.Add(werewolf);
            int TypeCreature = random.Next(0, creatures.Count);
            return creatures[TypeCreature];
        }



    }
}
