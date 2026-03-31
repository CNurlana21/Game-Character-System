using System;
using System.Collections.Generic;
using System.Text;

namespace Game_Character_System
{
    abstract class Skill
    {
        public abstract void UseSkill(Character user, Character enemy);
    }

    class Fireball : Skill
    {
        public override void UseSkill(Character user, Character enemy)
        {
            if (user.Mana < 20)
            {
                Console.WriteLine("Mana çatmır!");
                return;
            }

            user.Mana -= 20;
            enemy.Health -= 30;

            Console.WriteLine($"{user.Name} Fireball istifadə etdi! 30 damage");
        }
    }
    class Heal : Skill
    {
        public override void UseSkill(Character user, Character target)
        {
            user.Health += 25;
            Console.WriteLine($"{user.Name} heal olundu! +25 health");
        }
    }
    class PowerStrike : Skill
    {
        public override void UseSkill(Character user, Character enemy)
        {
            enemy.Health -= 40;
            Console.WriteLine($"{user.Name} PowerStrike vurdu! 40 damage");
        }
    }
}
