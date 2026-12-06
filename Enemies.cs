#nullable disable
using System;
using System.Collections.Generic;

namespace gameManager
{
    

    // Wiki health values are tuned for a 4-player squad. These scales shrink them for a solo player.
    // Change them here to make every new enemy easier or harder.
    public static class EnemyBalance
    {
        public const double HealthScale = 0.4;
        public const double BossHealthScale = 0.3;
        public static int Hp(int wikiHealth)
        {
            return Math.Max(1, (int)Math.Round(wikiHealth * HealthScale));
        }
        public static int BossHp(int wikiHealth)
        {
            return Math.Max(1, (int)Math.Round(wikiHealth * BossHealthScale));
        }
    }

    // Weapons used by the new enemies. Damage is the wiki's per-hit value scaled for one attack per turn.
    // Enemy-only weapons are excluded from normal weapon loot but included in pirate-token choices.
    public static class enemyWeaponDatabase
    {
        // --- Melee scavengers (stab flag = can cause bleeding) ---
        public static Melee leadPipe = new Melee("Lead Pipe", 36, 0, "A heavy length of pipe.", false, false);
        public static Melee iceAxe = new Melee("Ice Axe", 42, 0, "Made for climbing, used for killing.", true, false);
        public static Melee tomahawk = new Melee("Tomahawk", 54, 0, "A throwing axe, swung by hand.", false, false);
        public static Melee cleaver = new Melee("Cleaver", 54, 0, "A butcher's cleaver.", false, false);
        public static Melee baseballBat = new Melee("Baseball Bat", 54, 0, "A dented aluminium bat.", false, false);
        public static Melee policeBaton = new Melee("Police Baton", 66, 0, "Standard riot control issue.", false, false);
        public static Melee specialistKnife = new Melee("Specialist Knife", 18, 0, "Light, fast and nasty.", true, false);
        public static Melee brassKnuckles = new Melee("Brass Knuckles", 54, 0, "Heavy brass on bare fists.", false, false);
        public static Melee wakizashi = new Melee("Wakizashi", 48, 0, "A short sword with a keen edge.", true, false);
        public static Melee sledgehammer = new Melee("Sledgehammer", 90, 0, "Slow, brutal, and it breaks guards.", false, false);
        public static Melee pitchfork = new Melee("Pitchfork", 54, 0, "A farmer's tool, repurposed.", true, false);

        // --- Gun scavengers ---
        public static Ranged broomhandle = new Ranged("Broomhandle (.22 LR)", 20, 10, "A small-calibre pistol.", AmmoDatabase.shortAmmo, false);
        public static Ranged m1911 = new Ranged("M1911A1", 30, 10, "A slow but hard-hitting pistol.", AmmoDatabase.shortAmmo, false);
        public static Ranged rugerLcp = new Ranged("Ruger LCP", 12, 10, "Fast, but very weak.", AmmoDatabase.shortAmmo, false);
        public static Ranged peacemaker = new Ranged("Peacemaker", 45, 10, "Six shots, fired quickly at close range.", AmmoDatabase.shortAmmo, false);
        public static Ranged glock17 = new Ranged("Glock 17", 30, 15, "Accurate and reliable.", AmmoDatabase.shortAmmo, false);
        public static Ranged dualRugerLcp = new Ranged("Dual Ruger LCP", 22, 10, "Two tiny pistols, fired while sprinting.", AmmoDatabase.shortAmmo, false);
        public static Ranged caldwell940 = new Ranged("Caldwell 940", 50, 8, "An aggressive close-range shotgun.", AmmoDatabase.otherAmmo, false);
        public static Ranged model870 = new Ranged("Model 870", 80, 12, "Slow, but long range and brutal.", AmmoDatabase.otherAmmo, false);
        public static Ranged spas12 = new Ranged("SPAS-12", 60, 10, "The middle ground between shotguns.", AmmoDatabase.otherAmmo, false);
        public static Ranged cbjMs = new Ranged("CBJ-MS", 18, 15, "A fast-firing PDW.", AmmoDatabase.shortAmmo, false);
        public static Ranged ak74 = new Ranged("AK-74", 28, 25, "Fast-firing and reliable.", AmmoDatabase.piercingAmmo, false);

        // --- Raiders ---
        public static Ranged hiCapa = new Ranged("Hi-Capa", 25, 10, "A pistol paired with a car door for cover.", AmmoDatabase.shortAmmo, false);
        public static Melee fireAxe = new Melee("Fire Axe", 48, 0, "A fire axe, with a riot shield for cover.", false, false);
        public static Melee militaryAxe = new Melee("Military Axe", 72, 0, "Built for war, not firefighting.", false, false);
        public static Ranged mcxVirtus = new Ranged("MCX Virtus", 30, 30, "A rifle with an attached grenade pouch.", AmmoDatabase.piercingAmmo, false);
        public static Ranged cheytacM200 = new Ranged("CheyTac M200", 90, 80, "A sniper rifle that rarely misses.", AmmoDatabase.piercingAmmo, false);
        public static Ranged fnM249 = new Ranged("FN M249", 30, 40, "A belt-fed light machine gun.", AmmoDatabase.piercingAmmo, false);

        // --- Reikgon ---
        public static Melee hiddenTalons = new Melee("Hidden's Talons", 60, 0, "Unseen until it is too late.", false, false);
        public static Melee skinnerBlade = new Melee("Skinner's Blade", 50, 0, "Strips more than skin.", true, false);
        public static Melee hangerGrasp = new Melee("Hanger's Grasp", 30, 0, "Cold fingers and a whisper.", false, false);
        public static Melee ritualKnife = new Melee("Ritual Knife", 32, 0, "A poisoned blade used in cult rites.", true, false);
        public static Ranged cultSpas = new Ranged("Cult SPAS-12", 70, 6, "Slow, but devastating at point-blank range.", AmmoDatabase.otherAmmo, false);
        public static Ranged tec9 = new Ranged("Tec-9", 12, 15, "Sprays wildly.", AmmoDatabase.shortAmmo, false);

        // --- Bosses ---
        public static specialMelee knuckleboom = new specialMelee("Knuckleboom", 135, 0, "Explosive knuckles. The Raider leader's weapon.", false, false);
        public static specialRanged moddedAkm = new specialRanged("Modded AKM", 28, 30, "A heavily modified AKM.", AmmoDatabase.piercingAmmo, false);
        public static specialMelee bucketMansHammer = new specialMelee("Bucket Man's Hammer", 90, 0, "Who is under the bucket?", false, false);
    }

    // ---------------- Scavengers ----------------

    public class Scavenger : Enemy
    {
        public int FirstWave { get; private set; } // the night this scavenger starts appearing
        public string Notes { get; private set; }
        public Scavenger(string name, int health, int strength, int agility, Weapons weapon, int firstWave, string notes)
            : base(name, health, 50, strength, agility, 5, true, weapon, "Scavs")
        {
            FirstWave = firstWave;
            Notes = notes;
        }
    }

    public class MeleeScavenger : Scavenger
    {
        public MeleeScavenger(string name, int health, int strength, int agility, Weapons weapon, int firstWave, string notes)
            : base(name, health, strength, agility, weapon, firstWave, notes) { }
    }

    public class GunScavenger : Scavenger
    {
        public GunScavenger(string name, int health, int strength, int agility, Weapons weapon, int firstWave, string notes)
            : base(name, health, strength, agility, weapon, firstWave, notes) { }
    }

    // ---------------- Raiders ----------------

    public class Raider : Enemy
    {
        public string Notes { get; private set; }
        public Raider(string name, int health, int strength, int agility, Weapons weapon, string notes)
            : base(name, health, 80, strength, agility, 10, true, weapon, "Raiders")
        {
            Notes = notes;
        }
    }

    // ---------------- Reikgon ----------------

    public class ReikgonShadow : Enemy
    {
        public ReikgonShadow(string name, int health, int strength, int agility, Weapons weapon)
            : base(name, health, 100, strength, agility, 5, true, weapon, "Reikgon") { }
    }

    public class Hidden : ReikgonShadow // invisible assassin
    {
        private bool revealed = false;
        public Hidden() : base("Hidden", EnemyBalance.Hp(120), 8, 12, enemyWeaponDatabase.hiddenTalons) { }
        public override bool TryAvoidAttack(Humanoid attacker)
        {
            if (!revealed && Dice.Chance(0.4))
            {
                Console.WriteLine($"{attacker.Name} lashes out at thin air - the Hidden isn't where you thought!");
                return true;
            }
            return false;
        }
        public override int ModifyOutgoingDamage(int damage)
        {
            if (!revealed)
            {
                revealed = true;
                Console.WriteLine("The Hidden strikes from behind, then shimmers into view!");
                return damage * 2;
            }
            return damage;
        }
    }

    public class Skinner : ReikgonShadow // disguised as a scavenger until it attacks
    {
        private bool disguised = true;
        private bool ambushDone = false;
        public Skinner() : base("Scavenger", EnemyBalance.Hp(250), 12, 10, enemyWeaponDatabase.skinnerBlade) { }
        public override void OnBeforeAttack(Humanoid target)
        {
            if (disguised)
            {
                disguised = false;
                Console.WriteLine($"The {Name}'s skin slips away - it was a Skinner!");
                Name = "Skinner";
            }
        }
        public override int ModifyOutgoingDamage(int damage)
        {
            if (!ambushDone)
            {
                ambushDone = true;
                return (int)(damage * 1.5);
            }
            return damage;
        }
    }

    public class Hanger : ReikgonShadow // spreads despair
    {
        public Hanger() : base("Hanger", EnemyBalance.Hp(150), 6, 8, enemyWeaponDatabase.hangerGrasp)
        {
            OnHitEffects.Add(new OnHitEffect(() => new Despair(), 0.5));
        }
    }

    public class ReikgonCultist : Enemy
    {
        public ReikgonCultist(string name, int health, int strength, int agility, Weapons weapon)
            : base(name, health, 60, strength, agility, 8, true, weapon, "Reikgon") { }
    }


    public class SledgeQueen : Boss
    {
        public SledgeQueen() : base("Sledge Queen", EnemyBalance.BossHp(1200), 100, 20, 15, 10, true, enemyWeaponDatabase.knuckleboom, "Raiders") { }
    }

    public class Guard : Boss // mini-boss with a modded AKM
    {
        public Guard() : base("Guard", EnemyBalance.Hp(250), 80, 15, 10, 8, true, enemyWeaponDatabase.moddedAkm, "Raiders")
        {
            FirearmResistance = 0.25;
        }
    }

    public class TheBusinessman : Boss // the "Bad Business" boss
    {
        public TheBusinessman() : base("THE Businessman", EnemyBalance.Hp(750), 100, 18, 12, 20, true, bossWeaponDatabase.machineGun, "UMG") { }
    }

    public class BucketMan : Boss // rare mini-boss in a bulletproof bucket
    {
        public BucketMan() : base("Bucket Man", EnemyBalance.BossHp(1500), 100, 20, 8, 3, true, enemyWeaponDatabase.bucketMansHammer, "Scavs")
        {
            FirearmResistance = 0.5;
            DodgeChance = 0.15;
            ParryChance = 0.15;
            GrappleChance = 0.15;
        }
    }

    // ---------------- Factory ----------------

    public static class EnemyFactory
    {
        private static readonly List<Func<Enemy>> builders = BuildAll();

        private static MeleeScavenger BuildMelee(string name, int wikiHp, Weapons weapon, int wave, string notes, double dodge, double parry, double grapple, double fireResist)
        {
            MeleeScavenger scav = new MeleeScavenger(name, EnemyBalance.Hp(wikiHp), 5, 5, weapon, wave, notes);
            scav.DodgeChance = dodge;
            scav.ParryChance = parry;
            scav.GrappleChance = grapple;
            scav.FirearmResistance = fireResist;
            return scav;
        }

        private static GunScavenger BuildGun(string name, int wikiHp, Weapons weapon, int wave, string notes)
        {
            return new GunScavenger(name, EnemyBalance.Hp(wikiHp), 5, 5, weapon, wave, notes);
        }

        private static Raider BuildRaider(string name, int wikiHp, int strength, Weapons weapon, string notes)
        {
            return new Raider(name, EnemyBalance.Hp(wikiHp), strength, 10, weapon, notes);
        }

        private static T WithHit<T>(T enemy, Func<StatusEffect> create, double chance) where T : Enemy
        {
            enemy.OnHitEffects.Add(new OnHitEffect(create, chance));
            return enemy;
        }

        private static List<Func<Enemy>> BuildAll()
        {
            List<Func<Enemy>> list = new List<Func<Enemy>>();

            // ---- Melee scavengers ----
            list.Add(() => BuildMelee("Combat Knife Scavenger", 80, WeaponDatabase.combatKnife, 1, "Stabs can cause bleeding.", 0, 0, 0, 0));
            list.Add(() => WithHit(BuildMelee("Lead Pipe Scavenger", 80, enemyWeaponDatabase.leadPipe, 1, "May fracture a limb.", 0, 0, 0, 0), () => new Fracture(), 0.10));
            list.Add(() => BuildMelee("Ice Axe Scavenger", 80, enemyWeaponDatabase.iceAxe, 1, "Stabs can cause bleeding.", 0, 0, 0, 0));
            list.Add(() => BuildMelee("Tomahawk Scavenger", 85, enemyWeaponDatabase.tomahawk, 2, "Grapples more often.", 0, 0, 0.25, 0));
            list.Add(() => BuildMelee("Cleaver Scavenger", 85, enemyWeaponDatabase.cleaver, 2, "Can parry attacks.", 0, 0.25, 0, 0));
            list.Add(() => BuildMelee("Crowbar Scavenger", 100, WeaponDatabase.Crowbar, 3, "Tougher than the basic scavengers.", 0, 0, 0, 0));
            list.Add(() => BuildMelee("Baseball Bat Scavenger", 85, enemyWeaponDatabase.baseballBat, 3, "Can parry, even deflecting bullets.", 0, 0.25, 0, 0.15));
            list.Add(() => BuildMelee("Police Baton Scavenger", 90, enemyWeaponDatabase.policeBaton, 3, "Can dodge.", 0.2, 0, 0, 0));
            list.Add(() => WithHit(BuildMelee("Specialist Knife Scavenger", 75, enemyWeaponDatabase.specialistKnife, 4, "Fast, and may open an artery.", 0, 0, 0, 0), () => new ArterialBleeding(), 0.10));
            list.Add(() => BuildMelee("Brass Knuckles Scavenger", 100, enemyWeaponDatabase.brassKnuckles, 4, "Dodges often.", 0.25, 0, 0, 0));
            list.Add(() => BuildMelee("Wakizashi Scavenger", 85, enemyWeaponDatabase.wakizashi, 4, "A trained swordsman.", 0, 0, 0, 0));
            list.Add(() => WithHit(BuildMelee("Sledgehammer Scavenger", 150, enemyWeaponDatabase.sledgehammer, 6, "The most dangerous melee scavenger. Grapples, resists bullets and may fracture a limb.", 0, 0, 0.2, 0.25), () => new Fracture(), 0.10));
            list.Add(() => BuildMelee("Pitchfork Scavenger", 140, enemyWeaponDatabase.pitchfork, 6, "Fast attacks, and stabs can cause bleeding.", 0, 0, 0, 0));

            // ---- Gun scavengers ----
            list.Add(() => WithHit(BuildGun(".22 LR Broomhandle Scavenger", 80, enemyWeaponDatabase.broomhandle, 3, "May inflict bleeding."), () => new Bleeding(), 0.10));
            list.Add(() => BuildGun("M1911A1 Scavenger", 80, enemyWeaponDatabase.m1911, 4, "Slower fire, higher damage."));
            list.Add(() => BuildGun("Ruger LCP Scavenger", 75, enemyWeaponDatabase.rugerLcp, 5, "Fast but very weak."));
            list.Add(() => BuildGun("Peacemaker Scavenger", 75, enemyWeaponDatabase.peacemaker, 5, "High burst damage up close."));
            list.Add(() => BuildGun("Glock 17 Scavenger", 85, enemyWeaponDatabase.glock17, 6, "The most accurate pistol scavenger."));
            list.Add(() => BuildGun("Caldwell 940 Scavenger", 85, enemyWeaponDatabase.caldwell940, 6, "Aggressive shotgun scavenger."));
            list.Add(() => BuildGun("CBJ-MS Scavenger", 75, enemyWeaponDatabase.cbjMs, 6, "Fast-firing PDW."));
            list.Add(() => BuildGun("Dual Ruger LCP Scavenger", 85, enemyWeaponDatabase.dualRugerLcp, 7, "Sprints and shoots."));
            list.Add(() => WithHit(BuildGun("Model 870 Scavenger", 90, enemyWeaponDatabase.model870, 7, "Slow, high damage, and each pellet can wound."), () => new Bleeding(), 0.20));
            list.Add(() => BuildGun("SPAS-12 Scavenger", 85, enemyWeaponDatabase.spas12, 7, "Middle ground between the shotgun scavengers."));
            list.Add(() => WithHit(BuildGun("AK-74 Scavenger", 90, enemyWeaponDatabase.ak74, 8, "High-priority target with a chance to wound."), () => new Bleeding(), 0.10));

            // ---- Raiders ----
            list.Add(() => { Raider r = BuildRaider("Hi-Capa Raider", 140, 10, enemyWeaponDatabase.hiCapa, "Hides behind a car door that blocks bullets."); r.BulletBlockChance = 0.35; return r; });
            list.Add(() => { Raider r = BuildRaider("Fire Axe Raider", 150, 12, enemyWeaponDatabase.fireAxe, "Carries a riot shield that blocks bullets."); r.BulletBlockChance = 0.35; return r; });
            list.Add(() => { Raider r = BuildRaider("Military Axe Raider", 175, 14, enemyWeaponDatabase.militaryAxe, "Can grapple and parry."); r.GrappleChance = 0.2; r.ParryChance = 0.2; return r; });
            list.Add(() => BuildRaider("MCX Virtus Raider", 150, 12, enemyWeaponDatabase.mcxVirtus, "High detection range and throws grenades."));
            list.Add(() => BuildRaider("CheyTac M200 Raider", 120, 10, enemyWeaponDatabase.cheytacM200, "A sniper who hits very hard."));
            list.Add(() => { Raider r = BuildRaider("FN M249 Raider", 300, 14, enemyWeaponDatabase.fnM249, "Sledge Queen's bodyguard. Bulletproof helmet and upper torso."); r.FirearmResistance = 0.35; return r; });

            // ---- Reikgon ----
            list.Add(() => new Hidden());
            list.Add(() => new Skinner());
            list.Add(() => new Hanger());
            list.Add(() => WithHit(new ReikgonCultist("Knife Cultist", EnemyBalance.Hp(200), 8, 8, enemyWeaponDatabase.ritualKnife), () => new Poison(), 0.30));
            list.Add(() => new ReikgonCultist("SPAS Cultist", EnemyBalance.Hp(150), 8, 4, enemyWeaponDatabase.cultSpas));
            list.Add(() => new ReikgonCultist("Ranged Cultist", EnemyBalance.Hp(150), 6, 8, enemyWeaponDatabase.tec9));

            // ---- Bosses ----
            list.Add(() => new Guard());
            list.Add(() => new TheBusinessman());
            list.Add(() => new SledgeQueen());
            list.Add(() => new BucketMan());

            return list;
        }

        // Look an enemy up by name (case-insensitive). Returns a brand new, full-health instance.
        public static Enemy Create(string name)
        {
            foreach (Func<Enemy> build in builders)
            {
                Enemy enemy = build();
                if (enemy.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return enemy;
                }
            }
            return null;
        }

        public static List<string> AllEnemyNames()
        {
            List<string> names = new List<string>();
            foreach (Func<Enemy> build in builders)
            {
                names.Add(build().Name);
            }
            return names;
        }

        // A random scavenger that is allowed to appear by this day (each scavenger has a FirstWave).
        public static Enemy RandomScavenger(int day)
        {
            List<Enemy> eligible = new List<Enemy>();
            foreach (Func<Enemy> build in builders)
            {
                Scavenger scav = build() as Scavenger;
                if (scav != null && scav.FirstWave <= day)
                {
                    eligible.Add(scav);
                }
            }
            return eligible[Dice.Range(0, eligible.Count)];
        }

        public static Enemy RandomReikgon(int day)
        {
            List<Enemy> options = new List<Enemy>();
            options.Add(new Hanger());
            options.Add(new Skinner());
            if (day >= 4)
            {
                options.Add(new Hidden());
            }
            if (day >= 6)
            {
                options.Add(Create("Knife Cultist"));
                options.Add(Create("SPAS Cultist"));
                options.Add(Create("Ranged Cultist"));
            }
            return options[Dice.Range(0, options.Count)];
        }

        // Used when scavenging: mostly scavengers, with a chance of something supernatural later on.
        public static Enemy RandomScavengeEncounter(int day)
        {
            if (day >= 3 && Dice.Chance(0.12))
            {
                return RandomReikgon(day);
            }
            if (day >= 6 && Dice.Chance(0.03))
            {
                return new BucketMan();
            }
            return RandomScavenger(day);
        }
    }
}
