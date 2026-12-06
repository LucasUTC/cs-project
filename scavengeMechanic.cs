using System;
using System.Collections.Generic;

namespace gameManager
{
    public static class scavengeMode
    {
        private sealed class ScavengeLocation
        {
            public string Name { get; }
            public string Description { get; }
            public int SupplyChance { get; }
            public int HazardChance { get; }

            public ScavengeLocation(string name, string description, int supplyChance, int hazardChance)
            {
                Name = name;
                Description = description;
                SupplyChance = supplyChance;
                HazardChance = hazardChance;
            }
        }

        // These are named areas from the Decaying Winter map. The descriptions and
        // ASCII diagrams are original approximations for this console adaptation.
        private static readonly List<ScavengeLocation> Locations = new List<ScavengeLocation>
        {
            new ScavengeLocation("Outpost", "A cluster of buildings with plenty of places to search.", 60, 20),
            new ScavengeLocation("Mountain", "A steep, exposed route with a clear view over the surrounding area.", 45, 15),
            new ScavengeLocation("Valley", "A low-lying stretch of snow with limited cover.", 30, 35),
            new ScavengeLocation("Crash Site", "Scattered wreckage and containers half-buried in the snow.", 55, 25),
            new ScavengeLocation("Crossroads / Helipad", "An open junction with very little shelter.", 25, 30),
            new ScavengeLocation("Castle", "A heavily guarded structure where elite scavengers and the Sledge Queen may be encountered.", 55, 35),
            new ScavengeLocation("Tower", "An isolated structure overlooking the surrounding terrain.", 40, 25)
        };

        public static void StartScavenge(Player player)
        {
            const int searchesAvailable = 3;
            int searchesRemaining = searchesAvailable;
            bool keepScavenging = true;

            GameState.ClearConsole();
            GameState.Location = "Wasteland";
            MapArt.DisplayWorldMap();
            Console.WriteLine("SUPPLY SEARCH: Choose an area for each search.");
            Console.WriteLine("You have three searches. You can visit different areas each time.");

            while (keepScavenging && searchesRemaining > 0)
            {
                Console.WriteLine();
                Console.WriteLine($"Searches remaining: {searchesRemaining}");
                Console.WriteLine("Choose a location (enter its number or name), 'inventory', 'map' or 'exit':");
                DisplayLocations();

                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input.Equals("inventory", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("inv", StringComparison.OrdinalIgnoreCase))
                {
                    inventorySystem.DisplayInventory(player);
                    continue;
                }

                if (input.Equals("dev pirate token", StringComparison.OrdinalIgnoreCase))
                {
                    GameState.PirateTokens = Math.Max(1, GameState.PirateTokens);
                    Console.WriteLine("Developer test: one pirate token is available in your inventory.");
                    continue;
                }

                if (input.Equals("map", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("m", StringComparison.OrdinalIgnoreCase))
                {
                    MapArt.DisplayWorldMap();
                    continue;
                }

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    keepScavenging = false;
                    Console.WriteLine("You return to the Safe Zone.");
                    break;
                }

                ScavengeLocation? location = FindLocation(input);
                if (location == null)
                {
                    Console.WriteLine("That location wasn't recognised. Choose one of the listed areas.");
                    continue;
                }

                GameState.Location = location.Name;
                DisplayLocationScene(location.Name);
                Console.WriteLine(location.Description);
                Console.WriteLine("You begin searching...");
                ResolveSearch(player, location);
                searchesRemaining--;
            }

            GameState.Location = "Safe Zone";
            if (searchesRemaining == 0)
            {
                Console.WriteLine();
                Console.WriteLine("Your search allowance is used up. You head back to the Safe Zone.");
            }
        }

        private static void DisplayLocations()
        {
            for (int i = 0; i < Locations.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {Locations[i].Name} — {Locations[i].Description}");
            }
        }

        private static ScavengeLocation? FindLocation(string input)
        {
            int number;
            if (int.TryParse(input, out number) && number >= 1 && number <= Locations.Count)
            {
                return Locations[number - 1];
            }

            foreach (ScavengeLocation location in Locations)
            {
                if (location.Name.Equals(input, StringComparison.OrdinalIgnoreCase) ||
                    (location.Name == "Crossroads / Helipad" &&
                     (input.Equals("crossroads", StringComparison.OrdinalIgnoreCase) ||
                      input.Equals("helipad", StringComparison.OrdinalIgnoreCase))))
                {
                    return location;
                }
            }
            return null;
        }

        private static void ResolveSearch(Player player, ScavengeLocation location)
        {
            WeaponLoot.RollPirateToken();

            if (location.Name == "Castle")
            {
                int encounterRoll = Random.Shared.Next(1, 101);
                if (encounterRoll <= 10)
                {
                    Console.WriteLine("The Sledge Queen steps from the castle shadows and blocks your way!");
                    fightEnemy.Fight(player, new SledgeQueen());
                    return;
                }

                if (encounterRoll <= 80)
                {
                    Console.WriteLine("An elite Sledgehammer Scavenger spots you among the castle ruins!");
                    fightEnemy.Fight(player, EnemyFactory.Create("Sledgehammer Scavenger"));
                    return;
                }
            }

            int stationRoll = Dice.Range(1, 101);
            if (stationRoll <= 12)
            {
                VisitScrapper(player);
            }
            else if (stationRoll <= 17)
            {
                VisitCraftingBench();
            }

            WeaponLoot.RollScavengeWeapon();
            ArmourTools.RollScavengeArmour();

            int roll = Random.Shared.Next(1, 101);

            if (roll <= location.SupplyChance)
            {
                FindScavengeSupplies(player);
                return;
            }

            if (roll <= location.SupplyChance + location.HazardChance)
            {
                int effect = Dice.Range(1, 3);
                if (effect == 1)
                {
                    Console.WriteLine("A patch of unstable ground shifts underfoot.");
                    if (AskScavengeChoice("Press through it or retreat?", "press", "retreat"))
                    {
                        if (Dice.Chance(0.5))
                        {
                            int loss = Math.Min(5, player.Health - 1);
                            player.Health -= Math.Max(0, loss);
                            Console.WriteLine("The ground gives way. You scramble across but take a hit.");
                            if (loss > 0) Console.WriteLine($"You lose {loss} health. ({player.Health}/{player.maxHealth})");
                        }
                        else
                        {
                            Console.WriteLine("You pick your way across without getting hurt and search the ground as you go.");
                            if (Dice.Range(1, 101) <= location.SupplyChance)
                            {
                                FindScavengeSupplies(player);
                            }
                            else
                            {
                                Console.WriteLine("Your quick search turns up nothing.");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("You retreat carefully and leave the area safely.");
                    }
                }
                else
                {
                    Console.WriteLine("You hear movement nearby.");
                    if (AskScavengeChoice("Investigate the noise or leave?", "investigate", "leave"))
                    {
                        int investigationRoll = Dice.Range(1, 101);
                        if (investigationRoll <= 55)
                        {
                            Console.WriteLine("The movement was an ambush!");
                            fightEnemy.Fight(player, EnemyFactory.RandomScavengeEncounter(GameState.CurrentDay));
                        }
                        else
                        {
                            int suppliesFound = Dice.Range(1, 3);
                            GameState.FieldSupplies += suppliesFound;
                            Console.WriteLine($"You find a hidden supply cache with {suppliesFound} field supply bundle(s). Total: {GameState.FieldSupplies}.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("You leave the area without drawing attention.");
                    }
                }
                return;
            }

            if (Random.Shared.Next(1, 101) <= 12)
            {
                string note = $"You found an old field note while searching {location.Name}. It mentions abandoned supply routes and activity around Eden-227.";
                GameState.AddStory("Field Note — " + location.Name, note);
            }
            else
            {
                Console.WriteLine("Nothing useful turns up. The snow has covered most traces of the old supplies.");
            }
        }

        private static void VisitScrapper(Player player)
        {
            Console.WriteLine("You come across a scrapper's sheltered workshop.");
            List<Weapons> scrapOptions = unlockedWeaponsDatabase.unlockedWeaponslist
                .Where(weapon => !ReferenceEquals(weapon, player.equippedWeapon))
                .ToList();
            if (scrapOptions.Count == 0)
            {
                Console.WriteLine("You have no spare unlocked weapons to scrap.");
                return;
            }

            Console.WriteLine("Scrap one spare weapon for materials, or type 'back':");
            for (int i = 0; i < scrapOptions.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {scrapOptions[i].Name} ({WeaponLoot.ScrapValue(scrapOptions[i])} scrap)");
            }

            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            if (choice.Equals("back", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Weapons weaponToScrap = null;
            if (int.TryParse(choice, out int selection) && selection >= 1 && selection <= scrapOptions.Count)
            {
                weaponToScrap = scrapOptions[selection - 1];
            }
            else
            {
                weaponToScrap = inventorySystem.SelectByName(scrapOptions, choice, weapon => weapon.Name, "weapons");
            }

            if (weaponToScrap == null)
            {
                Console.WriteLine("No weapon was scrapped.");
                return;
            }

            int scrapGained = WeaponLoot.ScrapValue(weaponToScrap);
            unlockedWeaponsDatabase.lockWeapon(weaponToScrap);
            GameState.Scrap += scrapGained;
            Console.WriteLine($"You scrap {weaponToScrap.Name} for {scrapGained} scrap. Total scrap: {GameState.Scrap}.");
        }

        private static void VisitCraftingBench()
        {
            Console.WriteLine("You find a neglected crafting bench with a battered blueprint case.");
            WeaponLoot.RollBlueprint();
            List<Weapons> blueprints = WeaponLoot.Blueprints.ToList();
            if (blueprints.Count == 0)
            {
                Console.WriteLine("There are no blueprints here to craft.");
                return;
            }

            Console.WriteLine($"Scrap available: {GameState.Scrap}. Choose a blueprint to craft, or type 'back':");
            for (int i = 0; i < blueprints.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {blueprints[i].Name} ({WeaponLoot.BlueprintCost(blueprints[i])} scrap)");
            }

            string choice = (Console.ReadLine() ?? string.Empty).Trim();
            if (choice.Equals("back", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Weapons blueprint = null;
            if (int.TryParse(choice, out int selection) && selection >= 1 && selection <= blueprints.Count)
            {
                blueprint = blueprints[selection - 1];
            }
            else
            {
                blueprint = inventorySystem.SelectByName(blueprints, choice, weapon => weapon.Name, "blueprints");
            }

            if (blueprint != null)
            {
                WeaponLoot.CraftBlueprint(blueprint);
            }
            else
            {
                Console.WriteLine("No blueprint was selected.");
            }
        }

        private static void FindScavengeSupplies(Player player)
        {
            int supplyType = Random.Shared.Next(1, 4);
            if (supplyType == 1)
            {
                int healing = Math.Min(20, player.maxHealth - player.Health);
                if (healing > 0)
                {
                    player.Health += healing;
                    Console.WriteLine($"You find a sealed medical pack and recover {healing} health. ({player.Health}/{player.maxHealth})");
                }
                else
                {
                    GameState.Medkits++;
                    Console.WriteLine($"You find a sealed medical pack and store it for later. Medkits: {GameState.Medkits}.");
                }
            }
            else if (supplyType == 2)
            {
                int maxStamina = AbilitySystem.MaxStamina(player);
                int restored = Math.Min(20, maxStamina - player.Stamina);
                if (restored > 0)
                {
                    player.Stamina += restored;
                    Console.WriteLine($"You find a ration pouch and recover {restored} stamina.");
                }
                else
                {
                    GameState.Rations++;
                    Console.WriteLine($"You find a ration pouch and store it for later. Rations: {GameState.Rations}.");
                }
            }
            else
            {
                GameState.FieldSupplies++;
                Console.WriteLine($"You recover a bundle of useful field supplies. Supplies secured: {GameState.FieldSupplies}.");
            }
        }

        private static bool AskScavengeChoice(string prompt, string affirmative, string negative)
        {
            while (true)
            {
                Console.WriteLine($"{prompt} ({affirmative}/{negative})");
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input.Equals(affirmative, StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("y", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                if (input.Equals(negative, StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("no", StringComparison.OrdinalIgnoreCase) ||
                    input.Equals("n", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                Console.WriteLine($"Please enter '{affirmative}' or '{negative}'.");
            }
        }

        private static void DisplayLocationScene(string location)
        {
            switch (location)
            {
                case "Outpost": MapArt.DisplayOutpost(); break;
                case "Mountain": MapArt.DisplayMountain(); break;
                case "Valley": MapArt.DisplayValley(); break;
                case "Crash Site": MapArt.DisplayCrashSite(); break;
                case "Crossroads / Helipad": MapArt.DisplayCrossroads(); break;
                case "Castle": MapArt.DisplayCastle(); break;
                case "Tower": MapArt.DisplayTower(); break;
            }
        }

        public static void devScavenge(Player player)
        {
            GameState.FieldSupplies += 5;
            Console.WriteLine("Developer test: five field-supply bundles added.");
        }
    }

    public static class MapArt
    {
        public static void DisplayBunker()
        {
            Console.WriteLine(@"
        .------------------------------------------.
        |              SAFE ZONE                  |
        |  [RADIO]             [NOTICE BOARD]     |
        |                                          |
        |  +------------+       +--------------+   |
        |  | SUPPLY RACK|       | REST AREA    |   |
        |  +------------+       +--------------+   |
        |                                          |
        |       GENERATOR  ~~~  HEAT              |
        |  ====================================    |
        |             BUNKER DOOR                  |
        '------------------------------------------'");
        }

        public static void DisplayWorldMap()
        {
            Console.WriteLine(@"
                 EDEN-227  |  FIELD MAP
                 (schematic - not to scale)

                       [TOWER]
                          |
             [MOUNTAIN]--[OUTPOST]----[CASTLE]
                  \          |           /
                   \     [SAFE ZONE]    /
                    \        |         /
                 [CRASH SITE]-[VALLEY]
                          |
                  [CROSSROADS / HELIPAD]");
        }

        public static void DisplayOutpost() => PrintScene("OUTPOST", @"
          ______________________
         |  __   __       ____  |
         | |  | |  |     |    | |
         | |__| |__|     |____| |
         |____     ____       __|
              |___|  |_______|");

        public static void DisplayMountain() => PrintScene("MOUNTAIN", @"
                    /\
                   /  \       /\
              ____/    \_____/  \
             /                  \
            /____________________\");

        public static void DisplayValley() => PrintScene("VALLEY", @"
             /\                 /\
            /  \_______________/  \
           /                       \
          /_________________________\");

        public static void DisplayCrashSite() => PrintScene("CRASH SITE", @"
              .----------------.
             /  __        __    \
            |  /  \______/  \    |
            |  \____________/    |
             \__________________/ ");

        public static void DisplayCrossroads() => PrintScene("CROSSROADS / HELIPAD", @"
                    |
               -----+-----
                    |
               _____+_____
              /     H     \
             /_____________\");

        public static void DisplayCastle() => PrintScene("CASTLE", @"
             |^^^^|       |^^^^|
          ___|    |_______|    |___
         |                         |
         |       __________        |
         |______|          |_______|");

        public static void DisplayTower() => PrintScene("TOWER", @"
                   /\
                  /  \
                 |----|
                 | [] |
                 |    |
                 |____|");

        private static void PrintScene(string title, string art)
        {
            Console.WriteLine();
            Console.WriteLine("--- " + title + " ---");
            Console.WriteLine(art);
            Console.WriteLine();
        }
    }
}
