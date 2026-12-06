using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
#pragma warning disable CS8600
#pragma warning disable CS8602
#pragma warning disable CS8604

namespace gameManager
{
    public abstract class Perk
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int strengthBonus { get; set; }
        public int agilityBonus { get; set; }
        public int healthBonus { get; set; }
        public Ability SpecialAbility { get; set; } // see Abilities.cs
        // passive traits taken from the wiki
        public int StaminaBonus { get; set; } = 0;
        public double DamageResistance { get; set; } = 0;      // fraction of damage ignored (negative = takes extra)
        public double AmmoFindMultiplier { get; set; } = 1.0;  // scales ammo found while scavenging
        public List<Type> Immunities { get; } = new List<Type>(); // status effects this perk can never suffer
        public bool IsImmuneTo(StatusEffect effect)
        {
            foreach (Type immune in Immunities)
            {
                if (immune.IsAssignableFrom(effect.GetType()))
                {
                    return true;
                }
            }
            return false;
        }
        public Perk(string name, string description, int strengthBonus, int agilityBonus, int healthBonus)
        {
            Name = name;
            Description = description;
            this.strengthBonus = strengthBonus;
            this.agilityBonus = agilityBonus;
            this.healthBonus = healthBonus;
        }
    }
    public class Berserker : Perk
    {
        public Berserker()
            : base("", "", 0, 0, 0)
        {
            Name = "Berserker";
            SpecialAbility = new Bloodrage();
            DamageResistance = 0.10;     // wiki: increased resistances to damage
            AmmoFindMultiplier = 0.7;    // wiki: scavenges less ammo
            Description = "A powerful melee fighter.";

            strengthBonus = 20;
            agilityBonus = -5;
            healthBonus = 10;
        }
    }
    public class Juggernaut : Perk
    {
        public Juggernaut()
            : base("", "", 0, 0, 0)
        {
            Name = "Juggernaut";
            SpecialAbility = new Immovable();
            Description = "You are the weapon.";
            strengthBonus = 10;
            agilityBonus = -10;
            healthBonus = 20;
        }
    }
    public class Apostle : Perk
    {
        public Weapons Weapon = perkWeaponDatabase.theourgiaHand;
        public Apostle()
            : base("", "", 0, 0, 0)
        {
            Name = "Apostle";
            SpecialAbility = new BloodRite();
            StaminaBonus = 50;                       // wiki: +50 max stamina
            Immunities.Add(typeof(Fracture));        // wiki: immune to fracture
            Immunities.Add(typeof(Despair));         // wiki: immune to the Hanger's influence
            Description = "Drawn to the occult, absorbed by the shadow and chose rejection, yet still alive to tell the tale.";
            strengthBonus = 15;
            agilityBonus = 5;
            healthBonus = 10;
            Weapon = perkWeaponDatabase.theourgiaHand;
        }
    }
    public class perkDictionary
    {
        public static Dictionary<string, Perk> perks = new Dictionary<string, Perk>(StringComparer.OrdinalIgnoreCase)
        {
            { "Berserker", new Berserker() },
            { "Juggernaut", new Juggernaut() },
            { "Apostle", new Apostle() },
            // ---- additional perks ----
            { "Hivemind", new Hivemind() },
            { "Riskrunner", new Riskrunner() },
            { "Tickspider", new Tickspider() },
            { "Blitzer", new Blitzer() },
            { "Artillerist", new Artillerist() },
            { "Crosslink", new Crosslink() },
            { "Arbiter", new Arbiter() },
            { "Executioner", new Executioner() },
            { "Vagabond", new Vagabond() },
            { "Immolator", new Immolator() },
            { "Drifter", new Drifter() },
            { "Zealot", new Zealot() },
            { "Prophet", new Prophet() },
            { "Lazarus", new Lazarus() },
            { "Sovereign", new Sovereign() },
            { "Mindflayer", new Mindflayer() },
            { "Survivalist", new Survivalist() },
            { "Damned", new Damned() }
        };
        public static string getPerkStats(Perk perk)
        {
            return $"Description: {perk.Description} Strength Bonus: {perk.strengthBonus} Agility Bonus: {perk.agilityBonus} Health Bonus: {perk.healthBonus}" + (perk.SpecialAbility != null ? " Ability: " + perk.SpecialAbility.Name : "");
        }
        public Perk getPlayerPerk()
        {
            const int perksPerPage = 5;
            List<KeyValuePair<string, Perk>> perkEntries = perks.ToList();
            int pageIndex = 0;
            int pageCount = (perkEntries.Count + perksPerPage - 1) / perksPerPage;

            while (true)
            {
                int pageStart = pageIndex * perksPerPage;
                int pageEnd = Math.Min(pageStart + perksPerPage, perkEntries.Count);
                Console.WriteLine($"Choose a perk - page ({pageIndex + 1}/{pageCount}):");
                for (int i = pageStart; i < pageEnd; i++)
                {
                    KeyValuePair<string, Perk> perk = perkEntries[i];
                    Console.WriteLine($"{perk.Key}: {getPerkStats(perk.Value)}");
                }

                Console.WriteLine("Type a perk name to select it, a page number to jump there, or 'next'/'previous' to change page.");
                string input = Console.ReadLine()?.Trim()
                    ?? throw new InvalidOperationException("Input ended while selecting a perk.");
                string pageInput = input;
                if (input.StartsWith("page ", StringComparison.OrdinalIgnoreCase))
                {
                    pageInput = input.Substring(5).Trim();
                }
                else if (input.StartsWith("pg ", StringComparison.OrdinalIgnoreCase))
                {
                    pageInput = input.Substring(3).Trim();
                }

                if (int.TryParse(pageInput, out int requestedPage))
                {
                    if (requestedPage >= 1 && requestedPage <= pageCount)
                    {
                        pageIndex = requestedPage - 1;
                        GameState.ClearConsole();
                    }
                    else
                    {
                        GameState.ClearConsole();
                        Console.WriteLine($"Invalid page number. Please enter a page from 1 to {pageCount}.");
                    }
                    continue;
                }

                if (string.Equals(input, "next", StringComparison.OrdinalIgnoreCase))
                {
                    GameState.ClearConsole();
                    if (pageIndex < pageCount - 1)
                    {
                        pageIndex++;
                    }
                    else
                    {
                        Console.WriteLine("You are already on the last page.");
                    }
                    continue;
                }

                if (string.Equals(input, "previous", StringComparison.OrdinalIgnoreCase))
                {
                    GameState.ClearConsole();
                    if (pageIndex > 0)
                    {
                        pageIndex--;
                    }
                    else
                    {
                        Console.WriteLine("You are already on the first page.");
                    }
                    continue;
                }

                for (int i = pageStart; i < pageEnd; i++)
                {
                    KeyValuePair<string, Perk> perk = perkEntries[i];
                    if (string.Equals(perk.Key, input, StringComparison.OrdinalIgnoreCase))
                    {
                        return perk.Value;
                    }
                }

                GameState.ClearConsole();
                Console.WriteLine("Invalid input. Please choose a perk shown on this page or change pages.");
            }
        }
    }

    public class Hivemind : Perk
    {
        public Hivemind() : base("Hivemind", "Releases a swarm of robotic bugs. Immune to bleeding, but fragile.", -2, 2, -15)
        {
            StaminaBonus = -20;
            Immunities.Add(typeof(Bleeding));
            SpecialAbility = new DamageAbility("HIVE Swarm", "Unleash nanites: 20 damage and a damaging swarm for 4 rounds.", 30, 4, 20, () => new NaniteSwarm());
        }
    }

    public class Riskrunner : Perk
    {
        public Riskrunner() : base("Riskrunner", "A hip-fire specialist. Finds much less ammo.", 0, 4, 0)
        {
            AmmoFindMultiplier = 0.5;
            SpecialAbility = new BuffAbility("Quickdraw", "Deal 40% more damage for 3 rounds.", 20, 3, () => new DamageModEffect("Quickdraw", "Deal 40% more damage.", 3, 1.4, 1.0));
        }
    }

    public class Tickspider : Perk
    {
        public Tickspider() : base("Tickspider", "Master of explosives and traps. Slow, and weak in melee.", -3, -2, 0)
        {
            SpecialAbility = new DamageAbility("Tick Bomb", "A mechanical tick leaps at the enemy and explodes for heavy damage.", 30, 4, 80, null);
        }
    }

    public class Blitzer : Perk
    {
        public Blitzer() : base("Blitzer", "Throws sticky bombs. Resists damage, and is immune to fractures.", -3, 2, 5)
        {
            DamageResistance = 0.10;
            Immunities.Add(typeof(Fracture));
            SpecialAbility = new DamageAbility("Sticky Bombs", "Stick a bomb to the enemy and detonate it for heavy damage.", 25, 4, 65, null);
        }
    }

    public class Artillerist : Perk
    {
        public Artillerist() : base("Artillerist", "More bullets, faster reloads, thinner armour.", 0, 2, -5)
        {
            AmmoFindMultiplier = 1.33;
            DamageResistance = -0.10;
            SpecialAbility = new AmmoAbility("Ammo Cache", "Dig up 10 rounds for your equipped ranged weapon.", 20, 4, 10);
        }
    }

    public class Crosslink : Perk
    {
        public Crosslink() : base("Crosslink", "Fast and trap-focused, but fragile with low stamina.", 0, 4, -5)
        {
            StaminaBonus = -40;
            DamageResistance = -0.10;
            SpecialAbility = new DamageAbility("Wire Trap", "Spring a wire trap: 25 damage, and the target is crippled.", 20, 3, 25, () => new Cripple());
        }
    }

    // ---------------- Pushers ----------------

    public class Arbiter : Perk
    {
        public Arbiter() : base("Arbiter", "Fires the Knuckleboom, an arm-mounted cannon. Tough and hits hard. Immune to cripple.", 15, -3, 20)
        {
            Immunities.Add(typeof(Cripple));
            SpecialAbility = new DamageAbility("Knuckle Boom", "A close-range explosive blast: heavy damage that stuns the target.", 25, 3, 60, () => new Stun(1));
        }
    }

    public class Executioner : Perk
    {
        public Executioner() : base("Executioner", "Earns a bounty for every execution, building up melee power. Resists damage.", 10, 0, 10)
        {
            StaminaBonus = 20;
            DamageResistance = 0.10;
            SpecialAbility = new BuffAbility("Bounty", "Put a bounty on the enemy: deal 60% more damage for 3 rounds.", 20, 4, () => new DamageModEffect("Bounty", "Deal 60% more damage.", 3, 1.6, 1.0));
        }
    }

    public class Vagabond : Perk
    {
        public Vagabond() : base("Vagabond", "A fast melee fighter with the Kira blade. Low health and defence.", 8, 6, -10)
        {
            DamageResistance = -0.10;
            SpecialAbility = new ExecuteAbility("Kira Blade", "Executes enemies below 70 health and recovers 10 health. Otherwise deals 40 damage.", 25, 3, 70, 40, 10, false);
        }
    }

    public class Immolator : Perk
    {
        public Immolator() : base("Immolator", "Burns enemies with fire. Immune to burning.", 10, 0, 5)
        {
            Immunities.Add(typeof(Burning));
            SpecialAbility = new DamageAbility("Ignite", "Set the enemy ablaze: 30 damage and burning for 3 rounds.", 25, 3, 30, () => new Burning());
        }
    }

    public class Drifter : Perk
    {
        public Drifter() : base("Drifter", "Strikes from the shadows. Immune to exhaustion and cripple, but frail.", 8, 4, -10)
        {
            Immunities.Add(typeof(Exhaustion));
            Immunities.Add(typeof(Cripple));
            SpecialAbility = new BuffAbility("Cloak", "Vanish in smoke for 3 rounds: take 50% less damage and deal 50% more.", 25, 4, () => new DamageModEffect("Cloaked", "Take 50% less damage, deal 50% more.", 3, 1.5, 0.5));
        }
    }

    // ---------------- Support ----------------

    public class Zealot : Perk
    {
        public Zealot() : base("Zealot", "The premier tank. Resists damage and deploys a turret, but moves slowly.", 0, -3, 20)
        {
            DamageResistance = 0.20;
            SpecialAbility = new SummonAbility("Deploy Turret", "Deploy a turret for 4 rounds: it shoots the enemy for 15 damage each round.", 30, 5, "Turret", 4, 15, 1.0);
        }
    }

    public class Prophet : Perk
    {
        public Prophet() : base("Prophet", "Sees what is coming. Quick and perceptive, but weak in melee.", -2, 3, 10)
        {
            SpecialAbility = new BuffAbility("Foresight", "Predict the enemy's moves: take 40% less damage for 3 rounds.", 20, 4, () => new DamageModEffect("Foresight", "Take 40% less damage.", 3, 1.0, 0.6));
        }
    }

    public class Lazarus : Perk
    {
        public Lazarus() : base("Lazarus", "The team reviver. Extra health and immune to bleeding.", -3, 0, 20)
        {
            Immunities.Add(typeof(Bleeding));
            SpecialAbility = new HealAbility("Second Wind", "Recover 30% of your max health and clear your wounds.", 30, 4, 0.30, 0, true);
        }
    }

    public class Sovereign : Perk
    {
        public Sovereign() : base("Sovereign", "Commands an army of thralls. Slow, and weak in melee.", -3, -2, 0)
        {
            StaminaBonus = 50;
            SpecialAbility = new SummonAbility("Raise Thralls", "Raise thralls for 4 rounds: they deal 12 damage a round and draw 40% of the attacks.", 30, 5, "Thralls", 4, 12, 0.6);
        }
    }

    public class Mindflayer : Perk
    {
        public Mindflayer() : base("Mindflayer", "Bends minds. Fast and cheap to equip, but fragile.", -2, 4, -15)
        {
            SpecialAbility = new ExecuteAbility("Mindkill", "Instantly kills non-boss enemies below 80 health. Otherwise 25 damage and a 2-round stun.", 30, 4, 80, 25, 0, true);
        }
    }

    // ---------------- Extra ----------------

    public class Survivalist : Perk
    {
        public Survivalist() : base("Survivalist", "Starts well supplied. A forgiving starter perk.", 0, 0, 10)
        {
            StaminaBonus = 10;
            SpecialAbility = new HealAbility("Foraged Rations", "Recover 25% health and 30 stamina.", 15, 4, 0.25, 30, false);
        }
    }

    public class Damned : Perk
    {
        public Damned() : base("Damned", "Hard mode. Reduced combat and movement capabilities.", -5, -3, -20)
        {
            SpecialAbility = new HealAbility("Unholy Resolve", "Recover 15% of your max health.", 15, 4, 0.15, 0, false);
        }
    }
}

