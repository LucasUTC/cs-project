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
    public class tutorialSpace
    {
        public static void StartTutorial(Player player)
        {
            player.DisplayPlayerInfo();
            Boolean correctAnswer = false;
            while (!correctAnswer)
            {
                Console.WriteLine("-------------TUTORIAL-------------");
                Console.WriteLine("Would you like a tutorial? (yes/no/view inventory/lore): ");
                string input = Console.ReadLine();
                if (input.ToLower() == "yes" || input.ToLower() == "y")
                {
                    unlockedWeaponsDatabase.unlockWeapon(WeaponDatabase.theDecimator);
                    player.EquipWeapon(WeaponDatabase.theDecimator);
                    correctAnswer = true;
                    player.DisplayPlayerInfo();
                    WeaponDatabase.theDecimator.DisplayInfo();
                    fightEnemy.Fight(player, EnemyDatabase.combatKnifeScavenger);
                    fightEnemy.Fight(player, EnemyDatabase.SledgeQueenTutorial);
                    unlockedWeaponsDatabase.lockWeapon(WeaponDatabase.theDecimator);
                    player.equippedWeapon = WeaponDatabase.sword;
                    Console.WriteLine("(END OF TUTORIAL. GOOD LUCK!)");
                    dayManager.StartDay(player, 1, 3);
                }
                else if (input.ToLower() == "no" || input.ToLower() == "n")
                {
                    Console.WriteLine("You chose not to test do the tutorial and embark quickly on your journey through EDEN-227.");
                    Console.WriteLine("(END OF TUTORIAL. GOOD LUCK!)");
                    dayManager.StartDay(player, 1, 3);
                }
                else if (input.ToLower() == "view inventory" || input.ToLower() == "view")
                {
                    inventorySystem.DisplayInventory(player);
                }
                else if (input.ToLower() == "lore")
                {
                    Console.WriteLine("Lore:");
                    loreSystem.DisplayLore(player);
                    StartTutorial(player);
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter 'yes' or 'no'.");
                }
#pragma warning restore CS8600
#pragma warning restore CS8602
#pragma warning restore CS8601
            }
        }
    }
}
