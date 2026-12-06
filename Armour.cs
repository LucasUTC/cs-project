using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
#pragma warning disable CS8625

namespace gameManager
{
    public class Armour
    {
        public string Name { get; set; }
        public int Defence { get; set; }
        public string Info { get; set; }
        public string Rarity { get; set; } = "Common";
        public Boolean unlockedStatus { get; set; }
        public Armour(string name, int defence, string info, Boolean isUnlocked)
        {
            Name = name;
            Defence = defence;
            Info = info;
            this.unlockedStatus = isUnlocked;
        }
        public static void DisplayArmourInfo(Armour armour)
        {
            Console.WriteLine($"Armour: {armour.Name}, Defence: {armour.Defence}, Info: {armour.Info}");
        }
    }
    public class Helmet : Armour
    {
        public Helmet(string name, int defence, string info, Boolean isUnlocked) : base(name, defence, info, isUnlocked)
        {
        }
    }
    public class Chestplate : Armour
    {
        public Chestplate(string name, int defence, string info, Boolean isUnlocked) : base(name, defence, info, isUnlocked)
        {
        }
    }
    public class Legs : Armour
    {
        public Legs(string name, int defence, string info, Boolean isUnlocked) : base(name, defence, info, isUnlocked)
        {
        }
    }
    public class ArmourDatabase
    {
        public static Helmet basicHelmet = new Helmet("Basic Helmet", 5, "A basic helmet made of metal. Provides minimal protection.", true);
        public static Chestplate basicChestplate = new Chestplate("Basic Chestplate", 10, "A basic chestplate made of metal. Provides minimal protection.", true);
        public static Legs basicLegs = new Legs("Basic Leggings", 5, "Basic leggings made of metal. Provides minimal protection.", true);
        public static Helmet M17 = new Helmet("M-17", 20, "A military-grade helmet that provides excellent protection.", false) { Rarity = "Uncommon" };
        public static Chestplate Rook = new Chestplate("Rook", 40, "A militairy-grade chestplate designed for maximum mobility and protection.", false) { Rarity = "Rare" };
        public static Legs Strider = new Legs("Strider", 10, "Specialized, militairy-graded leggings for enhanced mobility.", false) { Rarity = "Common" };
        public static Helmet Wraith = new Helmet("Wraith", 30, "A sleek, high-tech helmet with advanced protective capabilities.", false) { Rarity = "Rare" };
        public static Chestplate Bulwark = new Chestplate("Bulwark", 60, "A heavily armored chestplate designed for maximum protection.", false) { Rarity = "Limited" };
        public static Legs BastionGreaves = new Legs("Bastion Greaves", 20, "Heavy-duty, spec-ops leggings for maximum protection.", false) { Rarity = "Uncommon" };
    }
    public class unlockedHelmetDictionary
    {
        public static Dictionary<string, Helmet> unlockedHelmets = new Dictionary<string, Helmet>();
        public static void unlockHelmet(Helmet helmet)
        {
            if (!unlockedHelmets.ContainsKey(helmet.Name))
            {
                unlockedHelmets.Add(helmet.Name, helmet);
                helmet.unlockedStatus = true;
                Console.WriteLine($"{helmet.Name} has been unlocked!");
            }
            else
            {
                Console.WriteLine($"{helmet.Name} is already unlocked.");
            }
        }
        public static void lockHelmet(Helmet helmet)
        {
            if (unlockedHelmets.ContainsKey(helmet.Name))
            {
                unlockedHelmets.Remove(helmet.Name);
                helmet.unlockedStatus = false;
                Console.WriteLine($"{helmet.Name} has been locked.");
            }
            else
            {
                Console.WriteLine($"{helmet.Name} is not unlocked.");
            }
        }
        public static void equipHelmet(Player player, Helmet helmet)
        {
            if (unlockedHelmets.ContainsKey(helmet.Name))
            {
                unequipHelmet(player);
                player.equippedHelmet = helmet;
                Console.WriteLine($"{player.Name} has equipped {helmet.Name}.");
                player.maxHealth += helmet.Defence; // Increase max health by helmet's defence value
                player.Health += helmet.Defence; // Increase current health by helmet's defence value
            }
            else
            {
                Console.WriteLine($"{helmet.Name} is not unlocked. Cannot equip.");
            }
        }
        public static void unequipHelmet(Player player)
        {
            if (player.equippedHelmet != null)
            {
                player.maxHealth -= player.equippedHelmet.Defence; // Decrease max health by helmet's defence value
                if (player.Health > player.maxHealth)
                {
                    player.Health = player.maxHealth; // Adjust current health if it exceeds new max health
                }
                if (player.Health <= 0)
                {
                    Console.WriteLine("You can not unequip this item right now: Your health is too low to unequip this item.");
                }
                else
                {
                    Console.WriteLine($"{player.Name} has unequipped {player.equippedHelmet.Name}.");
                    player.equippedHelmet = null;
                }
            }
            else
            {
                Console.WriteLine("No helmet is currently equipped.");
            }
        }
    }
    public class unlockedChestplateDictionary
    {
        public static Dictionary<string, Chestplate> unlockedChestplates = new Dictionary<string, Chestplate>();
        public static void unlockChestplate(Chestplate chestplate)
        {
            if (!unlockedChestplates.ContainsKey(chestplate.Name))
            {
                unlockedChestplates.Add(chestplate.Name, chestplate);
                chestplate.unlockedStatus = true;
                Console.WriteLine($"{chestplate.Name} has been unlocked!");
            }
            else
            {
                Console.WriteLine($"{chestplate.Name} is already unlocked.");
            }
        }
        public static void lockChestplate(Chestplate chestplate)
        {
            if (unlockedChestplates.ContainsKey(chestplate.Name))
            {
                unlockedChestplates.Remove(chestplate.Name);
                chestplate.unlockedStatus = false;
                Console.WriteLine($"{chestplate.Name} has been locked.");
            }
            else
            {
                Console.WriteLine($"{chestplate.Name} is not unlocked.");
            }
        }
        public static void equipChestplate(Player player, Chestplate chestplate)
        {
            if (unlockedChestplates.ContainsKey(chestplate.Name))
            {
                unequipChestplate(player);
                player.equippedChestplate = chestplate;
                Console.WriteLine($"{player.Name} has equipped {chestplate.Name}.");
                player.maxHealth += chestplate.Defence; // Increase max health by chestplate's defence value
                player.Health += chestplate.Defence; // Increase current health by chestplate's defence value
            }
            else
            {
                Console.WriteLine($"{chestplate.Name} is not unlocked. Cannot equip.");
            }
        }
        public static void unequipChestplate(Player player)
        {
            if (player.equippedChestplate != null)
            {
                player.maxHealth -= player.equippedChestplate.Defence; // Decrease max health by chestplate's defence value
                if (player.Health > player.maxHealth)
                {
                    player.Health = player.maxHealth; // Adjust current health if it exceeds new max health
                }
                if (player.Health <= 0)
                {
                    Console.WriteLine("You can not unequip this item right now: Your health is too low to unequip this item.");
                }
                else
                {
                    Console.WriteLine($"{player.Name} has unequipped {player.equippedChestplate.Name}.");
                    player.equippedChestplate = null;
                }
            }
            else
            {
                Console.WriteLine("No chestplate is currently equipped.");
            }
        }
    }
    public class unlockedLegsDictionary
    {
        public static Dictionary<string, Legs> unlockedLegs = new Dictionary<string, Legs>();
        public static void unlockLegs(Legs legs)
        {
            if (!unlockedLegs.ContainsKey(legs.Name))
            {
                unlockedLegs.Add(legs.Name, legs);
                legs.unlockedStatus = true;
                Console.WriteLine($"{legs.Name} has been unlocked!");
            }
            else
            {
                Console.WriteLine($"{legs.Name} is already unlocked.");
            }
        }
        public static void lockLegs(Legs legs)
        {
            if (unlockedLegs.ContainsKey(legs.Name))
            {
                unlockedLegs.Remove(legs.Name);
                legs.unlockedStatus = false;
                Console.WriteLine($"{legs.Name} has been locked.");
            }
            else
            {
                Console.WriteLine($"{legs.Name} is not unlocked.");
            }
        }
        public static void equipLegs(Player player, Legs legs)
        {
            if (unlockedLegs.ContainsKey(legs.Name))
            {
                unequipLegs(player);
                player.equippedLegs = legs;
                Console.WriteLine($"{player.Name} has equipped {legs.Name}.");
                player.maxHealth += legs.Defence; // Increase max health by legs' defence value
                player.Health += legs.Defence; // Increase current health by legs' defence value
            }
            else
            {
                Console.WriteLine($"{legs.Name} is not unlocked. Cannot equip.");
            }
        }
        public static void unequipLegs(Player player)
        {
            if (player.equippedLegs != null)
            {
                player.maxHealth -= player.equippedLegs.Defence; // Decrease max health by legs' defence value
                if (player.Health > player.maxHealth)
                {
                    player.Health = player.maxHealth; // Adjust current health if it exceeds new max health
                }
                if (player.Health <= 0)
                {
                    Console.WriteLine("You can not unequip this item right now: Your health is too low to unequip this item.");
                }
                else
                {
                    Console.WriteLine($"{player.Name} has unequipped {player.equippedLegs.Name}.");
                    player.equippedLegs = null;
                }
            }
            else
            {
                Console.WriteLine("No leggings are currently equipped.");
            }
        }
    }
    public class allArmourDictionary
    {
        public static Dictionary<string, Armour> allArmour = new Dictionary<string, Armour>();
        public static void initializeArmourDatabase()
        {
            addArmour(ArmourDatabase.basicHelmet);
            addArmour(ArmourDatabase.basicChestplate);
            addArmour(ArmourDatabase.basicLegs);
        }
        public static void addArmour(Armour armour)
        {
            if (!allArmour.ContainsKey(armour.Name))
            {
                allArmour.Add(armour.Name, armour);
                Console.WriteLine($"{armour.Name} has been added to the armour database.");
            }
            else
            {
                Console.WriteLine($"{armour.Name} is already in the armour database.");
            }
        }
    }
    public class unlockedArmourDictionary
    {
        public static Dictionary<string, Armour> unlockedArmour = new Dictionary<string, Armour>();
        public static void unlockArmour(Armour armour)
        {
            if (!unlockedArmour.ContainsKey(armour.Name))
            {
                unlockedArmour.Add(armour.Name, armour);
                armour.unlockedStatus = true;
                Console.WriteLine($"{armour.Name} has been unlocked!");
            }
            else
            {
                Console.WriteLine($"{armour.Name} is already unlocked.");
            }
        }
        public static void lockArmour(Armour armour)
        {
            if (unlockedArmour.ContainsKey(armour.Name))
            {
                unlockedArmour.Remove(armour.Name);
                armour.unlockedStatus = false;
                Console.WriteLine($"{armour.Name} has been locked.");
            }
            else
            {
                Console.WriteLine($"{armour.Name} is not unlocked.");
            }
        }
    }
}
