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
    public class dayManager
    {
        public int DayNumber { get; set; } = 1;
        public int actionNumComplete = 3; // Number of actions the player can take in a day
        public static void StartDay(Player player, int dayNumber, int actionNum) // REVAMP, NEED TO MAKE IT SO EACH DAY ADDS A PIECE OF LORE.
        {
            bool isNewDay = dayNumber != GameState.CurrentDay;
            GameState.CurrentDay = dayNumber;
            if (isNewDay)
            {
                GameState.ClearConsole();
            }
            GameState.Location = "Safe Zone";
            GameState.ActiveEncounter = null;
            StatusEffectManager.ClearCombatEffects(player); // wounds from the last fight are patched up (Infection stays)
            if (dayNumber == 10)
            {
                day10(player, dayNumber, actionNum);
            }
            else
            {
                Console.WriteLine($"Day {dayNumber}.");
                MapArt.DisplayBunker();
                Console.WriteLine("You are back in the Safe Zone bunker. Choose what to do next.");
                Console.WriteLine("Type 'explore' to scavenge, 'inventory' to look at inventory, 'stats' for stats, 'journal' for your journal, 'map' for the field map or 'rest' to rest.");
                string input = Console.ReadLine() ?? string.Empty;
                GameState.ClearConsole();
                if (input.Equals("explore", StringComparison.OrdinalIgnoreCase) || input.Equals("e", StringComparison.OrdinalIgnoreCase) || input.Equals("scavenge", StringComparison.OrdinalIgnoreCase))
                {
                    scavengeMode.StartScavenge(player);
                    actionNum -= 1;
                }
                else if (input.ToLower() == "inventory" || input.ToLower() == "inv")
                {
                    inventorySystem.DisplayInventory(player);
                }
                else if (input.ToLower() == "rest")
                {
                    if (actionNum < 2)
                    {
                        Console.WriteLine("You're too awake!");
                    }
                    else
                    {
                        Console.WriteLine("You chose to rest. Your health has been restored by 20 points.");
                        player.Health += 20;
                        if (player.Health > player.maxHealth)
                        {
                            player.Health = player.maxHealth;
                        }
                        actionNum -= 2;
                        CombatHooks.OnRest(player);
                    }
                }
                else if (input.ToLower() == "dev dev scavenge")
                {
                    scavengeMode.devScavenge(player);
                }
                else if (input.ToLower() == "stats")
                {
                    CombatHooks.ShowCharacterSheet(player);
                }
                else if (input.ToLower() == "journal")
                {
                    GameState.DisplayJournal();
                }
                else if (input.ToLower() == "map")
                {
                    MapArt.DisplayWorldMap();
                }
                else
                {
                    Console.WriteLine("Invalid input. Choose explore, inventory, stats, journal, map or rest.");
                    StartDay(player, dayNumber, actionNum); // Restart the day if invalid input
                }
                if (actionNum > 0)
                {
                    Console.WriteLine($"You have {actionNum} actions left for the day.");
                    StartDay(player, dayNumber, actionNum); // Allow the player to take another action
                }
                else
                {
                    Console.WriteLine("You have completed all your actions for the day.");
                    Console.WriteLine("Press any key to end the day and proceed to the next day.");
                    Console.ReadKey();
                    if (dayNumber == 1)
                    {
                        day1End(player);
                    } // do something for each day, using same method.
                    else if (dayNumber == 2)
                    {
                        DayEvents.Day2End(player);
                    }
                    else if (dayNumber == 3)
                    {
                        DayEvents.Day3End(player);
                    }
                    else if (dayNumber == 4)
                    {
                        DayEvents.Day4End(player);
                    }
                    else if (dayNumber == 5)
                    {
                        DayEvents.Day5End(player);
                    }
                    else if (dayNumber == 6)
                    {
                        DayEvents.Day6End(player);
                    }
                    else if (dayNumber == 7)
                    {
                        DayEvents.Day7End(player);
                    }
                    else if (dayNumber == 8)
                    {
                        DayEvents.Day8End(player);
                    }
                    else if (dayNumber == 9)
                    {
                        DayEvents.Day9End(player);
                    }
                    DayEvents.EndOfDayCommon(player, dayNumber); // overnight infection, stamina recovery
                    dayNumber += 1; // Increment the day number
                    StartDay(player, dayNumber, 3);
                    // Proceed to the next day or end the game.
                }
            }
        }
        public static void StartGame() // start game, simple. used after the revamp.
        {

        }
        public static void allRest(Player player)
        {
            player.Health = player.maxHealth;
        }
        public static void day10(Player player, int dayNumber, int actionNum)
        {
            Console.WriteLine("Day 10... something will happen tonight. You decide not to risk going outside -- they are getting too well equipped and it'd be too dangerous to scavenge.");
            Console.WriteLine("You decide to rest instead.");
            allRest(player);
            // NOTE: Yosef's subclass constructor ignores its own assignments, so the real stats must be passed in here.
            Yosef day10Boss = new Yosef("Yosef", 500, 100, 25, 999, 15, true, bossWeaponDatabase.machineGun, "Raiders");
            day10Boss.DamageResistance = 0.25; // wiki: 25% damage resistance from all sources
            fightEnemy.Fight(player, day10Boss);
            DayEvents.Epilogue(player, day10Boss);

        }
        public static void day1End(Player player)
        {
            Console.WriteLine("Warning: incoming hostiles!");
            KnifeScav enemy = new KnifeScav("Knife Scavenger", 50, 10, 5, 5, 5, true, WeaponDatabase.combatKnife, "Scavs");
            fightEnemy.Fight(player, enemy);
            player.Health += Convert.ToInt32(player.maxHealth * 0.2);
            if (player.Health > player.maxHealth)
            {
                player.Health = player.maxHealth;
            }
            KnifeScav enemy2 = new KnifeScav("Knife Scavenger", 50, 10, 5, 5, 5, true, WeaponDatabase.combatKnife, "Scavs");
            fightEnemy.Fight(player, enemy2);
            Console.WriteLine("Area successfuly defended.");

        }
    }
}