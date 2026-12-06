global using System.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace gameManager
#pragma warning disable CS8600
#pragma warning disable CS8602
#pragma warning disable CS8601
#pragma warning disable CS0219
{

    public static class Program
    {
        public static void Main(string[] args)
        {
            unlockedHelmetDictionary.unlockHelmet(ArmourDatabase.basicHelmet);
            unlockedLegsDictionary.unlockLegs(ArmourDatabase.basicLegs);
            unlockedChestplateDictionary.unlockChestplate(ArmourDatabase.basicChestplate);
            WeaponDatabase.BuildWeaponDictionary();
            Player player = playerCreator.CreatePlayer();
            playerCreator.updateArmourHealth(player);
            GameState.Start(player);
            if (player.perk.Name == "Apostle") 
            {
                player.equippedWeapon = perkWeaponDatabase.theourgiaHand;
            }
            tutorialSpace.StartTutorial(player);
        }
    }
}

