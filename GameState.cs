#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;

namespace gameManager
{
    // ------------------------------------------------------------------
    //  GAMESTATE (bonus idea in todo)
    //  One central place for "what is going on right now". Existing systems keep working as they
    //  are; they just report into / read from here (see the small hooks in dayManager, FightProgram,
    //  scavengeMechanic and mainSpace).
    // ------------------------------------------------------------------
    public static class GameState
    {
        public const int FinalDay = 10;

        public static Player CurrentPlayer { get; private set; }
        public static string Location { get; set; } = "Safe Zone";
        public static int FieldSupplies { get; set; } = 0;
        public static int Medkits { get; set; } = 0;
        public static int Rations { get; set; } = 0;
        public static int Scrap { get; set; } = 0;
        public static int PirateTokens { get; set; } = 0;
        public static bool IsRunning { get; set; } = false;
        public static int HighestDayReached { get; private set; } = 1;

        private static int currentDay = 1;
        public static int CurrentDay
        {
            get { return currentDay; }
            set
            {
                currentDay = value;
                if (value > HighestDayReached)
                {
                    HighestDayReached = value;
                }
            }
        }

        // Only reports an encounter while the enemy is still alive.
        private static Enemy activeEncounter = null;
        public static Enemy ActiveEncounter
        {
            get { return (activeEncounter != null && activeEncounter.Health > 0) ? activeEncounter : null; }
            set { activeEncounter = value; }
        }

        // Game progression: permanent decisions and how factions feel about the player.
        public static Dictionary<string, bool> Flags = new Dictionary<string, bool>();
        public static Dictionary<string, int> FactionStanding = new Dictionary<string, int>
        {
            { "Scavs", 0 },
            { "Raiders", 0 },
            { "Reikgon Cult", 0 },
            { "ISD", 0 }
        };
        public static List<string> StoryLog = new List<string>();

        private static bool perkBonusesApplied = false;

        public static int ProgressPercent
        {
            get { return Math.Min(100, ((HighestDayReached - 1) * 100) / FinalDay); }
        }

        public static void Start(Player player)
        {
            CurrentPlayer = player;
            IsRunning = true;
            CurrentDay = 1;
            Location = "Safe Zone";
            FieldSupplies = 0;
            Medkits = 0;
            Rations = 0;
            Scrap = 0;
            PirateTokens = 0;
            WeaponLoot.Blueprints.Clear();
            ApplyPerkBonuses(player);

            // a little starting ammunition so the first pistol you find is useful
            AmmoDatabase.shortAmmo.Amount += 12;
            AmmoDatabase.otherAmmo.Amount += 6;
        }

        public static void ClearConsole()
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
        }

        // The perk screen advertises strength / agility / health bonuses, so apply them once at the start.
        private static void ApplyPerkBonuses(Player player)
        {
            if (perkBonusesApplied || player.perk == null)
            {
                return;
            }
            perkBonusesApplied = true;
            player.Strength += player.perk.strengthBonus;
            player.Agility = Math.Max(0, player.Agility + player.perk.agilityBonus);
            player.Stamina = Math.Max(10, player.Stamina + player.perk.StaminaBonus);
            player.maxHealth += player.perk.healthBonus;
            player.Health += player.perk.healthBonus;
        }

        // ---------- flags ----------
        public static void SetFlag(string flag, bool value)
        {
            Flags[flag] = value;
        }

        public static bool HasFlag(string flag)
        {
            bool value;
            return Flags.TryGetValue(flag, out value) && value;
        }

        // ---------- factions ----------
        public static void ChangeStanding(string faction, int amount)
        {
            int current;
            if (!FactionStanding.TryGetValue(faction, out current))
            {
                current = 0;
            }
            current = Math.Max(-5, Math.Min(5, current + amount));
            FactionStanding[faction] = current;
            string direction = amount >= 0 ? "improves" : "worsens";
            Console.WriteLine($"[{faction} opinion of you {direction}.]");
        }

        public static int GetStanding(string faction)
        {
            int value;
            return FactionStanding.TryGetValue(faction, out value) ? value : 0;
        }

        // ---------- story ----------
        public static void AddStory(string title, string text)
        {
            StoryLog.Add(title + ": " + text);
            Console.WriteLine();
            Console.WriteLine($"--- {title} ---");
            Console.WriteLine(text);
            Console.WriteLine();
        }

        public static void DisplayJournal()
        {
            if (StoryLog.Count == 0)
            {
                Console.WriteLine("Your journal is empty.");
                return;
            }
            Console.WriteLine("Journal:");
            foreach (string entry in StoryLog)
            {
                Console.WriteLine("  * " + entry);
            }
        }

        public static void DisplayStatus()
        {
            Console.WriteLine($"Day {CurrentDay}/{FinalDay} | Location: {Location} | Progress: {ProgressPercent}% | Field supplies: {FieldSupplies}");
            Console.WriteLine("Faction standing: " + string.Join(", ", FactionStanding.Select(f => f.Key + " " + f.Value)));
        }
    }
}
