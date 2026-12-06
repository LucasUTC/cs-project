#pragma warning disable CS8601
#pragma warning disable CS8604
#pragma warning disable CS8600
namespace gameManager
{

    public class Weapons
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public int Range { get; set; }
        public string Info { get; set; }
        public Boolean Unlocked { get; set; }
        public string Rarity { get; set; } = "";                                    // used by additional weapon entries
        public List<OnHitEffect> OnHitEffects { get; } = new List<OnHitEffect>();   // effects this weapon's hits can inflict
        public int HealOnKill { get; set; } = 0;                                    // health restored to the wielder on a kill
        public Weapons(string name, int damage, int range, string info, bool unlocked)
        {
            Name = name;
            Damage = damage;
            Range = range;
            this.Info = info;
            this.Unlocked = unlocked;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Weapon: {Name}, Damage: {Damage}, Range: {Range}, Info: {Info}");
        }
    }
    public class Melee : Weapons
    {
        public Boolean IsStab { get; set; }
        public Melee(string name, int damage, int range, string info, Boolean isStab, Boolean unlocked) : base(name, damage, range, info, unlocked)
        {
            this.Range = 0; // Melee weapons have a range of 0
            this.IsStab = isStab; // Indicates whether the melee weapon is a stabbing weapon or not, I will make stabbing have a chance to inflict bleeding and a smaller chance to hit an artery.
        }
    }
    public class Ranged : Weapons
    {
        public Ammo typeAmmo { get; set; }
        // --- magazine / ammo types (see Ammunition.cs) ---
        public int MagazineSize { get; set; } = 10;
        private int? _rounds;
        public int RoundsInMagazine { get { return _rounds ?? MagazineSize; } set { _rounds = value; } } // starts full
        public List<Ammo> CompatibleAmmo { get; } = new List<Ammo>();
        private Ammo _selectedAmmo;
        public Ammo SelectedAmmo { get { return _selectedAmmo ?? typeAmmo; } set { _selectedAmmo = value; } } // ammo used on next reload
        private Ammo _loadedAmmo;
        public Ammo LoadedAmmo { get { return _loadedAmmo ?? typeAmmo; } set { _loadedAmmo = value; } }       // ammo currently in the magazine
        public int BurstMin { get; set; } = 1; // bullets fired per turn (automatic weapons fire a random burst)
        public int BurstMax { get; set; } = 1;
        public Ranged(string name, int damage, int range, string info, Ammo ammoType ,Boolean unlocked) : base(name, damage, range, info, unlocked)
        {
            this.Range = 1; // Ranged weapons have a range of 1 or more
            typeAmmo = ammoType; // Indicates the type of ammo the ranged weapon uses
            CompatibleAmmo.Add(ammoType);
        }
    }
    public class Ammo
    {
        public string Name { get; set; }
        public string Range { get; set; }
        public string Info { get; set; }
        public int Amount { get; set; } = 0; // Default amount of ammo is 0, can be changed later
        public int DamageBonus { get; set; } = 0;     // extra damage per shot with this ammo
        public double BleedChance { get; set; } = 0;  // chance a hit with this ammo causes bleeding
        public Ammo(string name, string range, string info, int numBullets)
        {
            Name = name;
            Range = range;
            Info = info;
            Amount = numBullets;
        }
    }
    public class specialRanged : Ranged
    {
        public specialRanged(string name, int damage, int range, string info, Ammo ammoType, Boolean unlocked) : base(name, damage, range, info, ammoType, unlocked)
        {
        }
    }  
    public class specialMelee : Melee
    {
        public specialMelee(string name, int damage, int range, string info, Boolean isStab, Boolean unlocked) : base(name, damage, range, info, isStab, unlocked)
        {
        }
    }
    public static class WeaponDatabase
    {
        public static Melee sword = new Melee("Sword", 50, 0, "A worn, rusty blade.", true, true);
        public static Melee combatKnife = new Melee("Combat Knife", 30, 0, "A sharp knife for close combat.", true, true);
        public static Melee Crowbar = new Melee("Crowbar", 40, 0, "A sturdy crowbar for prying and bashing.", false, true);
        public static Ranged bow = new Ranged("Bow", 30, 10, "An old, well-worn bow.", AmmoDatabase.otherAmmo, false) { MagazineSize = 1 };
        public static specialMelee theDecimator = new specialMelee("The Decimator", 100, 0, "Shotgun + hammer equals...", false, false);
        public static Melee fists = new Melee("Fists", 10, 0, "Better than nothing.", false, true);
        public static Ranged glock = new Ranged("Glock", 80, 15, "A standard issue pistol.", AmmoDatabase.shortAmmo, false) { MagazineSize = 15, CompatibleAmmo = { AmmoDatabase.hollowPointAmmo } };
        public static specialRanged theRedeemer = new specialRanged("The Redeemer", 80, 20, "Six rounds, no compromise.", AmmoDatabase.shortAmmo, false) { MagazineSize = 6, CompatibleAmmo = { AmmoDatabase.hollowPointAmmo } };

        // Automatically contains every weapon declared in WeaponDatabase and bossWeaponDatabase.
        // The weapon's Name is the dictionary key; the complete Weapons object is the value.
        public static readonly Dictionary<string, Weapons> AllWeapons = BuildWeaponDictionary();

        public static Dictionary<string, Weapons> BuildWeaponDictionary()
        {
            var result = new Dictionary<string, Weapons>(StringComparer.OrdinalIgnoreCase);

            Type[] databases =
            {
                typeof(WeaponDatabase),
                typeof(bossWeaponDatabase),
                typeof(wikiWeaponDatabase)
            };

            foreach (Type database in databases)
            {
                var fields = database.GetFields(
                    BindingFlags.Public | BindingFlags.Static
                );

                foreach (var field in fields)
                {
                    if (field.GetValue(null) is Weapons weapon)
                    {
                        result[weapon.Name] = weapon;
                    }
                }
            }

            return result;
        }

        public static bool TryGetWeapon(string weaponName, out Weapons weapon)
        {
            return TryFindWeapon(AllWeapons.Values, weaponName, out weapon);
        }

        public static bool TryFindWeapon(IEnumerable<Weapons> availableWeapons, string weaponName, out Weapons weapon)
        {
            weapon = null;
            if (string.IsNullOrWhiteSpace(weaponName))
            {
                return false;
            }

            List<Weapons> weapons = availableWeapons.ToList();
            Weapons exactMatch = weapons.FirstOrDefault(candidate =>
                candidate.Name.Equals(weaponName.Trim(), StringComparison.OrdinalIgnoreCase));
            if (exactMatch != null)
            {
                weapon = exactMatch;
                return true;
            }

            string normalizedInput = NormalizeWeaponName(weaponName);
            string prefix = normalizedInput.Substring(0, Math.Min(5, normalizedInput.Length));
            List<Weapons> shortNameMatches = weapons
                .Where(candidate =>
                {
                    string[] nameParts = candidate.Name
                        .Split(new[] { ' ', '-', '.', '/' }, StringSplitOptions.RemoveEmptyEntries);
                    return NormalizeWeaponName(candidate.Name).StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                        (nameParts.Length > 0 && NormalizeWeaponName(nameParts[0]).StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
                })
                .Distinct()
                .ToList();

            if (shortNameMatches.Count == 0)
            {
                shortNameMatches = weapons
                    .Where(candidate =>
                    {
                        string[] nameParts = candidate.Name
                            .Split(new[] { ' ', '-', '.', '/' }, StringSplitOptions.RemoveEmptyEntries);
                        return nameParts.Length > 1 &&
                            NormalizeWeaponName(nameParts[1]).StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
                    })
                    .Distinct()
                    .ToList();
            }

            if (shortNameMatches.Count == 1)
            {
                weapon = shortNameMatches[0];
                return true;
            }

            return false;
        }

        private static string NormalizeWeaponName(string name)
        {
            return string.Concat(name.Where(char.IsLetterOrDigit));
        }

        public static List<Weapons> GetPirateTokenWeapons()
        {
            List<Weapons> weapons = AllWeapons.Values.ToList();
            HashSet<string> weaponNames = new HashSet<string>(weapons.Select(weapon => weapon.Name), StringComparer.OrdinalIgnoreCase);

            foreach (FieldInfo field in typeof(enemyWeaponDatabase).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (field.GetValue(null) is Weapons weapon &&
                    !ReferenceEquals(weapon, perkWeaponDatabase.theourgiaHand) &&
                    weaponNames.Add(weapon.Name))
                {
                    weapons.Add(weapon);
                }
            }

            return weapons
                .Where(weapon => !ReferenceEquals(weapon, perkWeaponDatabase.theourgiaHand))
                .OrderBy(weapon => weapon.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static void DisplayAllWeapons()
        {
            Console.WriteLine("Available Weapons:");

            foreach (Weapons weapon in GetPirateTokenWeapons())
            {
                Console.WriteLine(weapon.Name);
            }
        }
    }

    public static class bossWeaponDatabase
    {
        public static specialMelee sicklerMelee = new specialMelee("Sickler Melee", 50, 0, "How did you even get these..?", false, true);
        public static specialRanged machineGun = new specialRanged("M60-E6 LMG", 20, 50, "brr", AmmoDatabase.piercingAmmo, false) { MagazineSize = 100 };
    }
    public static class perkWeaponDatabase // mainly only apostle for Theourgia's Hand
    {
        public static specialMelee theourgiaHand = new specialMelee("Theourgia's Hand", 35, 0, "Bleed through the pain, once accursed.", false, false);
    }
    public static class AmmoDatabase
    {
        public static Ammo shortAmmo = new Ammo("Short Ammo", "Short Range", "Standard ammo for short range weapons.", 0);
        public static Ammo otherAmmo = new Ammo("Miscellaneous Ammo", "Varied Range", "Ammo for various weapons.", 0);
        public static Ammo piercingAmmo = new Ammo("Piercing rounds", "Long Range", "Bullets that pierce", 0) { DamageBonus = 5 };
        public static Ammo hollowPointAmmo = new Ammo("Hollow Point Rounds", "Short Range", "Expanding bullets that hit harder and tear flesh.", 0) { DamageBonus = 10, BleedChance = 0.2 };
        // ammo types from the wiki
        public static Ammo lightAmmo = new Ammo("Light Ammo", "Short Range", "Common ammo for pistols and SMGs.", 0);
        public static Ammo smallAmmo = new Ammo("Small Ammo", "Short Range", "Heavier pistol and SMG ammo with high limb damage.", 0);
        public static Ammo shellAmmo = new Ammo("Shell Ammo", "Close Range", "Shotgun shells.", 0);
        public static Ammo mediumAmmo = new Ammo("Medium Ammo", "Medium Range", "Rifle ammo.", 0);
        public static Ammo heavyAmmo = new Ammo("Heavy Ammo", "Long Range", "Battle rifle and DMR ammo.", 0);
        public static Ammo longAmmo = new Ammo("Long Ammo", "Very Long Range", "Sniper ammo.", 0);
        public static Ammo arrowAmmo = new Ammo("Arrows", "Medium Range", "Silent arrows for bows.", 0);
        public static void addAmmo(Ammo ammo, int amount)
        {
            ammo.Amount += amount;
            Console.WriteLine($"Added {amount} of {ammo.Name}. Total: {ammo.Amount}");
        }
    }
    public static class unlockedWeaponsDatabase
    {
        public static List<Weapons> unlockedWeaponslist  = new List<Weapons>(); // List to store unlocked weapons.
        public static void unlockWeapon(Weapons weapon)
        {
            if (!unlockedWeaponslist.Contains(weapon))
            {
                unlockedWeaponslist.Add(weapon);
                weapon.Unlocked = true;
                Console.WriteLine($"{weapon.Name} has been unlocked!");
            }
            else
            {
                Console.WriteLine($"Error: {weapon.Name} is already unlocked.");
            }
        }
        public static void lockWeapon(Weapons weapon)
        {
            if (unlockedWeaponslist.Contains(weapon))
            {
                unlockedWeaponslist.Remove(weapon);
                weapon.Unlocked = false;
                Console.WriteLine($"{weapon.Name} has been locked.");
            }
            else
            {
                Console.WriteLine($"Error: {weapon.Name} is not unlocked.");
            }
        }
        public static bool pirateTokenUnlock(Player player)
        {
            List<Weapons> availableWeapons = WeaponDatabase.GetPirateTokenWeapons()
                .Where(weapon => !weapon.Unlocked)
                .ToList();

            if (availableWeapons.Count == 0)
            {
                Console.WriteLine("There are no locked weapons available to unlock.");
                return false;
            }

            Console.WriteLine("Choose any locked weapon to unlock, or type 'back' to cancel:");
            foreach (Weapons weapon in availableWeapons)
            {
                string rarity = string.IsNullOrWhiteSpace(weapon.Rarity) ? "Unique" : weapon.Rarity;
                Console.WriteLine($"{weapon.Name} ({rarity})");
            }

            while (true)
            {
                string chosenWeaponName = Console.ReadLine()?.Trim()
                    ?? throw new InvalidOperationException("Input ended while choosing a pirate-token weapon.");
                if (chosenWeaponName.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (WeaponDatabase.TryFindWeapon(availableWeapons, chosenWeaponName, out Weapons chosenWeapon))
                {
                    unlockWeapon(chosenWeapon);
                    return true;
                }

                Console.WriteLine("That weapon is unavailable or its short name is ambiguous. Choose a listed locked weapon or type 'back'.");
            }
        }
    }

    // ------------------------------------------------------------------
    // Additional weapons and loot drawn from the Decaying Winter weapon list.
    // ------------------------------------------------------------------
    public static class wikiWeaponDatabase
    {
        private static int D(double pct) { return (int)Math.Round(pct * 0.8); }
        private static int Shell(double pct) { return (int)Math.Round(pct * 0.5); }

        private static Ranged Gun(string name, int damage, int range, string info, Ammo ammo, int magazine, string rarity, int burstMin, int burstMax)
        {
            Ranged gun = new Ranged(name, damage, range, info, ammo, false);
            gun.MagazineSize = magazine;
            gun.Rarity = rarity;
            gun.BurstMin = burstMin;
            gun.BurstMax = burstMax;
            if (ammo == AmmoDatabase.shortAmmo)
            {
                gun.CompatibleAmmo.Add(AmmoDatabase.hollowPointAmmo);
            }
            if (ammo == AmmoDatabase.mediumAmmo || ammo == AmmoDatabase.heavyAmmo || ammo == AmmoDatabase.longAmmo)
            {
                gun.CompatibleAmmo.Add(AmmoDatabase.piercingAmmo);
            }
            return gun;
        }

        private static Melee Blade(string name, int damage, string info, bool stab, string rarity)
        {
            Melee melee = new Melee(name, damage, 0, info, stab, false);
            melee.Rarity = rarity;
            return melee;
        }

        private static T Effect<T>(T weapon, Func<StatusEffect> effect, double chance) where T : Weapons
        {
            weapon.OnHitEffects.Add(new OnHitEffect(effect, chance));
            return weapon;
        }

        // ================= LIGHT AMMO (pistols and SMGs) =================
        public static Ranged stiDvcLimited = Gun("STI DVC Limited Custom", D(28.5), 15, "Cheap, craftable, and a good alternative to the AKM.", AmmoDatabase.lightAmmo, 20, "Uncommon", 1, 1);
        public static Ranged rugerLcp = Gun("Ruger LCP", D(28.5), 10, "A tiny pistol. Outclassed by almost everything.", AmmoDatabase.lightAmmo, 8, "Common", 1, 1);
        public static Ranged broomhandle22 = Gun(".22 Broomhandle", D(22.5), 10, "Widely considered the worst gun in the game.", AmmoDatabase.lightAmmo, 10, "Common", 1, 1);
        public static Ranged skorpion = Gun("Skorpion vz. 61", D(21), 15, "The weakest SMG, but has very low recoil.", AmmoDatabase.lightAmmo, 30, "Common", 1, 3);
        public static Ranged mac10 = Gun("Ingram MAC-10", D(27), 15, "High fire rate and recoil. Ammo hungry.", AmmoDatabase.lightAmmo, 32, "Uncommon", 2, 4);
        public static Ranged mp5a3 = Gun("H&K MP5A3", D(25), 15, "Decent, but outclassed by the SIG MPX.", AmmoDatabase.lightAmmo, 30, "Uncommon", 1, 3);
        public static Ranged sigMpx = Gun("SIG MPX", D(27.5), 20, "Silenced. One of the best light ammo guns.", AmmoDatabase.lightAmmo, 30, "Rare", 1, 3);
        public static Ranged ppsh41 = Gun("PPSh-41", D(23.5), 15, "An ammo dumpster with a 71-round drum.", AmmoDatabase.lightAmmo, 71, "Rare", 2, 4);

        // ================= SMALL AMMO =================
        public static Ranged moddedPistol = Gun("Modded Pistol", D(47), 15, "Silenced and craftable from a pistol blueprint.", AmmoDatabase.smallAmmo, 10, "Uncommon", 1, 1);
        public static Ranged m1911 = Gun("M1911", D(50.5), 15, "The only common small ammo gun. Solid damage.", AmmoDatabase.smallAmmo, 7, "Common", 1, 1);
        public static Ranged peacemakerChain = Gun("Peacemaker Chain", D(55), 15, "A belt-fed revolver that can be fan-fired.", AmmoDatabase.smallAmmo, 15, "Uncommon", 1, 2);
        public static Ranged glock17 = Gun("Glock 17", D(42.5), 15, "Mediocre but reliable.", AmmoDatabase.smallAmmo, 17, "Uncommon", 1, 1);
        public static Ranged cbjMs = Gun("CBJ-MS", D(45), 15, "A decent PDW, outclassed by the UMP-45.", AmmoDatabase.smallAmmo, 20, "Uncommon", 1, 3);
        public static Ranged krissVector = Gun("Kriss Vector", D(41.5), 15, "Incredibly low recoil and a very high fire rate.", AmmoDatabase.smallAmmo, 25, "Rare", 2, 4);
        public static Ranged ump45 = Gun("H&K UMP45", D(55), 20, "Arguably the best SMG in the game. A pocket rifle.", AmmoDatabase.smallAmmo, 25, "Limited", 1, 3);
        public static Ranged p90Tr = Gun("FN P90 TR", D(43), 20, "Great for using up small ammo.", AmmoDatabase.smallAmmo, 50, "Rare", 2, 4);

        // ================= SHORT AMMO =================
        public static Ranged peacemaker = Gun("Peacemaker", D(53.5), 15, "A classic revolver. Can one-shot knife scavengers.", AmmoDatabase.shortAmmo, 6, "Common", 1, 1);
        public static Ranged model6Unica = Gun("Model 6 Unica", D(64.5), 15, "High damage, slow fire rate, speedloader reload.", AmmoDatabase.shortAmmo, 6, "Uncommon", 1, 1);
        public static Ranged markVii = Gun("Mark VII", D(75), 15, "The Deagle. The most effective short ammo weapon.", AmmoDatabase.shortAmmo, 7, "Rare", 1, 1);
        public static Ranged ajm9 = Gun("A.J.M. 9", D(42.5), 15, "A 3-round burst pistol with the highest pistol DPS.", AmmoDatabase.shortAmmo, 21, "Limited", 3, 3);
        public static Ranged mp5Ten = Gun("H&K MP5/10", D(40.5), 20, "Higher DPS than the AKM, with less recoil.", AmmoDatabase.shortAmmo, 30, "Rare", 1, 3);
        public static Ranged asVal = Gun("AS VAL", D(37.5), 25, "Silenced. The 'fake Modded AKM'.", AmmoDatabase.shortAmmo, 30, "Rare", 1, 3);

        // ================= SHELL AMMO (shotguns) =================
        public static Ranged caldwell940 = Gun("Caldwell 940", Shell(234), 10, "The best shotgun in the game. One-shot potential, but only two shells.", AmmoDatabase.shellAmmo, 2, "Limited", 1, 1);
        public static Ranged model870 = Gun("Model 870", Shell(132), 12, "A decent early pump-action shotgun.", AmmoDatabase.shellAmmo, 7, "Common", 1, 1);
        public static Ranged winchester1901 = Gun("Winchester 1901", Shell(162), 12, "A lever-action shotgun with good damage.", AmmoDatabase.shellAmmo, 5, "Uncommon", 1, 1);
        public static Ranged kelTecKsg = Gun("Kel-Tec KSG", Shell(150), 12, "Silenced and craftable. High capacity and a tight spread.", AmmoDatabase.shellAmmo, 14, "Limited", 1, 1);
        public static Ranged spas12 = Gun("SPAS-12", Shell(168), 12, "A reliable semi-automatic shotgun.", AmmoDatabase.shellAmmo, 9, "Uncommon", 1, 2);
        public static Ranged benelliM4 = Gun("Benelli M4", Shell(150), 12, "A silenced, modded SPAS with a red-dot sight.", AmmoDatabase.shellAmmo, 7, "Rare", 1, 2);
        public static Ranged aa12 = Gun("Atchisson AA-12", Shell(126), 12, "Fully automatic. Amazing crowd control.", AmmoDatabase.shellAmmo, 20, "Limited", 1, 3);

        // ================= MEDIUM AMMO =================
        public static Ranged scarL = Gun("FN SCAR-L", D(37), 25, "Silenced. A competitor to the Modded AKM.", AmmoDatabase.mediumAmmo, 40, "Rare", 1, 3);
        public static Ranged moddedAkm = Gun("Modded AKM", D(40.5), 25, "THE meta weapon. Powerful and reliable.", AmmoDatabase.mediumAmmo, 30, "Limited", 1, 3);
        public static Ranged ak74 = Gun("AK-74", D(37), 25, "Solid, but why not use the AKM?", AmmoDatabase.mediumAmmo, 30, "Uncommon", 1, 3);
        public static Ranged mcxVirtus = Gun("MCX VIRTUS", D(34.5), 25, "Lower recoil than the AKM with a faster fire rate.", AmmoDatabase.mediumAmmo, 30, "Rare", 1, 3);
        public static Ranged famasF1 = Gun("FAMAS F1", D(34), 25, "A 3-round burst rifle. Great against tougher enemies.", AmmoDatabase.mediumAmmo, 25, "Rare", 3, 3);
        public static Ranged sks = Gun("Simonov SKS", D(42.5), 25, "Poor DPS and high recoil.", AmmoDatabase.mediumAmmo, 10, "Common", 1, 1);
        public static Ranged m249 = Gun("FN M249", D(41), 30, "A 200-round belt-fed machine gun.", AmmoDatabase.mediumAmmo, 200, "Limited", 2, 4);

        // ================= HEAVY AMMO =================
        public static Ranged commissionedMusket = Gun("Commissioned Musket", D(67.5), 30, "One shot, one kill on a headshot. Very long reload.", AmmoDatabase.heavyAmmo, 1, "Rare", 1, 1);
        public static Ranged peacemakerUppercut = Gun("Peacemaker Uppercut", D(62.5), 20, "A heavy-ammo revolver. Great for conserving ammo.", AmmoDatabase.heavyAmmo, 6, "Uncommon", 1, 1);
        public static Ranged m14Ebr = Gun("M14 EBR", D(56.5), 35, "A solid DMR.", AmmoDatabase.heavyAmmo, 10, "Uncommon", 1, 1);
        public static Ranged rsass = Gun("R11 RSASS", D(52.5), 40, "Craftable. Great for long-range raiding.", AmmoDatabase.heavyAmmo, 20, "Rare", 1, 2);
        public static Ranged scarH = Gun("FN SCAR-H", D(50), 30, "Decent, but outclassed by the ASh-12.", AmmoDatabase.heavyAmmo, 20, "Rare", 1, 3);
        public static Ranged ash12 = Gun("ASh-12", D(62.5), 30, "An automatic Peacemaker Uppercut. Insane DPS.", AmmoDatabase.heavyAmmo, 10, "Uncommon", 1, 3);

        // ================= LONG AMMO =================
        public static Ranged moddedRifle = Gun("Modded Rifle", D(95), 50, "Mediocre, but craftable from a rifle blueprint.", AmmoDatabase.longAmmo, 10, "Limited", 1, 1);
        public static Ranged remington700 = Gun("Remington 700", D(97.5), 50, "Gets the job done.", AmmoDatabase.longAmmo, 10, "Vintage", 1, 1);
        public static Ranged karabiner98k = Gun("Karabiner 98k", D(92.5), 40, "Great at close-mid range thanks to low recoil.", AmmoDatabase.longAmmo, 5, "Rare", 1, 1);
        public static Ranged sv98m = Gun("Ishmash SV-98M", D(92.5), 60, "Silenced. Good for picking off targets from afar.", AmmoDatabase.longAmmo, 10, "Rare", 1, 1);
        public static Ranged aiAwsm = Gun("AI-AWSM", D(122.5), 60, "Powerful but outclassed.", AmmoDatabase.longAmmo, 5, "Rare", 1, 1);
        public static Ranged cheytacM200 = Gun("CheyTac M200", D(122.5), 80, "Slow, powerful, and unforgiving.", AmmoDatabase.longAmmo, 7, "Rare", 1, 1);
        public static Ranged dragunov = Gun("DRAGUNOV SVD-63", D(92.5), 60, "High DPS for a sniper thanks to its fast fire rate.", AmmoDatabase.longAmmo, 10, "Rare", 1, 2);
        public static Ranged m1891Avtomat = Gun("M1891 Avtomat", D(115), 50, "An automatic sniper. Shreds anything.", AmmoDatabase.longAmmo, 15, "Limited", 1, 3);
        public static Ranged pgm = Gun("PGM FR-12.7", D(222.5), 80, "Massive damage. Best for high-priority targets.", AmmoDatabase.longAmmo, 5, "Limited", 1, 1);

        // ================= BOWS (arrows) =================
        public static Ranged craftedBow = Gun("Crafted Bow", 40, 20, "Silent. Great for the early game.", AmmoDatabase.arrowAmmo, 8, "Common", 1, 1);
        public static Ranged mediocreBow = Gun("Mediocre Bow", 50, 25, "Silent. A mid-tier upgrade.", AmmoDatabase.arrowAmmo, 10, "Uncommon", 1, 1);
        public static Ranged compoundBow = Gun("Military Compound Bow", 70, 30, "The Huntsman. Silent, with one-hit-kill potential.", AmmoDatabase.arrowAmmo, 16, "Rare", 1, 1);

        // ================= MELEE: scavenged =================
        public static Melee leadPipe = Blade("Lead Pipe", 36, "A heavy length of pipe.", false, "Common");
        public static Melee iceAxe = Blade("Ice Axe", 42, "Made for climbing, used for killing.", true, "Common");
        public static Melee boarSpear = Blade("Boar Spear", 50, "A long spear with excellent reach.", true, "Common");
        public static Melee tomahawk = Blade("Tomahawk", 54, "A throwing axe, swung by hand.", false, "Uncommon");
        public static Melee cleaver = Blade("Cleaver", 54, "A butcher's cleaver.", false, "Uncommon");
        public static Melee baseballBat = Blade("Baseball Bat", 54, "A dented aluminium bat.", false, "Common");
        public static Melee brassKnuckles = Blade("Brass Knuckles", 54, "Heavy brass on bare fists.", false, "Uncommon");
        public static Melee policeBaton = Blade("Police Baton", 60, "Standard riot control issue.", false, "Uncommon");
        public static Melee specialistKnife = Effect(Blade("Specialist Knife", 30, "Light, fast and nasty. May open an artery.", true, "Uncommon"), () => new ArterialBleeding(), 0.10);
        public static Melee scissors = Blade("Scissors", 28, "Surprisingly sharp.", true, "Common");
        public static Melee rake = Blade("Rake", 40, "A garden rake. Better than nothing.", false, "Common");
        public static Melee pitchfork = Blade("Pitchfork", 54, "A farmer's tool, repurposed.", true, "Uncommon");
        public static Melee shovel = Blade("Shovel", 45, "Digs holes. Fills them too.", false, "Common");
        public static Melee wakizashi = Blade("Wakizashi", 48, "A short sword with a keen edge.", true, "Rare");
        public static Melee craftedKnife = Blade("Crafted Knife", 25, "A knife made from scraps.", true, "Common");
        public static Melee fireAxe = Blade("Fire Axe", 48, "A fire axe.", false, "Uncommon");
        public static Melee militaryAxe = Blade("Military Axe", 72, "Built for war, not firefighting.", false, "Rare");
        public static Melee constructionHammer = Blade("Construction Hammer", 70, "Heavy and slow.", false, "Rare");
        public static Melee sledgehammer = Effect(Blade("Sledgehammer", 90, "Slow, brutal, and it breaks guards. May fracture a limb.", false, "Rare"), () => new Fracture(), 0.10);
        public static Melee estoc = Blade("Estoc", 50, "A thrusting sword with excellent reach.", true, "Rare");
        public static Melee greatSword = Blade("Great Sword", 60, "The Executioner Sword's smaller brother.", true, "Rare");
        public static Melee flagpole = Blade("Flagpole", 45, "The Company / Opposers flagpole.", false, "Limited");

        // ================= MELEE: crafted (blueprints) =================
        public static Melee firerierAxe = Blade("Firerier Axe", 45, "A fast axe with the quickest light attacks. 50 scrap.", false, "Crafted");
        public static Melee maria = Effect(Effect(Effect(Blade("Maria", 70, "Inflicts crippling, fracturing and bleeding wounds. 100 scrap.", false, "Crafted"),
            () => new Cripple(), 0.6), () => new Fracture(), 0.6), () => new Bleeding(), 0.6);
        public static Melee artisansHook = Effect(Blade("Artisan's Hook", 65, "A billhook with excellent reach. Every hit stuns. 100 scrap.", true, "Crafted"), () => new Stun(1), 1.0);
        public static Melee reapersScythe = Effect(Blade("Reaper's Scythe", 85, "Red as a rose, deadly as RSASS. Bleeds its victims.", true, "Crafted"), () => new Bleeding(), 0.5);
        public static Melee executionerSword = Blade("Executioner Sword", 100, "Slow but destructive. Kills restore 5 health. 100 scrap.", true, "Crafted");

        static wikiWeaponDatabase()
        {
            executionerSword.HealOnKill = 5;
        }
    }

    // Used while scavenging: a chance to find one of the additional weapons.
    public static class WeaponLoot
    {
        public static List<Weapons> Blueprints { get; } = new List<Weapons>();

        private static readonly (string Rarity, int Weight)[] rarityWeights =
        {
            ("Common", 55),
            ("Uncommon", 27),
            ("Rare", 14),
            ("Limited", 3),
            ("Vintage", 1)
        };

        public static string RollRarity(IEnumerable<string> availableRarities)
        {
            List<(string Rarity, int Weight)> rarityOptions = rarityWeights
                .Where(tier => availableRarities.Contains(tier.Rarity, StringComparer.OrdinalIgnoreCase))
                .ToList();
            int roll = Dice.Range(0, rarityOptions.Sum(tier => tier.Weight));
            foreach ((string rarity, int weight) in rarityOptions)
            {
                if (roll < weight)
                {
                    return rarity;
                }
                roll -= weight;
            }

            throw new InvalidOperationException("No rarity tier is available for scavenged weapons.");
        }

        public static bool RollPirateToken()
        {
            if (GameState.PirateTokens > 0 || !Dice.Chance(0.001))
            {
                return false;
            }

            GameState.PirateTokens++;
            Console.WriteLine("You uncover an extraordinarily rare pirate token!");
            return true;
        }

        public static bool RollScavengeWeapon()
        {
            if (!Dice.Chance(0.25))
            {
                return false;
            }
            List<Weapons> availableWeapons = WeaponDatabase.AllWeapons.Values
                .Where(weapon => !weapon.Unlocked && !Blueprints.Contains(weapon) && rarityWeights.Any(tier => tier.Rarity == weapon.Rarity))
                .ToList();
            if (availableWeapons.Count == 0)
            {
                return false;
            }

            string rarity = RollRarity(availableWeapons.Select(weapon => weapon.Rarity));
            List<Weapons> pool = availableWeapons
                .Where(weapon => weapon.Rarity == rarity)
                .ToList();
            Weapons found = pool[Dice.Range(0, pool.Count)];
            if ((rarity == "Limited" || rarity == "Vintage") && Dice.Chance(0.9))
            {
                if (!Blueprints.Contains(found))
                {
                    Blueprints.Add(found);
                }
                Console.WriteLine($"You find a {rarity} blueprint for {found.Name}. Take it to a crafting bench to build it.");
                return true;
            }

            Console.WriteLine($"You found a {found.Name}! ({rarity})");
            unlockedWeaponsDatabase.unlockWeapon(found);
            AddWeaponAmmo(found);
            return true;
        }

        public static int ScrapValue(Weapons weapon)
        {
            int rarityBonus = weapon.Rarity == "Vintage" ? 50
                : weapon.Rarity == "Limited" ? 35
                : weapon.Rarity == "Rare" ? 20
                : weapon.Rarity == "Uncommon" ? 10
                : 0;
            return Math.Max(5, 5 + weapon.Damage / 5 + rarityBonus);
        }

        public static int BlueprintCost(Weapons weapon)
        {
            if (weapon.Rarity == "Vintage") return 150;
            if (weapon.Rarity == "Limited") return 100;
            return weapon.Name == "Firerier Axe" ? 50 : 100;
        }

        public static bool CraftBlueprint(Weapons weapon)
        {
            if (!Blueprints.Contains(weapon) || weapon.Unlocked)
            {
                Console.WriteLine("That blueprint is no longer available.");
                return false;
            }

            int cost = BlueprintCost(weapon);
            if (GameState.Scrap < cost)
            {
                Console.WriteLine($"You need {cost} scrap to craft {weapon.Name}, but only have {GameState.Scrap}.");
                return false;
            }

            GameState.Scrap -= cost;
            Blueprints.Remove(weapon);
            unlockedWeaponsDatabase.unlockWeapon(weapon);
            AddWeaponAmmo(weapon);
            Console.WriteLine($"You craft {weapon.Name} for {cost} scrap. Scrap remaining: {GameState.Scrap}.");
            return true;
        }

        private static void AddWeaponAmmo(Weapons weapon)
        {
            if (weapon is Ranged gun)
            {
                AmmoDatabase.addAmmo(gun.typeAmmo, Dice.Range(6, 13));
            }
        }

        public static bool RollBlueprint()
        {
            if (!Dice.Chance(0.25))
            {
                return false;
            }
            List<Weapons> pool = new List<Weapons>();
            foreach (Weapons weapon in WeaponDatabase.AllWeapons.Values)
            {
                if (weapon.Rarity == "Crafted" && !weapon.Unlocked)
                {
                    pool.Add(weapon);
                }
            }
            if (pool.Count == 0)
            {
                return false;
            }
            Weapons crafted = pool[Dice.Range(0, pool.Count)];
            if (!Blueprints.Contains(crafted))
            {
                Blueprints.Add(crafted);
            }
            Console.WriteLine($"You find a blueprint for {crafted.Name}! It will be waiting at a crafting bench.");
            return true;
        }
    }
}

