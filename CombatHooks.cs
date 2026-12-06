#nullable disable
using System;

namespace gameManager
{
    // ------------------------------------------------------------------
    //  COMBAT HOOKS
    //  FightProgram.cs only needs a handful of one-line calls into this class. It connects combat to
    //  status effects, abilities, ammunition, enemy traits and GameState, so those systems stay in their
    //  own files and your original fight code stays readable.
    // ------------------------------------------------------------------
    public static class CombatHooks
    {
        private static bool adrenalineUsed = false;
        private static bool enemyActed = false;

        // Called when a fight starts.
        public static void BeginFight(Player player, Enemy enemy)
        {
            StatusEffectManager.ClearCombatEffects(player);
            AbilitySystem.BeginFight(player);
            adrenalineUsed = false;
            enemyActed = false;
            GameState.ActiveEncounter = enemy;
            Ranged gun = player.equippedWeapon as Ranged;
            if (gun != null)
            {
                AmmoSystem.ShowMagazine(gun);
            }
            Console.WriteLine("(Extra actions: reload / ability / status)");
        }

        // Start of attack(): lets enemies do things before they swing (e.g. a Skinner dropping its disguise).
        public static void BeforeAttack(Humanoid attacker, Humanoid defender)
        {
            Enemy enemy = attacker as Enemy;
            if (enemy != null)
            {
                enemyActed = true;
                enemy.OnBeforeAttack(defender);
            }
        }

        // Only the player spends ammo. Returns how many shots were actually fired (0 = nothing happens).
        public static int PrepareShots(Humanoid attacker, int bulletNo)
        {
            Player player = attacker as Player;
            if (player == null)
            {
                return bulletNo;
            }
            Ranged gun = player.equippedWeapon as Ranged;
            if (gun == null)
            {
                return bulletNo;
            }
            if (gun.BurstMax > 1 && bulletNo == 1)
            {
                bulletNo = Dice.Range(gun.BurstMin, gun.BurstMax + 1); // automatic weapons fire a burst
            }
            return AmmoSystem.Fire(gun, bulletNo);
        }

        public static bool AttackAvoided(Humanoid attacker, Humanoid defender)
        {
            if (StatusEffectManager.Has<Stun>(attacker))
            {
                Console.WriteLine($"{attacker.Name} is stunned and cannot attack!");
                return true;
            }
            Enemy enemy = defender as Enemy;
            return enemy != null && enemy.TryAvoidAttack(attacker);
        }

        // Applies ammo bonuses, status effects and enemy traits to a damage number.
        public static int AdjustDamage(Humanoid attacker, Humanoid defender, int damage)
        {
            Player player = attacker as Player;
            if (player != null)
            {
                Ranged gun = player.equippedWeapon as Ranged;
                if (gun != null && gun.LoadedAmmo != null)
                {
                    damage += gun.LoadedAmmo.DamageBonus;
                }
            }
            damage = StatusEffectManager.ModifyOutgoing(attacker, damage);
            Enemy attackingEnemy = attacker as Enemy;
            if (attackingEnemy != null)
            {
                damage = attackingEnemy.ModifyOutgoingDamage(damage);
            }
            damage = StatusEffectManager.ModifyIncoming(defender, damage);
            damage = PerkResistance(defender, damage);
            Enemy defendingEnemy = defender as Enemy;
            if (defendingEnemy != null)
            {
                damage = defendingEnemy.ModifyIncomingDamage(damage, attacker);
            }
            if (damage < 0)
            {
                damage = 0;
            }
            return damage;
        }

        public static int AdjustParryDamage(Humanoid defender, Humanoid attacker, int damage)
        {
            damage = StatusEffectManager.ModifyIncoming(defender, damage);
            damage = PerkResistance(defender, damage);
            if (damage < 0)
            {
                damage = 0;
            }
            return damage;
        }

        // Perks such as Zealot or Berserker resist damage (negative values, e.g. Vagabond, take extra).
        private static int PerkResistance(Humanoid defender, int damage)
        {
            Player player = defender as Player;
            if (player != null && player.perk != null && player.perk.DamageResistance != 0)
            {
                damage = (int)(damage * (1.0 - player.perk.DamageResistance));
            }
            return damage;
        }

        // End of attack(): bleeding from stabs, poison from cultists, etc.
        public static void AfterHit(Humanoid attacker, Humanoid defender)
        {
            StatusEffectManager.ApplyOnHit(attacker, defender);
        }

        // End of every full combat round (player acted, enemy acted).
        public static void EndRound(Player player, Enemy enemy)
        {
            if (!enemyActed)
            {
                return; // nothing happened this loop (invalid input, status check...), so no time passed
            }
            enemyActed = false;
            StatusEffectManager.Tick(player);
            StatusEffectManager.Tick(enemy);
            AbilitySystem.EndRound(player);
            if (!adrenalineUsed && player.Health > 0 && player.Health < player.maxHealth * 0.25)
            {
                adrenalineUsed = true;
                Console.WriteLine("Your heart pounds as death closes in...");
                StatusEffectManager.Apply(player, new Adrenaline(4));
            }
            if (player.Health <= 0)
            {
                Console.WriteLine("You succumb to your wounds.");
                fightEnemy.die(player);
            }
            else if (enemy.Health <= 0)
            {
                Console.WriteLine($"{enemy.Name} succumbs to their wounds. You win!");
            }
        }

        public static void AwardScrapForDefeat(Enemy enemy)
        {
            if (enemy.ScrapRewarded)
            {
                return;
            }

            enemy.ScrapRewarded = true;
            int reward = 1 + enemy.StartingHealth / 50 + enemy.Strength / 5 + enemy.equippedWeapon.Damage / 20;
            if (enemy is Boss)
            {
                reward *= 2;
            }

            GameState.Scrap += reward;
            Console.WriteLine($"You salvage {reward} scrap from {enemy.Name}. Scrap: {GameState.Scrap}.");
        }

        // Called when the player rests.
        public static void OnRest(Player player)
        {
            StatusEffectManager.TreatWounds(player);
            player.Stamina = AbilitySystem.MaxStamina(player);
            Console.WriteLine("Your stamina is fully restored.");
        }

        public static void ShowCharacterSheet(Player player)
        {
            GameState.DisplayStatus();
            player.DisplayPlayerStats();
            Console.WriteLine($"Perk: {(player.perk != null ? player.perk.Name : "none")}");
            AbilitySystem.DisplayAbility(player);
            int defence = 0;
            if (player.equippedHelmet != null) defence += player.equippedHelmet.Defence;
            if (player.equippedChestplate != null) defence += player.equippedChestplate.Defence;
            if (player.equippedLegs != null) defence += player.equippedLegs.Defence;
            Console.WriteLine($"Total armour defence: {defence}");
            Console.WriteLine($"Equipped weapon: {player.equippedWeapon.Name}");
            string ammo = AmmoSystem.Summary(player);
            if (ammo != "")
            {
                Console.WriteLine(ammo);
            }
            StatusEffectManager.DisplayEffects(player);
        }
    }
}
