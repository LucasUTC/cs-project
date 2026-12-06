#nullable disable
using System;
using System.Collections.Generic;

namespace gameManager
{
    // ------------------------------------------------------------------
    //  AMMUNITION AND RELOADING (todo #3)
    //  - Ranged weapons now have a magazine (MagazineSize / RoundsInMagazine, see Weapons.cs)
    //  - Ammo.Amount is the player's RESERVE of that ammo type
    //  - Different ammo types: Ranged.CompatibleAmmo / SelectedAmmo / LoadedAmmo
    //  - Only the player uses ammo; enemies shoot freely.
    // ------------------------------------------------------------------
    public static class AmmoSystem
    {
        public static List<Ammo> AllAmmoTypes()
        {
            List<Ammo> list = new List<Ammo>();
            list.Add(AmmoDatabase.lightAmmo);
            list.Add(AmmoDatabase.smallAmmo);
            list.Add(AmmoDatabase.shortAmmo);
            list.Add(AmmoDatabase.hollowPointAmmo);
            list.Add(AmmoDatabase.shellAmmo);
            list.Add(AmmoDatabase.mediumAmmo);
            list.Add(AmmoDatabase.heavyAmmo);
            list.Add(AmmoDatabase.longAmmo);
            list.Add(AmmoDatabase.arrowAmmo);
            list.Add(AmmoDatabase.otherAmmo);
            list.Add(AmmoDatabase.piercingAmmo);
            return list;
        }

        // Spends up to 'shots' rounds from the magazine. Returns how many were actually fired (0 = empty).
        public static int Fire(Ranged gun, int shots)
        {
            if (gun.RoundsInMagazine <= 0)
            {
                Console.WriteLine($"*click* Your {gun.Name} is empty! Type 'reload' to load more rounds.");
                return 0;
            }
            int fired = Math.Min(shots, gun.RoundsInMagazine);
            gun.RoundsInMagazine -= fired;
            if (gun.RoundsInMagazine == 0)
            {
                Console.WriteLine($"Your {gun.Name}'s magazine is now empty.");
            }
            return fired;
        }

        // Moves rounds from the reserve into the magazine. Returns true if the player spent their turn reloading.
        public static bool Reload(Player player)
        {
            Ranged gun = player.equippedWeapon as Ranged;
            if (gun == null)
            {
                Console.WriteLine("You are not holding a ranged weapon.");
                return false;
            }
            bool switching = gun.LoadedAmmo != gun.SelectedAmmo;
            if (!switching && gun.RoundsInMagazine >= gun.MagazineSize)
            {
                Console.WriteLine($"Your {gun.Name} is already fully loaded.");
                return false;
            }
            if (switching && gun.SelectedAmmo.Amount <= 0)
            {
                Console.WriteLine($"You have no {gun.SelectedAmmo.Name} to load.");
                return false;
            }
            if (switching)
            {
                // unload whatever is in the magazine back into the reserve
                gun.LoadedAmmo.Amount += gun.RoundsInMagazine;
                gun.RoundsInMagazine = 0;
                gun.LoadedAmmo = gun.SelectedAmmo;
            }
            int needed = gun.MagazineSize - gun.RoundsInMagazine;
            int taken = Math.Min(needed, gun.LoadedAmmo.Amount);
            if (taken <= 0)
            {
                Console.WriteLine($"You have no {gun.LoadedAmmo.Name} left to reload with!");
                return false;
            }
            gun.LoadedAmmo.Amount -= taken;
            gun.RoundsInMagazine += taken;
            Console.WriteLine($"You reload your {gun.Name} with {taken} round(s) of {gun.LoadedAmmo.Name}. Magazine: {gun.RoundsInMagazine}/{gun.MagazineSize}, reserve: {gun.LoadedAmmo.Amount}.");
            return true;
        }

        public static void ShowMagazine(Ranged gun)
        {
            Console.WriteLine($"{gun.Name}: {gun.RoundsInMagazine}/{gun.MagazineSize} loaded ({gun.LoadedAmmo.Name}). Next reload uses: {gun.SelectedAmmo.Name}.");
        }

        public static bool SwitchAmmo(Ranged gun, string ammoName)
        {
            foreach (Ammo ammo in gun.CompatibleAmmo)
            {
                if (ammo.Name.Equals(ammoName, StringComparison.OrdinalIgnoreCase))
                {
                    gun.SelectedAmmo = ammo;
                    Console.WriteLine($"{gun.Name} will use {ammo.Name} on the next reload.");
                    return true;
                }
            }
            Console.WriteLine($"{gun.Name} cannot use that ammo.");
            return false;
        }

        // Shown from the inventory screen.
        public static void AmmoMenu(Player player)
        {
            Console.WriteLine("Ammunition reserves:");
            foreach (Ammo ammo in AllAmmoTypes())
            {
                Console.WriteLine($"  {ammo.Name}: {ammo.Amount}");
            }
            Ranged gun = player.equippedWeapon as Ranged;
            if (gun == null)
            {
                Console.WriteLine("You are not holding a ranged weapon.");
                return;
            }
            ShowMagazine(gun);
            Console.WriteLine("What would you like to do? (reload / switch / back): ");
            string input = (Console.ReadLine() ?? "").Trim().ToLower();
            if (input == "reload")
            {
                Reload(player);
            }
            else if (input == "switch")
            {
                Console.WriteLine("Compatible ammo: " + string.Join(", ", gun.CompatibleAmmo.ConvertAll(a => a.Name)));
                Console.WriteLine("Enter the name of the ammo to use: ");
                SwitchAmmo(gun, (Console.ReadLine() ?? "").Trim());
            }
        }

        public static string Summary(Player player)
        {
            Ranged gun = player.equippedWeapon as Ranged;
            if (gun == null)
            {
                return "";
            }
            return $"Ammo: {gun.RoundsInMagazine}/{gun.MagazineSize} ({gun.LoadedAmmo.Name}), reserve {gun.LoadedAmmo.Amount}";
        }

        // Called after every scavenge search: a small chance to find a few rounds.
        public static void RollScavengeAmmo()
        {
            if (!Dice.Chance(0.25))
            {
                return;
            }
            Ammo[] pool = {
                AmmoDatabase.lightAmmo, AmmoDatabase.lightAmmo, AmmoDatabase.smallAmmo, AmmoDatabase.shortAmmo,
                AmmoDatabase.shellAmmo, AmmoDatabase.mediumAmmo, AmmoDatabase.heavyAmmo, AmmoDatabase.longAmmo,
                AmmoDatabase.arrowAmmo, AmmoDatabase.otherAmmo, AmmoDatabase.hollowPointAmmo, AmmoDatabase.piercingAmmo
            };
            Ammo found = pool[Dice.Range(0, pool.Length)];
            int amount = Dice.Range(5, 16);
            Player scavenger = GameState.CurrentPlayer;
            if (scavenger != null && scavenger.perk != null)
            {
                amount = Math.Max(1, (int)Math.Round(amount * scavenger.perk.AmmoFindMultiplier)); // Artillerist finds more, Riskrunner less
            }
            Console.WriteLine("You find a scattering of ammunition.");
            AmmoDatabase.addAmmo(found, amount);
        }
    }
}
