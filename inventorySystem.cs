using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
#pragma warning disable CS8600
#pragma warning disable CS8602
#pragma warning disable CS8601

namespace gameManager
{
    public class inventorySystem
    {
        private static bool combatItemUsed;

        public static bool DisplayCombatInventory(Player player)
        {
            combatItemUsed = false;
            DisplayInventory(player, true);
            return combatItemUsed;
        }

        public static T SelectByName<T>(IEnumerable<T> items, string input, Func<T, string> getName, string itemType)
            where T : class
        {
            string normalizedInput = NormalizeItemName(input);
            if (normalizedInput.Length == 0)
            {
                return null;
            }

            List<T> availableItems = items.ToList();
            List<T> matches = availableItems
                .Where(item => NormalizeItemName(getName(item)) == normalizedInput)
                .ToList();

            if (matches.Count == 0)
            {
                string prefix = normalizedInput.Substring(0, Math.Min(5, normalizedInput.Length));
                matches = availableItems
                    .Where(item =>
                    {
                        string[] nameParts = getName(item)
                            .Split(new[] { ' ', '-', '.', '/' }, StringSplitOptions.RemoveEmptyEntries);
                        return NormalizeItemName(getName(item)).StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                            (nameParts.Length > 0 && NormalizeItemName(nameParts[0]).StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
                    })
                    .Distinct()
                    .ToList();

                if (matches.Count == 0)
                {
                    matches = availableItems
                        .Where(item =>
                        {
                            string[] nameParts = getName(item)
                                .Split(new[] { ' ', '-', '.', '/' }, StringSplitOptions.RemoveEmptyEntries);
                            return nameParts.Length > 1 &&
                                NormalizeItemName(nameParts[1]).StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
                        })
                        .Distinct()
                        .ToList();
                }
            }

            if (matches.Count == 1)
            {
                return matches[0];
            }
            if (matches.Count == 0)
            {
                return null;
            }

            Console.WriteLine($"Multiple {itemType} match. Choose one by number, or type 'back':");
            for (int i = 0; i < matches.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {getName(matches[i])}");
            }

            while (true)
            {
                string choice = (Console.ReadLine() ?? string.Empty).Trim();
                if (choice.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }
                if (int.TryParse(choice, out int selection) && selection >= 1 && selection <= matches.Count)
                {
                    return matches[selection - 1];
                }
                Console.WriteLine($"Enter a number from 1 to {matches.Count}, or type 'back'.");
            }
        }

        private static string NormalizeItemName(string name)
        {
            return string.Concat((name ?? string.Empty).Where(char.IsLetterOrDigit));
        }

        public static void DisplayInventory(Player player, bool inCombat = false)
        {
            Console.WriteLine("Inventory:");
            Console.WriteLine($"Equipped Weapon: {player.equippedWeapon.Name}");
            Console.WriteLine(unlockedWeaponsDatabase.unlockedWeaponslist.Count > 0 ? "Unlocked Weapons: " + string.Join(", ", unlockedWeaponsDatabase.unlockedWeaponslist.Select(w => w.Name)) : "No unlocked weapons.");
            Console.WriteLine($"Medkits: {GameState.Medkits} | Rations: {GameState.Rations} | Field supplies: {GameState.FieldSupplies}");
            Console.WriteLine($"Scrap: {GameState.Scrap}");
            Console.WriteLine($"Weapon blueprints: {(WeaponLoot.Blueprints.Count > 0 ? string.Join(", ", WeaponLoot.Blueprints.Select(blueprint => blueprint.Name)) : "none")}");
            Console.WriteLine($"Pirate tokens: {GameState.PirateTokens}");
            Console.WriteLine("What would you like to do? (equip weapon/view weapon lore/use supplies/scrap weapon/armour/ammo/pirate token/back): ");
            string input = Console.ReadLine().ToLower();
            if (input == "equip weapon" || input == "equip")
            {
                if (player.perk.Name == "Apostle")
                {
                    Console.WriteLine("Apostle does not allow you to equip weapons. You must use your special ability instead.");
                    DisplayInventory(player, inCombat);
                }
                else
                {
                    Console.WriteLine("Enter the name of the weapon you want to equip: ");
                    string weaponName = Console.ReadLine() ?? string.Empty;
                    Weapons weaponToEquip = SelectByName(
                        unlockedWeaponsDatabase.unlockedWeaponslist, weaponName, weapon => weapon.Name, "weapons");
                    if (weaponToEquip != null)
                    {
                        player.EquipWeapon(weaponToEquip);
                        Console.WriteLine($"You have equipped {weaponToEquip.Name}.");
                    }
                    else
                    {
                        Console.WriteLine("Weapon not found in your unlocked weapons.");
                    }
                }
            }
            else if (input == "view weapon lore" || input == "lore" || input == "view lore")
            {
                Console.WriteLine("Enter the name of the weapon to view its lore: ");
                string weaponName = Console.ReadLine() ?? string.Empty;
                Weapons weaponToView = SelectByName(
                    unlockedWeaponsDatabase.unlockedWeaponslist, weaponName, weapon => weapon.Name, "weapons");
                if (weaponToView != null)
                {
                    Console.WriteLine($"Lore for {weaponToView.Name}: {weaponToView.Info}");
                }
                else
                {
                    Console.WriteLine("Weapon not found in your unlocked weapons.");
                }
            }
            else if (input == "use supplies" || input == "use item" || input == "supplies")
            {
                bool used = UseCombatSupplies(player);
                combatItemUsed |= inCombat && used;
                DisplayInventory(player, inCombat);
            }
            else if (input == "scrap weapon" || input == "scrap")
            {
                ScrapWeapon(player);
                DisplayInventory(player, inCombat);
            }
            else if (input == "ammo" || input == "reload")
            {
                AmmoSystem.AmmoMenu(player);
                DisplayInventory(player, inCombat);
            }
            else if (input == "armour" || input == "armor")
            {
                armourInventory(player, inCombat);
            }
            else if (input == "view lore" || input == "lore")
            {
                loreSystem.DisplayLore(player);
            }
            else if (input == "pirate token" || input == "token")
            {
                if (GameState.PirateTokens > 0 && unlockedWeaponsDatabase.pirateTokenUnlock(player))
                {
                    GameState.PirateTokens--;
                }
                else if (GameState.PirateTokens == 0)
                {
                    Console.WriteLine("You don't have a pirate token.");
                }
                DisplayInventory(player, inCombat);
            }
            else if (input == "back")
            {
                return;
            }
            else if (input == "secret give me op weapon please")
            {
                unlockedWeaponsDatabase.unlockWeapon(bossWeaponDatabase.sicklerMelee);
                DisplayInventory(player, inCombat);
            }
            else
            {
                Console.WriteLine("Invalid input. Please try again.");
                DisplayInventory(player, inCombat);
            }
        }

        public static bool UseCombatSupplies(Player player)
        {
            while (true)
            {
                Console.WriteLine($"Supplies — Medkits: {GameState.Medkits}, Rations: {GameState.Rations}, Field supplies: {GameState.FieldSupplies}.");
                Console.WriteLine("Use medkit, ration, field supplies, or type 'back':");
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (input.Equals("medkit", StringComparison.OrdinalIgnoreCase) || input.Equals("med", StringComparison.OrdinalIgnoreCase))
                {
                    if (GameState.Medkits <= 0)
                    {
                        Console.WriteLine("You don't have a medkit.");
                        continue;
                    }
                    if (player.Health >= player.maxHealth)
                    {
                        Console.WriteLine("You are already at full health.");
                        continue;
                    }

                    GameState.Medkits--;
                    int healing = Math.Min(40, player.maxHealth - player.Health);
                    player.Health += healing;
                    Console.WriteLine($"You use a medkit and recover {healing} health. ({player.Health}/{player.maxHealth})");
                    return true;
                }

                if (input.Equals("ration", StringComparison.OrdinalIgnoreCase) || input.Equals("rations", StringComparison.OrdinalIgnoreCase))
                {
                    if (GameState.Rations <= 0)
                    {
                        Console.WriteLine("You don't have a ration.");
                        continue;
                    }
                    int maxStamina = AbilitySystem.MaxStamina(player);
                    if (player.Stamina >= maxStamina)
                    {
                        Console.WriteLine("Your stamina is already full.");
                        continue;
                    }

                    GameState.Rations--;
                    int restored = Math.Min(30, maxStamina - player.Stamina);
                    player.Stamina += restored;
                    Console.WriteLine($"You use a ration and recover {restored} stamina.");
                    return true;
                }

                if (input.Equals("field supplies", StringComparison.OrdinalIgnoreCase) || input.Equals("supplies", StringComparison.OrdinalIgnoreCase))
                {
                    if (GameState.FieldSupplies <= 0)
                    {
                        Console.WriteLine("You don't have any field supplies.");
                        continue;
                    }
                    if (player.Health >= player.maxHealth && player.Stamina >= AbilitySystem.MaxStamina(player))
                    {
                        Console.WriteLine("You are already at full health and stamina.");
                        continue;
                    }

                    GameState.FieldSupplies--;
                    int healing = Math.Min(15, player.maxHealth - player.Health);
                    int restored = Math.Min(15, AbilitySystem.MaxStamina(player) - player.Stamina);
                    player.Health += healing;
                    player.Stamina += restored;
                    Console.WriteLine($"You use field supplies: +{healing} health and +{restored} stamina. ({player.Health}/{player.maxHealth} health)");
                    return true;
                }

                Console.WriteLine("Choose medkit, ration, field supplies, or back.");
            }
        }

        private static void ScrapWeapon(Player player)
        {
            List<Weapons> scrapOptions = unlockedWeaponsDatabase.unlockedWeaponslist
                .Where(weapon => !ReferenceEquals(weapon, player.equippedWeapon))
                .ToList();
            if (scrapOptions.Count == 0)
            {
                Console.WriteLine("You have no spare unlocked weapons to scrap.");
                return;
            }

            Console.WriteLine("Choose a spare weapon to scrap, or type 'back':");
            foreach (Weapons weapon in scrapOptions)
            {
                Console.WriteLine($"{weapon.Name} — {WeaponLoot.ScrapValue(weapon)} scrap");
            }

            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            if (choice.Equals("back", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Weapons selectedWeapon = SelectByName(scrapOptions, choice, weapon => weapon.Name, "weapons");
            if (selectedWeapon == null)
            {
                Console.WriteLine("No matching spare weapon was selected.");
                return;
            }

            int gainedScrap = WeaponLoot.ScrapValue(selectedWeapon);
            unlockedWeaponsDatabase.lockWeapon(selectedWeapon);
            GameState.Scrap += gainedScrap;
            Console.WriteLine($"You scrap {selectedWeapon.Name} for {gainedScrap} scrap. Total scrap: {GameState.Scrap}.");
        }

        public static void armourInventory(Player player, bool inCombat = false) // view the players unlocked helmets, chestplates and legs seperately, ask if they want to equip legs, chest or helm
        {
            Console.WriteLine("Armour Inventory:");
            ArmourTools.ShowLoadout(player); // equipped pieces, their defence and the total (null-safe after unequipping)
            Console.WriteLine(unlockedHelmetDictionary.unlockedHelmets.Count > 0 ? "Unlocked Helmets: " + string.Join(", ", unlockedHelmetDictionary.unlockedHelmets.Values.Select(h => h.Name)) : "No unlocked helmets.");
            Console.WriteLine(unlockedChestplateDictionary.unlockedChestplates.Count > 0 ? "Unlocked Chestplates: " + string.Join(", ", unlockedChestplateDictionary.unlockedChestplates.Values.Select(c => c.Name)) : "No unlocked chestplates.");
            Console.WriteLine(unlockedLegsDictionary.unlockedLegs.Count > 0 ? "Unlocked Legs: " + string.Join(", ", unlockedLegsDictionary.unlockedLegs.Values.Select(l => l.Name)) : "No unlocked legs.");
            Console.WriteLine("What would you like to do? (equip helmet/equip chestplate/equip legs/unequip helmet|chestplate|legs/compare/loadout/view armour lore/back): ");
            string input = Console.ReadLine().ToLower();
            if (input == "equip helmet" || input == "equip helm" || input == "equip head" )
            {
                Console.WriteLine("Enter the name of the helmet you want to equip: ");
                string helmetName = Console.ReadLine() ?? string.Empty;

                Helmet helmetToEquip = SelectByName(
                    unlockedHelmetDictionary.unlockedHelmets.Values, helmetName, helmet => helmet.Name, "helmets");

                if (helmetToEquip != null)
                {
                    unlockedHelmetDictionary.equipHelmet(player, helmetToEquip);
                    armourInventory(player, inCombat); // Call the method again
                }
                else
                {
                    Console.WriteLine("Helmet not found in your unlocked helmets.");
                    armourInventory(player, inCombat); // Call the method again
                }
            }
            else if (input == "equip chestplate" || input == "equip chest" || input == "equip torso")
            {
                Console.WriteLine("Enter the name of the chestplate you want to equip: ");
                string chestplateName = Console.ReadLine() ?? string.Empty;
                Chestplate chestplateToEquip = SelectByName(
                    unlockedChestplateDictionary.unlockedChestplates.Values, chestplateName, chestplate => chestplate.Name, "chestplates");
                if (chestplateToEquip != null)
                {
                    unlockedChestplateDictionary.equipChestplate(player, chestplateToEquip);
                    armourInventory(player, inCombat); // Call the method again
                }
                else
                {
                    Console.WriteLine("Chestplate not found in your unlocked chestplates.");
                    armourInventory(player, inCombat); // Call the method again to allow the player to try again
                }
            }
            else if (input == "equip legs" || input == "equip leg" || input == "equip pants")
            {
                Console.WriteLine("Enter the name of the legs you want to equip: ");
                string legsName = Console.ReadLine() ?? string.Empty;
                Legs legsToEquip = SelectByName(
                    unlockedLegsDictionary.unlockedLegs.Values, legsName, legs => legs.Name, "leg armour");
                if (legsToEquip != null)
                {
                    unlockedLegsDictionary.equipLegs(player, legsToEquip);
                    armourInventory(player, inCombat); // Call the method again
                }
                else
                {
                    Console.WriteLine("Legs not found in your unlocked legs.");
                    armourInventory(player, inCombat); // Call the method again to allow the player to try again
                }
            }
            else if (input == "view armour lore" || input == "view armour" || input == "view armor lore" || input == "view armor")
            {
                Console.WriteLine("Enter the name of the armour to view its lore: ");
                string armourName = Console.ReadLine() ?? string.Empty;
                Armour armourToView = SelectByName(
                    unlockedHelmetDictionary.unlockedHelmets.Values.Cast<Armour>()
                        .Concat(unlockedChestplateDictionary.unlockedChestplates.Values.Cast<Armour>())
                        .Concat(unlockedLegsDictionary.unlockedLegs.Values.Cast<Armour>()),
                    armourName, armour => armour.Name, "armour pieces");
                if (armourToView != null)
                {
                    Console.WriteLine($"Lore for {armourToView.Name}: {armourToView.Info}");
                    armourInventory(player, inCombat); // Call the method again
                }
                else
                {
                    Console.WriteLine("Armour not found in your unlocked armour.");
                    armourInventory(player, inCombat); // Call the method again to allow the player to try again
                }

            }
            else if (input == "loadout" || input == "view loadout")
            {
                ArmourTools.ShowLoadout(player);
                armourInventory(player, inCombat);
            }
            else if (input == "compare")
            {
                ArmourTools.Compare(player);
                armourInventory(player, inCombat);
            }
            else if (input.StartsWith("unequip"))
            {
                string slot = input.Replace("unequip", "").Trim();
                if (slot == "helm" || slot == "head") slot = "helmet";
                else if (slot == "chest" || slot == "torso") slot = "chestplate";
                else if (slot == "leg" || slot == "pants") slot = "legs";
                if (slot == "helmet" || slot == "chestplate" || slot == "legs")
                {
                    ArmourTools.Unequip(player, slot);
                }
                else
                {
                    Console.WriteLine("Unequip what? (helmet / chestplate / legs)");
                }
                armourInventory(player, inCombat);
            }
            else if (input == "back")
            {
                DisplayInventory(player, inCombat);
            }
            else
            {
                Console.WriteLine("Invalid input. Please try again.");
                armourInventory(player, inCombat); // Call the method again to allow the player to try again
            }
        }
    }
}
