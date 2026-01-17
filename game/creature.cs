using System;
using System.Collections.Generic;
using System.Text;

namespace game
{
    public class Creature
    {
        /// КОРОЧЕ ДОБАВИТЬ В СВОЙСТВА МОЖНО ЛИ ПОГОВОРИТЬ С НИМ И Т.Д ЧТОБЫ ПОТОМ В ТУЛЕ АКШН ВЫВОДИТЬ ТОЛЬКО ТЕ ВАРИАНТЫ КОТОРЫЕ БУДУТ РАБОТАТЬ!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        public string Name { get; set; }
        public string Description { get; set; }
        public int HP { get; set; }
        public int DMG { get; set; }
        public bool Talkable { get; set; }
        public bool Merchant {  get; set; }
        public Creature(string name, string description, int hp, int dmg, bool talkable, bool merchant)
        {

            Name = name;
            Description = description;
            HP = hp;
            DMG = dmg;
            Talkable = talkable;
            Merchant = merchant;
        }

        
       



    }
}
