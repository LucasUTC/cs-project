#nullable disable
using System;
using System.Collections.Generic;

namespace gameManager
{
    // ------------------------------------------------------------------
    //  DAY EVENTS AND STORY PROGRESSION (todo #5)
    //  dayManager already calls day1End(); the commented-out day2End..day9End lines now call into here.
    //
    //  Night 1  (existing)  Scavenger raid                               -> dayManager.day1End
    //  Night 2  Story: radio message          + wave + random encounter
    //  Night 3  DECISION: wounded Raider      + wave + random encounter
    //  Night 4  Story: the Reikgon     BOSS-ish: Hidden  + random encounter
    //  Night 5  BOSS: The Guard (+ story)
    //  Night 6  Sledgehammer wave, DECISION: the Cult's pact
    //  Night 7  BOSS: Sickler (unless the Raiders or the Cult intervene)
    //  Night 8  DECISION: Scavenger truce or a gun-scav assault
    //  Night 9  BOSS: THE Businessman
    //  Night 10 (existing)  Yosef -> epilogue / ending, chosen by your decisions
    //
    //  Decisions are stored as flags / faction standing in GameState so later nights can react.
    // ------------------------------------------------------------------
    public static class DayEvents
    {
        // ---------- helpers ----------

        private static string Ask(string prompt, params string[] options)
        {
            while (true)
            {
                Console.WriteLine(prompt);
                Console.WriteLine("(" + string.Join(" / ", options) + ")");
                string line = Console.ReadLine();
                if (line == null)
                {
                    return options[options.Length - 1].ToLower();
                }
                string input = line.Trim().ToLower();
                foreach (string option in options)
                {
                    if (option.ToLower() == input)
                    {
                        return input;
                    }
                }
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }

        private static void Heal(Player player, double fraction)
        {
            int amount = (int)(player.maxHealth * fraction);
            player.Health = Math.Min(player.maxHealth, player.Health + amount);
            Console.WriteLine($"You patch yourself up. (+{amount} health, now {player.Health}/{player.maxHealth})");
        }

        // A night defence: the player cannot run. Heals a little between enemies, like your day 1 does.
        private static void RunWave(Player player, params Enemy[] enemies)
        {
            Console.WriteLine("Warning: incoming hostiles!");
            for (int i = 0; i < enemies.Length; i++)
            {
                fightEnemy.waveDefense(player, enemies[i]);
                if (i < enemies.Length - 1)
                {
                    Heal(player, 0.2);
                }
            }
            Console.WriteLine("Area successfully defended.");
        }

        // Called from dayManager at the end of every day (before the day counter goes up).
        public static void EndOfDayCommon(Player player, int dayNumber)
        {
            StatusEffectManager.OvernightTick(player);
            player.Stamina = AbilitySystem.MaxStamina(player);
        }

        // ---------- nightly events ----------

        public static void Day2End(Player player)
        {
            GameState.AddStory("Static on the Radio",
                "Halfway through the night, the dead radio on your workbench coughs to life. A woman's voice, in ISD protocol: " +
                "'Fourth wave... if you can hear this, do not follow the voices in the snow. Do not trust anything wearing a scavenger's face.' " +
                "Then only static.");
            GameState.ChangeStanding("ISD", 1);
            RunWave(player, EnemyFactory.Create("Lead Pipe Scavenger"), EnemyFactory.Create("Ice Axe Scavenger"));
            RandomEncounter(player);
        }

        public static void Day3End(Player player)
        {
            GameState.AddStory("The Deserter",
                "A Raider stumbles up to your barricade, armour scorched, the castle sigil half scratched off his shoulder. " +
                "'The Queen is selling the garrison,' he rasps. 'UMG pays her in ammunition. I want out.'");
            string choice = Ask("What do you do with the deserter?", "help", "rob", "ignore");
            if (choice == "help")
            {
                Console.WriteLine("You dress his wounds and share your rations. He leaves you his military-grade helmet and a warning about the castle.");
                unlockedHelmetDictionary.unlockHelmet(ArmourDatabase.M17);
                GameState.SetFlag("helped_raider", true);
                GameState.ChangeStanding("Raiders", 2);
            }
            else if (choice == "rob")
            {
                Console.WriteLine("You take his chestplate while he is too weak to stop you. He curses you as he crawls off into the snow.");
                unlockedChestplateDictionary.unlockChestplate(ArmourDatabase.Rook);
                GameState.SetFlag("robbed_raider", true);
                GameState.ChangeStanding("Raiders", -2);
            }
            else
            {
                Console.WriteLine("You close the barricade. Whatever happens to him, happens.");
            }
            RunWave(player, EnemyFactory.Create("Crowbar Scavenger"), EnemyFactory.Create("Baseball Bat Scavenger"));
            RandomEncounter(player);
        }

        public static void Day4End(Player player)
        {
            GameState.AddStory("What Wears the Dead",
                "ISD files describe the Reikgon as shadows that crawl into the dying and wear them. Scavengers fear them as much as you do. " +
                "Tonight, something is in the barricade's blind spot... and you cannot see it.");
            RunWave(player, new Hidden());
            RandomEncounter(player);
        }

        public static void Day5End(Player player)
        {
            GameState.AddStory("The Guard",
                "A Raider in heavy kit - the castle's Guard - has crossed the wasteland alone with a modded AKM. " +
                "He carries a scorched ISD tag. You recognise the unit number. It belonged to a second-wave agent.");
            Heal(player, 0.3);
            RunWave(player, new Guard());
            Console.WriteLine("Among his things you find the tag, a data slate, and a sleek helmet.");
            unlockedHelmetDictionary.unlockHelmet(ArmourDatabase.Wraith);
            GameState.AddStory("ISD Data Slate",
                "'The agency does not recover bodies. It recovers equipment.' The slate lists every wave of agents sent to Eden 227... and where their gear ended up.");
            GameState.ChangeStanding("ISD", -1);
        }

        public static void Day6End(Player player)
        {
            GameState.AddStory("Heavier Hitters",
                "From tonight the scavengers are better armed and better organised. The big one with the sledgehammer is the one to fear.");
            RunWave(player, EnemyFactory.Create("Sledgehammer Scavenger"), EnemyFactory.Create("Pitchfork Scavenger"));

            GameState.AddStory("The Pact",
                "A robed figure stands at the edge of the light. A Reikgon cultist - they guard the lab beneath the castle. " +
                "'The shadows do not hunt those who kneel,' it says. 'Take our mark and be strong. Refuse, and we take it from you.'");
            string choice = Ask("Do you accept the cult's mark? (permanent)", "accept", "refuse");
            if (choice == "accept")
            {
                Console.WriteLine("The mark burns into your palm. Power floods your arms... and something cold settles in the wound.");
                player.Strength += 10;
                GameState.SetFlag("cult_pact", true);
                GameState.ChangeStanding("Reikgon Cult", 3);
                GameState.ChangeStanding("ISD", -2);
                StatusEffectManager.Apply(player, new Infection());
            }
            else
            {
                Console.WriteLine("You refuse. The cultists attack.");
                GameState.ChangeStanding("Reikgon Cult", -2);
                RunWave(player, EnemyFactory.Create("Knife Cultist"), EnemyFactory.Create("Ranged Cultist"));
            }
            RandomEncounter(player);
        }

        public static void Day7End(Player player)
        {
            GameState.AddStory("The Crying",
                "Pitched-down crying drifts across the snow. A chained shadow has broken loose from somewhere in the castle - the Sickler.");
            if (GameState.HasFlag("cult_pact"))
            {
                Console.WriteLine("The Sickler staggers to the barricade... then sinks to its knees before your mark. It does not attack. It is only weeping.");
                GameState.AddStory("Kneeling Shadow", "The Reikgon do not hunt the marked. The mark is a cage, and a key.");
            }
            else if (GameState.HasFlag("helped_raider"))
            {
                Console.WriteLine("Distant gunfire. The deserter you helped leads a Raider squad against the Sickler. By dawn, the crying has stopped.");
                GameState.AddStory("A Debt Repaid", "The Raiders held the line. For one night, they were on your side.");
                GameState.ChangeStanding("Raiders", 1);
            }
            else
            {
                Console.WriteLine("Nobody is coming to help. It is coming for you.");
                Heal(player, 0.3);
                Sickler sickler = new Sickler("Sickler", 500, 100, 25, 20, 10, true, bossWeaponDatabase.sicklerMelee, "Cursed");
                fightEnemy.waveDefense(player, sickler);
                Console.WriteLine("Among the shadow's remains you find heavy-duty greaves.");
                unlockedLegsDictionary.unlockLegs(ArmourDatabase.BastionGreaves);
            }
            RandomEncounter(player);
        }

        public static void Day8End(Player player)
        {
            GameState.AddStory("The Warden's Offer",
                "A scavenger in a patchwork uniform walks up to your barricade with his hands open. 'We're done fighting you,' he says. " +
                "'Yosef is coming for all of us. UMG's death squads follow him. Give us ammunition, and we stand with you.'");
            string choice = Ask("Do you accept the Scavengers' truce? (permanent)", "truce", "refuse");
            if (choice == "truce")
            {
                int cost = Math.Min(10, AmmoDatabase.shortAmmo.Amount);
                AmmoDatabase.shortAmmo.Amount -= cost;
                Console.WriteLine($"You hand over {cost} rounds. In return the Warden gives you hollow-point rounds and the Raider patrol routes.");
                AmmoDatabase.addAmmo(AmmoDatabase.hollowPointAmmo, 15);
                GameState.SetFlag("scav_truce", true);
                GameState.ChangeStanding("Scavs", 3);
                Console.WriteLine("No attack comes tonight.");
            }
            else
            {
                Console.WriteLine("You turn him away. By nightfall, the Scavengers come back with guns instead of words.");
                GameState.ChangeStanding("Scavs", -2);
                List<Enemy> wave = new List<Enemy>();
                wave.Add(EnemyFactory.Create("Glock 17 Scavenger"));
                wave.Add(EnemyFactory.Create("AK-74 Scavenger"));
                if (GameState.GetStanding("Raiders") <= -2)
                {
                    Console.WriteLine("A sniper from the castle joins in - the Raiders remember what you did to their deserter.");
                    wave.Add(EnemyFactory.Create("CheyTac M200 Raider"));
                }
                RunWave(player, wave.ToArray());
                Console.WriteLine("Among the bodies you find a pair of light, military leggings.");
                unlockedLegsDictionary.unlockLegs(ArmourDatabase.Strider);
            }
            RandomEncounter(player);
        }

        public static void Day9End(Player player)
        {
            GameState.AddStory("Bad Business",
                "A man in an immaculate suit steps out of an armoured car, two M60-E6s slung from his shoulders. UMG's representative. " +
                "'The ISD sold your wave's flight plans a year ago,' he says. 'Nothing personal. It's just business.'");
            if (GameState.HasFlag("scav_truce"))
            {
                Console.WriteLine("The Scavengers you made peace with patch you up before the fight.");
                Heal(player, 0.3);
            }
            else
            {
                Heal(player, 0.15);
            }
            RunWave(player, new TheBusinessman());
            Console.WriteLine("His armoured car holds a bulwark-grade chestplate, and a belt-fed machine gun with piercing rounds.");
            unlockedChestplateDictionary.unlockChestplate(ArmourDatabase.Bulwark);
            unlockedWeaponsDatabase.unlockWeapon(bossWeaponDatabase.machineGun);
            AmmoDatabase.addAmmo(AmmoDatabase.piercingAmmo, 60);
            GameState.ChangeStanding("ISD", -2);
        }

        // Called from dayManager.day10 after the Yosef fight.
        public static void Epilogue(Player player, Enemy boss)
        {
            while (boss.Health > 0)
            {
                Console.WriteLine("You can't run from this. Yosef is on you!");
                fightEnemy.waveDefense(player, boss);
            }
            GameState.AddStory("Dawn", "Yosef falls. The shooting stops. For the first time in ten days, the snow is silent.");
            if (GameState.HasFlag("cult_pact"))
            {
                Console.WriteLine("ENDING: OBLIVION. The shadows gather at your feet and bow. The mark on your hand has stopped burning. Eden 227 has a new master.");
            }
            else if (GameState.HasFlag("scav_truce") && GameState.GetStanding("Scavs") >= 3)
            {
                Console.WriteLine("ENDING: A NEW SETTLEMENT. The Scavengers rebuild beside your barricade. Wave four is the first to survive Eden 227 - and the first to stay.");
            }
            else
            {
                Console.WriteLine("ENDING: EVACUATION. An ISD dropship breaks through the clouds. You board without looking back. They will ask what you saw - and you have a very long list.");
            }
            Console.WriteLine($"Days survived: {GameState.HighestDayReached}. Thanks for playing!");
            GameState.IsRunning = false;
        }

        // ---------- random encounters ----------

        public static void RandomEncounter(Player player)
        {
            Console.WriteLine();
            switch (Dice.Range(0, 5))
            {
                case 0:
                    WoundedScavenger(player);
                    break;
                case 1:
                    SupplyCache(player);
                    break;
                case 2:
                    DrifterTrader(player);
                    break;
                case 3:
                    Blizzard(player);
                    break;
                default:
                    LoneScavenger(player);
                    break;
            }
        }

        private static void WoundedScavenger(Player player)
        {
            Console.WriteLine("A wounded scavenger collapses at the edge of your barricade, clutching a bleeding side.");
            string choice = Ask("What do you do?", "help", "rob", "ignore");
            if (choice == "help")
            {
                GameState.ChangeStanding("Scavs", 1);
                if (Dice.Chance(0.25))
                {
                    Console.WriteLine("Their wound was filthy. You catch something nasty while bandaging it.");
                    StatusEffectManager.Apply(player, new Infection());
                }
                else
                {
                    Console.WriteLine("They press a handful of rounds into your hand before limping away.");
                    AmmoDatabase.addAmmo(AmmoDatabase.shortAmmo, 8);
                }
            }
            else if (choice == "rob")
            {
                GameState.ChangeStanding("Scavs", -1);
                Console.WriteLine("You take what they carry.");
                AmmoDatabase.addAmmo(AmmoDatabase.otherAmmo, 6);
                if (Dice.Chance(0.3))
                {
                    Console.WriteLine("They weren't as helpless as they looked!");
                    RunWave(player, EnemyFactory.Create("Lead Pipe Scavenger"));
                }
            }
            else
            {
                Console.WriteLine("You look away. The snow covers the rest.");
            }
        }

        private static void SupplyCache(Player player)
        {
            Console.WriteLine("You spot a half-buried supply crate near the barricade.");
            string choice = Ask("Open it?", "open", "leave");
            if (choice == "open")
            {
                if (Dice.Chance(0.3))
                {
                    int damage = 25;
                    player.Health = Math.Max(1, player.Health - damage);
                    Console.WriteLine($"It was rigged! Rusty shrapnel tears into you for {damage} damage.");
                    StatusEffectManager.Apply(player, new Infection());
                }
                else
                {
                    Console.WriteLine("Medical supplies, ammunition, and a few useful scraps.");
                    player.Health = Math.Min(player.maxHealth, player.Health + 30);
                    AmmoDatabase.addAmmo(AmmoDatabase.shortAmmo, 10);
                    if (Dice.Chance(0.2))
                    {
                        ArmourTools.GiveRandomArmour();
                    }
                }
            }
            else
            {
                Console.WriteLine("Not worth the risk. You leave it buried.");
            }
        }

        private static void DrifterTrader(Player player)
        {
            Console.WriteLine("A hooded drifter waits at the edge of your light, holding up two bundles.");
            string choice = Ask("'Blood for bullets, or bullets for medicine.'", "blood", "medicine", "leave");
            if (choice == "blood")
            {
                player.Health = Math.Max(1, player.Health - 15);
                Console.WriteLine("You give up 15 health. The drifter hands over a box of hollow-point rounds.");
                AmmoDatabase.addAmmo(AmmoDatabase.hollowPointAmmo, 12);
            }
            else if (choice == "medicine")
            {
                if (AmmoDatabase.shortAmmo.Amount >= 6)
                {
                    AmmoDatabase.shortAmmo.Amount -= 6;
                    Console.WriteLine("You trade 6 rounds for antibiotics and bandages.");
                    StatusEffectManager.TreatWounds(player);
                    player.Health = Math.Min(player.maxHealth, player.Health + 30);
                }
                else
                {
                    Console.WriteLine("You don't have enough ammunition to trade. The drifter shrugs and disappears.");
                }
            }
            else
            {
                Console.WriteLine("The drifter melts back into the snow.");
            }
        }

        private static void Blizzard(Player player)
        {
            Console.WriteLine("A blizzard slams into the safe zone. You spend the night holding the barricade together.");
            player.Health = Math.Max(1, player.Health - 15);
            player.Stamina = Math.Max(0, player.Stamina - 20);
            Console.WriteLine("Frostbite and exhaustion take their toll. (-15 health, -20 stamina)");
        }

        private static void LoneScavenger(Player player)
        {
            Console.WriteLine("A lone scavenger limps toward your barricade with their hands raised.");
            string choice = Ask("Let them in?", "let in", "turn away");
            if (choice == "let in")
            {
                if (GameState.CurrentDay >= 4 && Dice.Chance(0.5))
                {
                    Console.WriteLine("Something about them is wrong. They don't blink...");
                    RunWave(player, new Skinner());
                }
                else
                {
                    Console.WriteLine("They share a few rounds, and some news about the castle, before moving on.");
                    AmmoDatabase.addAmmo(AmmoDatabase.shortAmmo, 6);
                    GameState.ChangeStanding("Scavs", 1);
                }
            }
            else
            {
                Console.WriteLine("You wave them off. They disappear into the white.");
            }
        }
    }
}
