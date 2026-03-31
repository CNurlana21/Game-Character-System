using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Game_Character_System
{
    internal class Warrior:Character
    {
        public override void Attack(Character enemy)
        {
            if (Health == 0)
            {
                Console.WriteLine($"{Name} ölüdür, attack edə bilməz!");
                return;
            }

            int damage = 20;
            enemy.Health -= damage;
            Console.WriteLine($"{Name} qılıncla vurdu! Damage: {damage}");
        }
    }
    
}
