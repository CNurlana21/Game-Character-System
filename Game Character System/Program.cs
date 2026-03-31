using Game_Character_System;

Warrior warrior = new Warrior { Name = "Thor", Health = 100, Mana = 20, Level = 1 };
Mage mage = new Mage { Name = "Huk", Health = 80, Mana = 100, Level = 1 };


warrior.AddSkill(new PowerStrike());
mage.AddSkill(new Fireball());
mage.AddSkill(new Heal());


warrior.Attack(mage);
Console.WriteLine("Mage health: " + mage.Health);


mage.UseSkill(0, warrior);
Console.WriteLine("Warrior health: " + warrior.Health);

mage.UseSkill(1, mage); 
Console.WriteLine("Mage health: " + mage.Health);


warrior.Attack(mage);


Console.WriteLine("Mage health: " + mage.Health);


mage.Attack(warrior);

