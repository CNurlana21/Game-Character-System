using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Game_Character_System
{
    internal class Mage : Character
    {
        public override void Attack(Character enemy)
        {
            if (Health == 0)
            {
                Console.WriteLine($"{Name} ölüdür, attack edə bilməz!");
                return;
            }

            if (Mana < 10)
            {
                Console.WriteLine($"{Name} kifayət qədər mana yoxdur!");
                return;
            }

            Mana -= 10;
            int damage = 25;
            enemy.Health -= damage;
            Console.WriteLine($"{Name} sehr etdi! Damage: {damage} (Mana -10)");
        }
        class Heal : Skill
        {
            public override void UseSkill(Character user, Character enemy)
            {
                user.Health += 25;
                Console.WriteLine($"{user.Name} heal olundu! +25 health");
            }
        }
        class PowerStrike : Skill
        {
            public override void UseSkill(Character user, Character target)
            {
                target.Health -= 40;
                Console.WriteLine($"{user.Name} PowerStrike vurdu! 40 damage");
            }
        }

    }
}

