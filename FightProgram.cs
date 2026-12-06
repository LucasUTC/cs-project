using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
#pragma warning disable CS8600
#pragma warning disable CS8602
#pragma warning disable CS8601
namespace gameManager
{
    public class fightEnemy
    {
        public static void Fight(Player player, Enemy enemy)
        {
            try
            {
                FightEncounter(player, enemy);
            }
            finally
            {
                GameState.ClearConsole();
                if (enemy.Health <= 0)
                {
                    CombatHooks.AwardScrapForDefeat(enemy);
                }
            }
        }

        private static void FightEncounter(Player player, Enemy enemy)
        {
            CombatHooks.BeginFight(player, enemy);
            int defaultStrength = player.Strength; // saves players original strength so we can revert temporary stat changes
            int escapeAttempts = 0;
            Console.WriteLine($"You are fighting {enemy.Name}!");
            enemy.DisplayEnemyInfo();
            while (player.Health > 0 && enemy.Health > 0)
            {
                Console.WriteLine("What do you want to do? (Attack / Run / Parry / Reload / Ability / Status / Inventory)");
                string input = Console.ReadLine().ToLower();
                if (input == "inventory" || input == "inv")
                {
                    if (inventorySystem.DisplayCombatInventory(player) && enemy.Health > 0)
                    {
                        attack(enemy, player);
                        if (player.Health == 0)
                        {
                            die(player);
                        }
                    }
                }
                else if (input == "attack")
                {
                    attack(player, enemy);
                    if (enemy.Health > 0)
                    {
                        attack(enemy, player);
                        if (player.Health == 0)
                        {
                            die(player);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"You defeated {enemy.Name}!");
                        return;
                    }
                }
                else if (input == "run") // Attempt to run away
                {
                    escapeAttempts++;
                    if (player.Agility > enemy.Agility) // If the player's agility is greater than the enemy's, they successfully run away.
                    {
                        Console.WriteLine("You successfully ran away!");
                        break;
                    }
                    else // If the player's agility is not greater than the enemy's, they fail to run away.
                    {
                        Random randomEscape = new Random();
                        int escapeChance = randomEscape.Next(1, 11);
                        if (escapeChance > 7 && escapeAttempts < 3)
                        {
                            Console.WriteLine("You succesfully ran away!");
                            break;
                        }
                        else
                        {
                            Console.WriteLine($"You failed to run away! ({escapeAttempts}/3 attempts.)");
                            attack(enemy, player);
                            if (player.Health == 0)
                            {
                                die(player);
                            }
                        }
                    }
                }
                else if (input == "reload")
                {
                    if (AmmoSystem.Reload(player))
                    {
                        attack(enemy, player);
                        if (player.Health == 0)
                        {
                            die(player);
                        }
                    }
                }
                else if (input == "ability" || input == "special")
                {
                    if (AbilitySystem.TryUse(player, enemy))
                    {
                        if (enemy.Health > 0)
                        {
                            attack(enemy, player);
                            if (player.Health == 0)
                            {
                                die(player);
                            }
                        }
                        else
                        {
                            Console.WriteLine($"You defeated {enemy.Name}!");
                            return;
                        }
                    }
                }
                else if (input == "status" || input == "effects")
                {
                    StatusEffectManager.DisplayEffects(player);
                    StatusEffectManager.DisplayEffects(enemy);
                }
                else if (input == "parry") // Attempt to parry the enemy's attack
                {
                    parry(player, enemy);
                    if (enemy.Health > 0)
                    {
                        attack(enemy, player);
                        if (player.Health == 0)
                        {
                            die(player);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"You defeated {enemy.Name}!");
                        player.Strength = defaultStrength;
                        return;
                    }
                }
                else // If the input is neither "attack", "run" or "parry", display an error message and prompt the player to try again.
                {
                    Console.WriteLine("Invalid input. Please try again.");
                }
                CombatHooks.EndRound(player, enemy);
                player.DisplayPlayerInfo();
                enemy.DisplayEnemyInfo();
            }

        }
        public static void waveDefense(Player player, Enemy enemy) // exact same as fight, but you cant run!
        {
            try
            {
                WaveDefenseEncounter(player, enemy);
            }
            finally
            {
                GameState.ClearConsole();
                if (enemy.Health <= 0)
                {
                    CombatHooks.AwardScrapForDefeat(enemy);
                }
            }
        }

        private static void WaveDefenseEncounter(Player player, Enemy enemy)
        {
            CombatHooks.BeginFight(player, enemy);
            int defaultStrength = player.Strength; // saves players original strength so we can revert temporary stat changes
            Console.WriteLine($"You are fighting {enemy.Name}!");
            enemy.DisplayEnemyInfo();
            while (player.Health > 0 && enemy.Health > 0)
            {
                Console.WriteLine("What do you want to do? (Attack / Parry / Reload / Ability / Status / Inventory)");
                string input = Console.ReadLine().ToLower();
                if (input == "inventory" || input == "inv")
                {
                    if (inventorySystem.DisplayCombatInventory(player) && enemy.Health > 0)
                    {
                        attack(enemy, player);
                        if (player.Health == 0)
                        {
                            die(player);
                        }
                    }
                }
                else if (input == "attack")
                {
                    attack(player, enemy);
                    if (enemy.Health > 0)
                    {
                        attack(enemy, player);
                        if (player.Health == 0)
                        {
                            die(player);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"You defeated {enemy.Name}!");
                        return;
                    }
                }
                else if (input == "reload")
                {
                    if (AmmoSystem.Reload(player))
                    {
                        attack(enemy, player);
                        if (player.Health == 0)
                        {
                            die(player);
                        }
                    }
                }
                else if (input == "ability" || input == "special")
                {
                    if (AbilitySystem.TryUse(player, enemy))
                    {
                        if (enemy.Health > 0)
                        {
                            attack(enemy, player);
                            if (player.Health == 0)
                            {
                                die(player);
                            }
                        }
                        else
                        {
                            Console.WriteLine($"You defeated {enemy.Name}!");
                            return;
                        }
                    }
                }
                else if (input == "status" || input == "effects")
                {
                    StatusEffectManager.DisplayEffects(player);
                    StatusEffectManager.DisplayEffects(enemy);
                }
                else if (input == "parry") // Attempt to parry the enemy's attack
                {
                    parry(player, enemy);
                    if (enemy.Health > 0)
                    {
                        attack(enemy, player);
                        if (player.Health == 0)
                        {
                            die(player);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"You defeated {enemy.Name}!");
                        player.Strength = defaultStrength;
                        return;
                    }
                }
                else // If the input is neither "attack" or "parry", display an error message and prompt the player to try again.
                {
                    Console.WriteLine("Invalid input. Please try again.");
                }
                CombatHooks.EndRound(player, enemy);
                player.DisplayPlayerInfo();
                enemy.DisplayEnemyInfo();
            }
        }
        public static void attack(Humanoid attacker, Humanoid defender) // Remember to expand this is in the future so bosses can have their own move set. 
        {
            CombatHooks.BeforeAttack(attacker, defender);
            Random critChance = new Random();
            Random noBullets = new Random();
            int bulletNo = 1;
            int critHit = critChance.Next(1, 11);
            int damage = (int)(attacker.Strength * 0.5) + attacker.equippedWeapon.Damage;
            if (critHit < 9)
            {
                damage = (int)(damage + (attacker.Strength * 0.5));
            }
            if (attacker.equippedWeapon == bossWeaponDatabase.machineGun)
            {
                bulletNo = noBullets.Next(1, 5);
            }
            bulletNo = CombatHooks.PrepareShots(attacker, bulletNo); // ammo use (player ranged weapons only)
            if (bulletNo == 0)
            {
                return; // empty magazine
            }
            if (CombatHooks.AttackAvoided(attacker, defender))
            {
                return; // dodged
            }
            damage = CombatHooks.AdjustDamage(attacker, defender, damage); // ammo bonus, status effects, enemy traits
            for (int i = 1; i <= bulletNo; i++)
            {
                defender.Health -= damage;
            }
            if (defender.Health < 0)
            {
                defender.Health = 0;
            }
            Console.WriteLine($"{attacker.Name} hits {defender.Name} for {damage*bulletNo} damage! {defender.Name} has {defender.Health} health left.");
            CombatHooks.AfterHit(attacker, defender); // bleeding from stabs, poison, etc.
        }
        public static void parry(Humanoid defender, Humanoid attacker) // block attack / reduce damage and add +5 strength for attacker next move!
        {
            int damage = (int)(attacker.Strength * 0.5) + attacker.equippedWeapon.Damage;
            damage = (int)(damage * 0.5); // Reduce damage by 50%
            damage = CombatHooks.AdjustParryDamage(defender, attacker, damage);
            defender.Health -= damage;
            defender.Strength += 5; // Increase defender's strength by 5 for the next move
            if (defender.Health < 0)
            {
                defender.Health = 0;
            }
            Console.WriteLine($"{defender.Name} parries the attack and takes {damage} damage! {defender.Name} has {defender.Health} health left.");
        }
        public static void die(Player player)
        {
            Console.WriteLine("rip");
            Console.ReadKey();
            GameState.IsRunning = false;
            Environment.Exit(0);
        }
    }
}  