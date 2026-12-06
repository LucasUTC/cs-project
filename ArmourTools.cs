#nullable disable
using System;
using System.Collections.Generic;

namespace gameManager
{
    // ------------------------------------------------------------------
    //  ARMOUR INVENTORY EXTRAS (todo #2)
    //  Your armourInventory menu could already equip pieces and view lore. This adds the rest of the
    //  feature list: view the full loadout, compare defence values and unequip pieces.
    //  It also lets the day events hand out armour pieces.
    // ------------------------------------------------------------------
    public static class ArmourTools
    {
        public static int TotalDefence(Player player)
        {
            int total = 0;
            if (player.equippedHelmet != null) total += player.equippedHelmet.Defence;
            if (player.equippedChestplate != null) total += player.equippedChestplate.Defence;
            if (player.equippedLegs != null) total += player.equippedLegs.Defence;
            return total;
        }

        private static string Describe(Armour piece)
        {
            return piece == null ? "(nothing equipped)" : $"{piece.Name} (Defence {piece.Defence})";
        }

        public static void ShowLoadout(Player player)
        {
            Console.WriteLine("Current loadout:");
            Console.WriteLine($"  Helmet:     {Describe(player.equippedHelmet)}");
            Console.WriteLine($"  Chestplate: {Describe(player.equippedChestplate)}");
            Console.WriteLine($"  Legs:       {Describe(player.equippedLegs)}");
            Console.WriteLine($"  Total defence: {TotalDefence(player)}  |  Health: {player.Health}/{player.maxHealth}");
        }

        private static List<Armour> UnlockedForSlot(string slot)
        {
            List<Armour> list = new List<Armour>();
            if (slot == "helmet")
            {
                foreach (Helmet h in unlockedHelmetDictionary.unlockedHelmets.Values) list.Add(h);
            }
            else if (slot == "chestplate")
            {
                foreach (Chestplate c in unlockedChestplateDictionary.unlockedChestplates.Values) list.Add(c);
            }
            else if (slot == "legs")
            {
                foreach (Legs l in unlockedLegsDictionary.unlockedLegs.Values) list.Add(l);
            }
            return list;
        }

        // "compare": pick a slot and an unlocked piece, see how its defence stacks up against what you wear.
        public static void Compare(Player player)
        {
            Console.WriteLine("Compare which slot? (helmet / chestplate / legs): ");
            string slot = (Console.ReadLine() ?? "").Trim().ToLower();
            if (slot != "helmet" && slot != "chestplate" && slot != "legs")
            {
                Console.WriteLine("Unknown slot.");
                return;
            }
            Armour equipped = slot == "helmet" ? (Armour)player.equippedHelmet
                            : slot == "chestplate" ? (Armour)player.equippedChestplate
                            : (Armour)player.equippedLegs;
            List<Armour> options = UnlockedForSlot(slot);
            Console.WriteLine("Unlocked: " + string.Join(", ", options.ConvertAll(a => $"{a.Name} ({a.Defence})")));
            Console.WriteLine("Enter the name of the piece to compare: ");
            string name = (Console.ReadLine() ?? "").Trim();
            Armour candidate = inventorySystem.SelectByName(options, name, armour => armour.Name, "armour pieces");
            if (candidate == null)
            {
                Console.WriteLine("That piece isn't in your unlocked armour.");
                return;
            }
            int current = equipped == null ? 0 : equipped.Defence;
            int difference = candidate.Defence - current;
            Console.WriteLine($"{candidate.Name}: {candidate.Defence} defence vs {Describe(equipped)}.");
            if (difference > 0) Console.WriteLine($"Equipping it would give you +{difference} defence.");
            else if (difference < 0) Console.WriteLine($"Equipping it would cost you {-difference} defence.");
            else Console.WriteLine("They offer the same defence.");
        }

        public static void Unequip(Player player, string slot)
        {
            if (slot == "helmet")
            {
                unlockedHelmetDictionary.unequipHelmet(player);
            }
            else if (slot == "chestplate")
            {
                unlockedChestplateDictionary.unequipChestplate(player);
            }
            else if (slot == "legs")
            {
                unlockedLegsDictionary.unequipLegs(player);
            }
        }

        // ---------- unlocking (used by day events) ----------

        public static void Unlock(Armour piece)
        {
            Helmet helmet = piece as Helmet;
            if (helmet != null)
            {
                unlockedHelmetDictionary.unlockHelmet(helmet);
                return;
            }
            Chestplate chestplate = piece as Chestplate;
            if (chestplate != null)
            {
                unlockedChestplateDictionary.unlockChestplate(chestplate);
                return;
            }
            Legs legs = piece as Legs;
            if (legs != null)
            {
                unlockedLegsDictionary.unlockLegs(legs);
            }
        }

        public static bool RollScavengeArmour()
        {
            if (!Dice.Chance(0.15))
            {
                return false;
            }

            Armour[] all = GetAllArmour();
            List<Armour> locked = all.Where(piece => !piece.unlockedStatus).ToList();
            if (locked.Count == 0)
            {
                return false;
            }

            string rarity = WeaponLoot.RollRarity(locked.Select(piece => piece.Rarity));
            List<Armour> pool = locked.Where(piece => piece.Rarity == rarity).ToList();
            Armour found = pool[Dice.Range(0, pool.Count)];
            Console.WriteLine($"You find a {rarity} piece of armour: {found.Name} ({found.Defence} defence).");
            Unlock(found);
            return true;
        }

        private static Armour[] GetAllArmour()
        {
            return new Armour[]
            {
                ArmourDatabase.M17, ArmourDatabase.Rook, ArmourDatabase.Strider,
                ArmourDatabase.Wraith, ArmourDatabase.Bulwark, ArmourDatabase.BastionGreaves
            };
        }

        // Unlocks a random piece you don't own yet. Returns false if you own everything.
        public static bool GiveRandomArmour()
        {
            Armour[] all = GetAllArmour();
            List<Armour> locked = new List<Armour>();
            foreach (Armour piece in all)
            {
                if (!piece.unlockedStatus)
                {
                    locked.Add(piece);
                }
            }
            if (locked.Count == 0)
            {
                return false;
            }
            Console.WriteLine("Underneath the supplies is a piece of armour!");
            Unlock(locked[Dice.Range(0, locked.Count)]);
            return true;
        }
    }
}
