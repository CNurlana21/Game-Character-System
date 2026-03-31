using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace Game_Character_System
{
    internal class Character
    {
        private string name;
        private int health;
        private int mana;
        private int level;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Health
        {
            get { return health; }
            set
            {
                if (value < 0)
                    health = 0;
                else
                    health = value;
            }
        }
        public int Mana
        {
            get { return mana; }
            set
            {
                if (value < 0)
                    mana = 0;
                else
                    mana = value;
            }
        }
        public int Level
        {
            get { return level; }
            set
            {
                if (value < 1)
                    level = 1;
                else
                    level = value;
            }
        }
        public List<Skill> Skills = new List<Skill>();

        public virtual void Attack(Character enemy)
        {
            Console.WriteLine($"{Name} sadə attack etdi.");
        }

        public void AddSkill(Skill skill)
        {
            Skills.Add(skill);
        }

        public void UseSkill(int i, Character enemy)
        {
            if (Health == 0)
            {
                Console.WriteLine($"{Name} ölüdür, skill istifadə edə bilməz!");
                return;
            }

            if (i >= 0 && i < Skills.Count)
            {
                Skills[i].UseSkill(this, enemy);
            }
        }
    }
}








    
