using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
#pragma warning disable CS8604
#pragma warning disable CS8600

namespace gameManager
{
    public class playerCreator
    {
        public static Player CreatePlayer()
        {
            Console.WriteLine("Welcome! Enter your name: ");
            string playerName = Console.ReadLine();
            GameState.ClearConsole();
            Perk playerPerk = new perkDictionary().getPlayerPerk();
            Player player = new Player(playerName, 200, 100, 10, 10, 10, 200, ArmourDatabase.basicHelmet, ArmourDatabase.basicChestplate, ArmourDatabase.basicLegs, playerPerk);
            player.perk = playerPerk;
            return player;
        }
        public static void updateArmourHealth(Player player)
        {
            int totalArmourHealth = player.equippedHelmet.Defence + player.equippedChestplate.Defence + player.equippedLegs.Defence;
            player.maxHealth = 200 + totalArmourHealth;
            player.Health = player.maxHealth;
        }
    }

}
