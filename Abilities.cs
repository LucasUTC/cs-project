#nullable disable
using System;

namespace gameManager
{
    // ------------------------------------------------------------------
    //  SPECIAL ABILITIES (todo #4)
    //  Ability (abstract) -> Bloodrage (Berserker), Immovable (Juggernaut), BloodRite (Apostle)
    //  Each perk owns one ability (Perk.SpecialAbility). Abilities cost stamina and have a cooldown.
    // ------------------------------------------------------------------

    public abstract class Ability
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public int StaminaCost { get; protected set; }
        public int Cooldown { get; protected set; }          // rounds before it can be used again
        public int CooldownRemaining { get; set; }

        protected Ability(string name, string description, int staminaCost, int cooldown)
        {
            Name = name;
            Description = description;
            StaminaCost = staminaCost;
            Cooldown = cooldown;
            CooldownRemaining = 0;
        }

        public virtual bool CanUse(Player user, out string reason)
        {
            if (CooldownRemaining > 0)
            {
                reason = $"{Name} is on cooldown for {CooldownRemaining} more round(s).";
                return false;
            }
            if (user.Stamina < StaminaCost)
            {
                reason = $"Not enough stamina for {Name} ({user.Stamina}/{StaminaCost}).";
                return false;
            }
            reason = "";
            return true;
        }

        // Returns true if the ability was used (and so the player's turn was spent).
        public bool Use(Player user, Humanoid target)
        {
            string reason;
            if (!CanUse(user, out reason))
            {
                Console.WriteLine(reason);
                return false;
            }
            user.Stamina -= StaminaCost;
            Console.WriteLine($"{user.Name} uses {Name}!");
            Activate(user, target);
            CooldownRemaining = Cooldown;
            if (user.Stamina <= 10 && !StatusEffectManager.Has<Exhaustion>(user))
            {
                Console.WriteLine("You've pushed yourself too hard!");
                StatusEffectManager.Apply(user, new Exhaustion(2));
            }
            return true;
        }

        protected abstract void Activate(Player user, Humanoid target);

        public void TickCooldown()
        {
            if (CooldownRemaining > 0)
            {
                CooldownRemaining--;
            }
        }

        public string Summary()
        {
            return $"{Name} - {Description} (Cost: {StaminaCost} stamina, Cooldown: {Cooldown} rounds)";
        }
    }

    public class Bloodrage : Ability // Berserker: temporary damage boost
    {
        public Bloodrage() : base("Bloodrage", "Fly into a rage: deal 50% more damage for 3 rounds, but take 25% more damage.", 30, 5) { }
        protected override void Activate(Player user, Humanoid target)
        {
            StatusEffectManager.Apply(user, new Rage(3));
        }
    }

    public class Immovable : Ability // Juggernaut: defensive stance
    {
        public Immovable() : base("Immovable", "Plant your feet: take half damage for 3 rounds, but deal 25% less.", 25, 5) { }
        protected override void Activate(Player user, Humanoid target)
        {
            StatusEffectManager.Apply(user, new IronStance(3));
        }
    }

    public class BloodRite : Ability // Apostle: special weapon ability (Theourgia's Hand)
    {
        public BloodRite() : base("Blood Rite", "Sacrifice 10% of your max health. Theourgia's Hand strikes for double damage and leaves the target bleeding.", 35, 4) { }
        protected override void Activate(Player user, Humanoid target)
        {
            int cost = Math.Max(1, user.maxHealth / 10);
            user.Health -= cost;
            if (user.Health < 1)
            {
                user.Health = 1;
            }
            Console.WriteLine($"{user.Name} bleeds for the Hand... ({cost} health sacrificed, {user.Health} left)");
            int damage = (int)(user.Strength * 0.5) + (perkWeaponDatabase.theourgiaHand.Damage * 2);
            AbilitySystem.DealAbilityDamage(user, target, damage);
            if (target.Health > 0)
            {
                StatusEffectManager.Apply(target, new Bleeding(4));
            }
        }
    }

    public static class AbilitySystem
    {
        public const int StaminaCap = 100;
        public const int StaminaRegenPerRound = 10;

        // 100 stamina plus whatever the perk gives (or takes away)
        public static int MaxStamina(Player player)
        {
            int bonus = (player.perk != null) ? player.perk.StaminaBonus : 0;
            return Math.Max(30, StaminaCap + bonus);
        }

        private static Ability GetAbility(Player player)
        {
            if (player == null || player.perk == null)
            {
                return null;
            }
            return player.perk.SpecialAbility;
        }

        public static void BeginFight(Player player)
        {
            Ability ability = GetAbility(player);
            if (ability != null)
            {
                ability.CooldownRemaining = 0;
                Console.WriteLine($"Special ability ready: {ability.Name} (type 'ability', costs {ability.StaminaCost} stamina).");
            }
        }

        public static bool TryUse(Player player, Humanoid target)
        {
            Ability ability = GetAbility(player);
            if (ability == null)
            {
                Console.WriteLine("Your perk has no special ability.");
                return false;
            }
            return ability.Use(player, target);
        }

        public static void EndRound(Player player)
        {
            Ability ability = GetAbility(player);
            if (ability != null)
            {
                ability.TickCooldown();
            }
            if (!StatusEffectManager.Has<Exhaustion>(player) && player.Stamina < MaxStamina(player))
            {
                player.Stamina = Math.Min(MaxStamina(player), player.Stamina + StaminaRegenPerRound);
            }
        }

        public static void DealAbilityDamage(Humanoid user, Humanoid target, int damage)
        {
            damage = StatusEffectManager.ModifyOutgoing(user, damage);
            damage = StatusEffectManager.ModifyIncoming(target, damage);
            Enemy enemy = target as Enemy;
            if (enemy != null)
            {
                damage = enemy.ModifyIncomingDamage(damage, user);
            }
            if (damage < 0)
            {
                damage = 0;
            }
            target.Health -= damage;
            if (target.Health < 0)
            {
                target.Health = 0;
            }
            Console.WriteLine($"{user.Name} hits {target.Name} for {damage} damage! {target.Name} has {target.Health} health left.");
        }

        public static void DisplayAbility(Player player)
        {
            Ability ability = GetAbility(player);
            if (ability == null)
            {
                Console.WriteLine("Special ability: none");
            }
            else
            {
                Console.WriteLine("Special ability: " + ability.Summary());
            }
        }
    }

    // Reusable ability types configured by the perks.
    public class DamageAbility : Ability
    {
        private int baseDamage;
        private Func<StatusEffect> targetEffect;
        public DamageAbility(string name, string description, int staminaCost, int cooldown, int baseDamage, Func<StatusEffect> targetEffect)
            : base(name, description, staminaCost, cooldown)
        {
            this.baseDamage = baseDamage;
            this.targetEffect = targetEffect;
        }
        protected override void Activate(Player user, Humanoid target)
        {
            AbilitySystem.DealAbilityDamage(user, target, baseDamage + (int)(user.Strength * 0.5));
            if (targetEffect != null && target.Health > 0)
            {
                StatusEffectManager.Apply(target, targetEffect());
            }
        }
    }

    public class BuffAbility : Ability
    {
        private Func<StatusEffect> userEffect;
        public BuffAbility(string name, string description, int staminaCost, int cooldown, Func<StatusEffect> userEffect)
            : base(name, description, staminaCost, cooldown)
        {
            this.userEffect = userEffect;
        }
        protected override void Activate(Player user, Humanoid target)
        {
            StatusEffectManager.Apply(user, userEffect());
        }
    }

    public class HealAbility : Ability
    {
        private double healFraction;
        private int staminaRestore;
        private bool curesWounds;
        public HealAbility(string name, string description, int staminaCost, int cooldown, double healFraction, int staminaRestore, bool curesWounds)
            : base(name, description, staminaCost, cooldown)
        {
            this.healFraction = healFraction;
            this.staminaRestore = staminaRestore;
            this.curesWounds = curesWounds;
        }
        protected override void Activate(Player user, Humanoid target)
        {
            int amount = (int)(user.maxHealth * healFraction);
            user.Health = Math.Min(user.maxHealth, user.Health + amount);
            Console.WriteLine($"{user.Name} recovers {amount} health. ({user.Health}/{user.maxHealth})");
            if (staminaRestore > 0)
            {
                user.Stamina = Math.Min(AbilitySystem.MaxStamina(user), user.Stamina + staminaRestore);
            }
            if (curesWounds)
            {
                StatusEffectManager.ClearCombatEffects(user);
            }
        }
    }

    public class SummonAbility : Ability
    {
        private string helperName;
        private int rounds;
        private int damagePerRound;
        private double incoming;
        public SummonAbility(string name, string description, int staminaCost, int cooldown, string helperName, int rounds, int damagePerRound, double incoming)
            : base(name, description, staminaCost, cooldown)
        {
            this.helperName = helperName;
            this.rounds = rounds;
            this.damagePerRound = damagePerRound;
            this.incoming = incoming;
        }
        protected override void Activate(Player user, Humanoid target)
        {
            StatusEffectManager.Apply(user, new Companions(helperName, $"{helperName} fight for you and draw fire.", rounds, target, damagePerRound, incoming));
        }
    }

    public class ExecuteAbility : Ability
    {
        private int executeBelow;
        private int fallbackDamage;
        private int healOnKill;
        private bool stunOtherwise;
        public ExecuteAbility(string name, string description, int staminaCost, int cooldown, int executeBelow, int fallbackDamage, int healOnKill, bool stunOtherwise)
            : base(name, description, staminaCost, cooldown)
        {
            this.executeBelow = executeBelow;
            this.fallbackDamage = fallbackDamage;
            this.healOnKill = healOnKill;
            this.stunOtherwise = stunOtherwise;
        }
        protected override void Activate(Player user, Humanoid target)
        {
            if (target.Health <= executeBelow && !(target is Boss))
            {
                Console.WriteLine($"{target.Name} is finished off instantly!");
                target.Health = 0;
                if (healOnKill > 0)
                {
                    user.Health = Math.Min(user.maxHealth, user.Health + healOnKill);
                    Console.WriteLine($"{user.Name} recovers {healOnKill} health.");
                }
            }
            else
            {
                AbilitySystem.DealAbilityDamage(user, target, fallbackDamage + (int)(user.Strength * 0.5));
                if (stunOtherwise && target.Health > 0)
                {
                    StatusEffectManager.Apply(target, new Stun(2));
                }
            }
        }
    }

    public class AmmoAbility : Ability
    {
        private int rounds;
        public AmmoAbility(string name, string description, int staminaCost, int cooldown, int rounds)
            : base(name, description, staminaCost, cooldown)
        {
            this.rounds = rounds;
        }
        public override bool CanUse(Player user, out string reason)
        {
            if (!(user.equippedWeapon is Ranged))
            {
                reason = "You need a ranged weapon equipped to use " + Name + ".";
                return false;
            }
            return base.CanUse(user, out reason);
        }
        protected override void Activate(Player user, Humanoid target)
        {
            Ranged gun = user.equippedWeapon as Ranged;
            AmmoDatabase.addAmmo(gun.LoadedAmmo, rounds);
        }
    }
}
