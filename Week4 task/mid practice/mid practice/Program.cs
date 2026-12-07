using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mid_practice
{
    

    // Base class: GameCharacter
    public class GameCharacter
    {
        protected string name;
        protected int health;
        protected int baseDamage;

        // No default (no-argument) constructor allowed; must provide proper details.
        public GameCharacter(string name, int health, int baseDamage)
        {
            this.name = name;
            this.health = Math.Max(0, health);
            this.baseDamage = baseDamage;
        }

        public virtual int Attack()
        {
            return baseDamage;
        }

        public void TakeDamage(int damage)
        {
            health = Math.Max(0, health - damage);
        }

        public bool IsAlive()
        {
            return health > 0;
        }

        public void DisplayStatus()
        {
            Console.WriteLine($"Character: {name} | Health: {health} | Alive: {IsAlive()}");
        }
    }

    // Derived class: Warrior
    public class Warrior : GameCharacter
    {
        private int armor;

        public Warrior(string name, int health, int baseDamage, int armor)
            : base(name, health, baseDamage)
        {
            this.armor = Math.Max(0, armor);
        }

        // Shield Bash: returns base damage + 5
        public int ShieldBash()
        {
            return baseDamage + 5;
        }

        // Block Damage: reduces incoming damage by armor, never below 0
        public void BlockDamage(int incomingDamage)
        {
            int damageAfterArmor = Math.Max(0, incomingDamage - armor);
            TakeDamage(damageAfterArmor);
        }

        public void DisplayArmor()
        {
            Console.WriteLine($"Warrior {name} Armor: {armor}");
        }
    }

    // Derived class: Mage
    public class Mage : GameCharacter
    {
        private int mana;

        public Mage(string name, int health, int baseDamage, int mana)
            : base(name, health, baseDamage)
        {
            this.mana = Math.Max(0, mana);
        }

        // Cast Spell: requires at least 10 mana, consumes 10 mana, returns base damage + 20. Otherwise returns 0.
        public int CastSpell()
        {
            if (mana >= 10)
            {
                mana -= 10;
                return baseDamage + 20;
            }
            return 0;
        }

        public void RestoreMana(int amount)
        {
            if (amount > 0)
            {
                mana += amount;
            }
        }

        public void DisplayMana()
        {
            Console.WriteLine($"Mage {name} Current Mana: {mana}");
        }
    }

    // Driver Code
    public class Program
    {
        public static void Main(string[] args)
        {
            // Testing Warrior
            Console.WriteLine("--- Testing Warrior ---");
            Warrior warrior = new Warrior("Thorin", 100, 15, 5);
            warrior.DisplayStatus();
            warrior.DisplayArmor();
            Console.WriteLine($"Shield Bash Damage: {warrior.ShieldBash()}");

            warrior.BlockDamage(25); // 25 incoming - 5 armor = 20 damage taken
            Console.WriteLine("After taking blocked damage (25 incoming):");
            warrior.DisplayStatus();

            Console.WriteLine("\n--- Testing Mage ---");
            Mage mage = new Mage("Gandalf", 80, 10, 15);
            mage.DisplayStatus();
            mage.DisplayMana();

            Console.WriteLine($"Cast Spell Damage: {mage.CastSpell()}");
            mage.DisplayMana();

            // Try casting again (mana left is 5, so it should fail and return 0)
            Console.WriteLine($"Cast Spell Damage (Low Mana): {mage.CastSpell()}");

            mage.RestoreMana(20);
            mage.DisplayMana();
        }
    }
}
