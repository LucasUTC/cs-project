using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
namespace gameManager
{
    public class Humanoid // Base class for all humanoid characters
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int Stamina { get; set; }
        public int Strength { get; set; }
        public int Agility { get; set; }
        public int Intelligence { get; set; }
        public Weapons equippedWeapon { get; set; }
        public Boolean isAggressive { get; set; }
        public List<StatusEffect> StatusEffects { get; } = new List<StatusEffect>(); // active status effects (StatusEffects.cs)
        public List<OnHitEffect> OnHitEffects { get; } = new List<OnHitEffect>();    // effects this character's hits can inflict
        public Humanoid(string name, int health, int stamina, int strength, int agility, int intelligence, Boolean aggressive, Weapons weapon)
        {
            Name = name;
            Health = health;
            Stamina = stamina;
            Strength = strength;
            Agility = agility;
            Intelligence = intelligence;
            isAggressive = aggressive;
            equippedWeapon = weapon;
        }
    }

    public class Player : Humanoid // Player class inherits from Humanoid
    {
        public int maxHealth { get; set; }
        public Helmet equippedHelmet { get; set; }
        public Chestplate equippedChestplate { get; set; }
        public Legs equippedLegs { get; set; }
        public Perk perk { get; set; }
        public Player(string name, int health, int stamina, int strength, int agility, int intelligence, int maxHealth, Helmet helmet, Chestplate chestplate, Legs legs, Perk perk) : base(name, health, stamina, strength, agility, intelligence, false, WeaponDatabase.fists)
        {
            this.maxHealth = maxHealth;
            this.equippedHelmet = helmet;
            this.equippedChestplate = chestplate;
            this.equippedLegs = legs;
            this.perk = perk;
        }
        public void DisplayPlayerInfo()
        {
            Console.WriteLine($"Player: {Name}, Health: {Health}, Stamina: {Stamina}, Strength: {Strength}, Agility: {Agility}, Intelligence: {Intelligence}, Equipped Weapon: {equippedWeapon.Name}");
        }
        public void DisplayPlayerStats() // ignore name. write line by line to make it cleaner in console. 
        {
            Console.WriteLine($"Health: {Health}/{maxHealth}");
            Console.WriteLine($"Stamina: {Stamina}");
            Console.WriteLine($"Strength: {Strength}");
            Console.WriteLine($"Agility: {Agility}");
            Console.WriteLine($"Intelligence: {Intelligence}");
        }
        public void EquipWeapon(Weapons weapon)
        {
            this.equippedWeapon = weapon;
            Console.WriteLine($"{Name} has equipped {weapon.Name}.");
        }
    }
    public class Enemy : Humanoid // Enemy class inherits from Humanoid
    {
        string faction;
        public int StartingHealth { get; }
        public bool ScrapRewarded { get; set; }
        public Enemy(string name, int health, int stamina, int strength, int agility, int intelligence, Boolean aggressive, Weapons weapon, string faction) : base(name, health, stamina, strength, agility, intelligence, aggressive, weapon)
        {
            this.isAggressive = aggressive;
            aggressive = true;
            this.faction = faction;
            StartingHealth = health;
        }
        public void DisplayEnemyInfo()
        {
            Console.WriteLine($"Enemy: {Name}, Health: {Health}, Stamina: {Stamina}, Strength: {Strength}, Agility: {Agility}, Intelligence: {Intelligence}, Equipped Weapon: {equippedWeapon.Name}, Faction: {faction}");
        }

        // ---- Combat traits (used by the Decaying Winter enemies in Enemies.cs; all default to "off") ----
        public double DodgeChance { get; set; } = 0;
        public double ParryChance { get; set; } = 0;
        public double GrappleChance { get; set; } = 0;
        public double FirearmResistance { get; set; } = 0;
        public double DamageResistance { get; set; } = 0;
        public double BulletBlockChance { get; set; } = 0;

        public virtual bool TryAvoidAttack(Humanoid attacker)
        {
            if (DodgeChance > 0 && Dice.Chance(DodgeChance))
            {
                Console.WriteLine($"{Name} dodges {attacker.Name}'s attack!");
                return true;
            }
            return false;
        }
        public virtual int ModifyIncomingDamage(int damage, Humanoid attacker)
        {
            bool ranged = attacker.equippedWeapon is Ranged;
            if (ranged && BulletBlockChance > 0 && Dice.Chance(BulletBlockChance))
            {
                Console.WriteLine($"{Name} blocks the shot with their cover!");
                return 0;
            }
            if (ranged && FirearmResistance > 0)
            {
                damage = (int)(damage * (1.0 - FirearmResistance));
            }
            if (DamageResistance > 0)
            {
                damage = (int)(damage * (1.0 - DamageResistance));
            }
            if (ParryChance > 0 && damage > 0 && Dice.Chance(ParryChance))
            {
                Console.WriteLine($"{Name} parries, halving the damage!");
                damage = damage / 2;
            }
            return damage;
        }
        public virtual int ModifyOutgoingDamage(int damage)
        {
            if (GrappleChance > 0 && Dice.Chance(GrappleChance))
            {
                Console.WriteLine($"{Name} grapples you for extra damage!");
                return (int)(damage * 1.5);
            }
            return damage;
        }
        public virtual void OnBeforeAttack(Humanoid target) { }
    }

    public class KnifeScav : Enemy
    {
        public KnifeScav(string name, int health, int stamina, int strength, int agility, int intelligence, Boolean aggressive, Weapons weapon, string faction) : base(name, health, stamina, strength, agility, intelligence, aggressive, weapon, faction)
        {
            name = "Combat Knife Scavenger";
            health = 100;
            stamina = 50;
            strength = 5;
            agility = 5;
            intelligence = 5;
            this.isAggressive = aggressive;
            weapon = WeaponDatabase.fists;
        }
    }
    public class Boss : Enemy // Boss class inherits from Enemy
    {
        public Boss(string name, int health, int stamina, int strength, int agility, int intelligence, Boolean aggressive, Weapons weapon, string faction) : base(name, health, stamina, strength, agility, intelligence, aggressive, weapon, faction)
        {
            this.isAggressive = aggressive;
            aggressive = true;
        }
    }
    public class Sickler : Boss
    {
        public Sickler(string name, int health, int stamina, int strength, int agility, int intelligence, bool aggressive, Weapons weapon, string faction) : base(name, health, stamina, strength, agility, intelligence, aggressive, weapon, faction)
        {
            name = "Sickler";
            health = 500;
            stamina = 100;
            strength = 25;
            agility = 20;
            intelligence = 10;
            aggressive = true;
            weapon = bossWeaponDatabase.sicklerMelee;
            faction = "Cursed";
        }
    }

    public class Yosef : Boss
    {
        public Yosef(string name, int health, int stamina, int strength, int agility, int intelligence, bool aggressive, Weapons weapon, string faction) : base(name, health, stamina, strength, agility, intelligence, aggressive, weapon, faction)
        {
            name = "Yosef";
            health = 500;
            stamina = 100;
            strength = 25;
            agility = 999;
            intelligence = 15;
            aggressive = true;
            weapon = bossWeaponDatabase.machineGun;
            faction = "Raiders";

        }
    }

    static class EnemyDatabase // Database for enemies and bosses, only for tutorial as i plan to give these enemies their own class so i can regenerate them.
    {
        public static Enemy combatKnifeScavenger = new Enemy("Combat Knife Scavenger", 50, 50, 5, 5, 5, true, WeaponDatabase.fists, "Scavs");
        public static Boss SledgeQueenTutorial = new Boss("Sledge Queen", 130, 100, 20, 15, 10, true, WeaponDatabase.theDecimator, "Raiders"); // Remember to make this specific character have its own class in the future.
    }
}

