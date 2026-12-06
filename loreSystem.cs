using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gameManager
{
    public class loreSystem
    {
        public static void DisplayLore(Player player)
        {
            Console.WriteLine("Welcome to Eden, a completely different system than the one we're used to, \"Sol\" or \"The Solar System\". The system features a white dwarf star (A colder remnant of a depleted star, that VERY slowly cools down to a black dwarf star). Plenty of these \"Neo-Thermal Generators\" were put up across every colonized planet in the system, so we can keep them warm. Eden 227 is one of those planets.");
            Console.WriteLine("Unfortunately, the planet was overrun by the actions of the UMG (Ulacylon Megagroup). Whilst they do not have jurisdiction over Eden 227, the actions they have taken in the New World, such as the Survival of the Fittest games, have spread over. Eden is now a wasteland to which they send death squads to.");
            Console.WriteLine($"The ISD agency, the agency you work for, {player.Name}, is an organization which serves as a pseudo-government which was instated in case the government in the New Earth failed. The ISD deploy agents in waves, varying in equipment, abilities and gadgets.");
            Console.WriteLine("So far, three waves of agents have been deployed. Out of the three, nobody has survived.");
            Console.WriteLine("This is where you come in. You are part of the fourth wave of agents, and you are the only one who has survived. You have been sent to Eden 227 to investigate the UMG's actions and put an end to their operations.");
            return;
        }
    }
}
