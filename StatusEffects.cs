#nullable disable
using System;
using System.Collections.Generic;

namespace gameManager
{
    // ------------------------------------------------------------------
    //  STATUS EFFECTS (todo #1)
    //  StatusEffect (abstract)
    //    |- DamageOverTimeEffect (abstract) -> Bleeding -> ArterialBleeding, Poison, Infection
    //    |- StatModifierEffect   (abstract) -> Fracture, Despair, Adrenaline
    //    |- Exhaustion, Rage, IronStance
    // ------------------------------------------------------------------

    /// <summary>A chance for an attacker's hit to inflict an effect. Used by weapons/enemies.</summary>
    public class OnHitEffect
    {
        public Func<StatusEffect> Create { get; private set; }
        public double Chance { get; private set; }
        public OnHitEffect(Func<StatusEffect> create, double chance)
        {
            Create = create;
            Chance = chance;
        }
    }

    public abstract class StatusEffect
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public int Duration { get; set; }            // rounds left. -1 = lasts until treated.
        public bool IsPersistent { get; protected set; } // persistent effects survive the end of a fight

        protected StatusEffect(string name, string description, int duration, bool persistent)
        {
            Name = name;
            Description = description;
            Duration = duration;
            IsPersistent = persistent;
        }

        public virtual void OnApply(Humanoid target) { }
        public virtual void OnTick(Humanoid target) { }
        public virtual void OnExpire(Humanoid target) { }      // always called when the effect is removed (undo stat changes here)
        public virtual void OnNaturalEnd(Humanoid target) { }  // only called when the timer runs out
        public virtual void Refresh(StatusEffect incoming)
        {
            if (incoming.Duration > Duration)
            {
                Duration = incoming.Duration;
            }
        }
        public virtual int ModifyOutgoingDamage(int damage) { return damage; }
        public virtual int ModifyIncomingDamage(int damage) { return damage; }
        public virtual string Describe()
        {
            string time = Duration < 0 ? "until treated" : Duration + " round(s)";
            return $"{Name} ({time}): {Description}";
        }
    }

    // ---------------- Damage over time ----------------

    public abstract class DamageOverTimeEffect : StatusEffect
    {
        public int DamagePerTick { get; protected set; }
        protected DamageOverTimeEffect(string name, string description, int duration, int damagePerTick, bool persistent)
            : base(name, description, duration, persistent)
        {
            DamagePerTick = damagePerTick;
        }
        protected virtual int GetTickDamage()
        {
            return DamagePerTick;
        }
        public override void OnTick(Humanoid target)
        {
            int dmg = GetTickDamage();
            target.Health -= dmg;
            if (target.Health < 0)
            {
                target.Health = 0;
            }
            Console.WriteLine($"{target.Name} suffers {dmg} damage from {Name}. ({target.Health} health left)");
        }
    }

    public class Bleeding : DamageOverTimeEffect
    {
        public Bleeding() : this(4) { }
        public Bleeding(int duration) : base("Bleeding", "Lose health every round.", duration, 8, false) { }
        protected Bleeding(string name, string description, int duration, int damage) : base(name, description, duration, damage, false) { }
    }

    public class ArterialBleeding : Bleeding // a stab that hits an artery: much worse than normal bleeding
    {
        public ArterialBleeding() : base("Arterial Bleeding", "A severed artery. Severe blood loss every round.", 3, 20) { }
    }

    public class Poison : DamageOverTimeEffect
    {
        public Poison() : base("Poison", "Toxins burn through you every round.", 5, 6, false) { }
    }

    public class Infection : DamageOverTimeEffect // persistent: gradually worsens, rest to treat it
    {
        public int Severity { get; private set; }
        private int ticks = 0;
        public Infection() : base("Infection", "A festering wound that gradually worsens. Resting helps.", -1, 2, true)
        {
            Severity = 1;
        }
        protected override int GetTickDamage()
        {
            return 2 * Severity;
        }
        public override void OnTick(Humanoid target)
        {
            base.OnTick(target);
            ticks++;
            if (ticks % 3 == 0 && Severity < 5)
            {
                Severity++;
                Console.WriteLine($"{target.Name}'s infection worsens! (Severity {Severity}/5)");
            }
        }
        public override void Refresh(StatusEffect incoming)
        {
            if (Severity < 5)
            {
                Severity++;
            }
        }
        public bool Weaken() // returns true once fully cured
        {
            Severity--;
            return Severity <= 0;
        }
        public override string Describe()
        {
            return $"Infection (severity {Severity}/5): {Description}";
        }
    }

    // ---------------- Stat modifiers ----------------

    public abstract class StatModifierEffect : StatusEffect
    {
        private int agilityChange;
        private int appliedAgility = 0;
        protected StatModifierEffect(string name, string description, int duration, int agilityChange, bool persistent)
            : base(name, description, duration, persistent)
        {
            this.agilityChange = agilityChange;
        }
        public override void OnApply(Humanoid target)
        {
            int newAgility = target.Agility + agilityChange;
            if (newAgility < 0)
            {
                newAgility = 0;
            }
            appliedAgility = newAgility - target.Agility;
            target.Agility = newAgility;
        }
        public override void OnExpire(Humanoid target)
        {
            target.Agility -= appliedAgility;
            appliedAgility = 0;
        }
    }

    public class Fracture : StatModifierEffect
    {
        public Fracture() : base("Fracture", "A broken limb slows you down. (reduced agility)", 6, -6, false) { }
    }

    public class Despair : StatModifierEffect // applied by the Hanger
    {
        public Despair() : base("Despair", "A suicidal influence saps your will to move. (reduced agility)", 4, -6, false) { }
    }

    public class Adrenaline : StatModifierEffect
    {
        public Adrenaline() : this(4) { }
        public Adrenaline(int duration) : base("Adrenaline", "Your body surges with power. (+40% damage, slightly faster)", duration, 3, false) { }
        public override int ModifyOutgoingDamage(int damage)
        {
            return (int)(damage * 1.4);
        }
        public override void OnNaturalEnd(Humanoid target)
        {
            Console.WriteLine("The adrenaline crashes...");
            StatusEffectManager.Apply(target, new Exhaustion(3));
        }
    }

    // ---------------- Other effects ----------------

    public class Exhaustion : StatusEffect
    {
        public Exhaustion() : this(3) { }
        public Exhaustion(int duration) : base("Exhaustion", "Stamina drained, and it will not recover until this passes.", duration, false) { }
        public override void OnApply(Humanoid target)
        {
            target.Stamina -= 20;
            if (target.Stamina < 0)
            {
                target.Stamina = 0;
            }
        }
    }

    public class Rage : StatusEffect // Berserker ability
    {
        public Rage() : this(3) { }
        public Rage(int duration) : base("Rage", "Deal 50% more damage, but take 25% more damage.", duration, false) { }
        public override int ModifyOutgoingDamage(int damage)
        {
            return (int)(damage * 1.5);
        }
        public override int ModifyIncomingDamage(int damage)
        {
            return (int)(damage * 1.25);
        }
    }

    public class IronStance : StatusEffect // Juggernaut ability
    {
        public IronStance() : this(3) { }
        public IronStance(int duration) : base("Iron Stance", "Take half damage, but deal 25% less.", duration, false) { }
        public override int ModifyOutgoingDamage(int damage)
        {
            return (int)(damage * 0.75);
        }
        public override int ModifyIncomingDamage(int damage)
        {
            return (int)(damage * 0.5);
        }
    }

    // ---------------- Manager ----------------

    public static class StatusEffectManager
    {
        public static void Apply(Humanoid target, StatusEffect effect)
        {
            if (target.Health <= 0)
            {
                return;
            }
            Player protectedPlayer = target as Player;
            if (protectedPlayer != null && protectedPlayer.perk != null && protectedPlayer.perk.IsImmuneTo(effect))
            {
                Console.WriteLine($"{target.Name} is immune to {effect.Name}!");
                return;
            }
            if (effect is Stun && target is Boss)
            {
                Console.WriteLine($"{target.Name} shrugs off the stun!");
                return;
            }
            foreach (StatusEffect existing in target.StatusEffects)
            {
                if (existing.GetType() == effect.GetType())
                {
                    existing.Refresh(effect);
                    Console.WriteLine($"{target.Name}'s {existing.Name} is renewed.");
                    return;
                }
            }
            target.StatusEffects.Add(effect);
            Console.WriteLine($"{target.Name} is now affected by {effect.Name}! {effect.Description}");
            effect.OnApply(target);
        }

        public static bool Has<T>(Humanoid target) where T : StatusEffect
        {
            foreach (StatusEffect effect in target.StatusEffects)
            {
                if (effect is T)
                {
                    return true;
                }
            }
            return false;
        }

        public static void Remove(Humanoid target, StatusEffect effect, bool natural)
        {
            if (!target.StatusEffects.Remove(effect))
            {
                return;
            }
            effect.OnExpire(target);
            if (natural)
            {
                Console.WriteLine($"{target.Name}'s {effect.Name} wears off.");
                effect.OnNaturalEnd(target);
            }
        }

        // Called once per combat round for each fighter.
        public static void Tick(Humanoid target)
        {
            List<StatusEffect> snapshot = new List<StatusEffect>(target.StatusEffects);
            foreach (StatusEffect effect in snapshot)
            {
                effect.OnTick(target);
                if (effect.Duration > 0)
                {
                    effect.Duration--;
                }
                if (effect.Duration == 0)
                {
                    Remove(target, effect, true);
                }
                if (target.Health <= 0)
                {
                    break;
                }
            }
        }

        // Removes everything that should not outlive a fight (Infection stays).
        public static void ClearCombatEffects(Humanoid target)
        {
            List<StatusEffect> snapshot = new List<StatusEffect>(target.StatusEffects);
            foreach (StatusEffect effect in snapshot)
            {
                if (!effect.IsPersistent)
                {
                    Remove(target, effect, false);
                }
            }
        }

        // Resting: clears wounds and weakens infection.
        public static void TreatWounds(Humanoid target)
        {
            ClearCombatEffects(target);
            List<StatusEffect> snapshot = new List<StatusEffect>(target.StatusEffects);
            foreach (StatusEffect effect in snapshot)
            {
                Infection infection = effect as Infection;
                if (infection != null)
                {
                    if (infection.Weaken())
                    {
                        Remove(target, infection, false);
                        Console.WriteLine("Your infection has finally cleared up.");
                    }
                    else
                    {
                        Console.WriteLine($"Your infection eases a little. (Severity {infection.Severity}/5)");
                    }
                }
            }
        }

        // Persistent effects (Infection) keep hurting overnight, but never kill outside of a fight.
        public static void OvernightTick(Humanoid target)
        {
            List<StatusEffect> snapshot = new List<StatusEffect>(target.StatusEffects);
            foreach (StatusEffect effect in snapshot)
            {
                if (effect.IsPersistent)
                {
                    effect.OnTick(target);
                }
            }
            if (target.Health <= 0)
            {
                target.Health = 1;
                Console.WriteLine("You barely survive the night...");
            }
        }

        public static int ModifyOutgoing(Humanoid attacker, int damage)
        {
            foreach (StatusEffect effect in attacker.StatusEffects)
            {
                damage = effect.ModifyOutgoingDamage(damage);
            }
            return damage;
        }

        public static int ModifyIncoming(Humanoid defender, int damage)
        {
            foreach (StatusEffect effect in defender.StatusEffects)
            {
                damage = effect.ModifyIncomingDamage(damage);
            }
            return damage;
        }

        // Stabbing weapons can cause bleeding / arterial bleeding, plus any effects the attacker carries.
        public static void ApplyOnHit(Humanoid attacker, Humanoid defender)
        {
            Weapons held = attacker.equippedWeapon;
            if (held != null && held.HealOnKill > 0 && defender.Health <= 0 && attacker.Health > 0)
            {
                Player wielder = attacker as Player;
                int cap = wielder != null ? wielder.maxHealth : attacker.Health + held.HealOnKill;
                attacker.Health = Math.Min(cap, attacker.Health + held.HealOnKill);
                Console.WriteLine($"{held.Name} restores {held.HealOnKill} health to {attacker.Name}.");
            }
            if (defender.Health <= 0)
            {
                return;
            }
            if (held != null)
            {
                foreach (OnHitEffect weaponHit in held.OnHitEffects)
                {
                    if (defender.Health > 0 && Dice.Chance(weaponHit.Chance))
                    {
                        Apply(defender, weaponHit.Create());
                    }
                }
            }
            Melee melee = attacker.equippedWeapon as Melee;
            if (melee != null && melee.IsStab)
            {
                if (Dice.Chance(0.05))
                {
                    Apply(defender, new ArterialBleeding());
                }
                else if (Dice.Chance(0.15))
                {
                    Apply(defender, new Bleeding());
                }
            }
            Ranged gun = attacker.equippedWeapon as Ranged;
            if (attacker is Player && gun != null && gun.LoadedAmmo != null && gun.LoadedAmmo.BleedChance > 0 && Dice.Chance(gun.LoadedAmmo.BleedChance))
            {
                Apply(defender, new Bleeding());
            }
            foreach (OnHitEffect hit in attacker.OnHitEffects)
            {
                if (defender.Health > 0 && Dice.Chance(hit.Chance))
                {
                    Apply(defender, hit.Create());
                }
            }
        }

        public static void DisplayEffects(Humanoid target)
        {
            if (target.StatusEffects.Count == 0)
            {
                Console.WriteLine($"{target.Name}: no active status effects.");
                return;
            }
            Console.WriteLine($"{target.Name}'s status effects:");
            foreach (StatusEffect effect in target.StatusEffects)
            {
                Console.WriteLine("  - " + effect.Describe());
            }
        }
    }

    // Additional effects used by weapons and perks.
    public class Stun : StatusEffect
    {
        public Stun() : this(1) { }
        public Stun(int duration) : base("Stun", "Cannot attack.", duration, false) { }
    }

    public class Cripple : StatModifierEffect
    {
        public Cripple() : base("Cripple", "A crippled leg slows you down. (reduced agility)", 5, -6, false) { }
    }

    public class Burning : DamageOverTimeEffect
    {
        public Burning() : base("Burning", "Flames eat away at you every round.", 3, 10, false) { }
    }

    public class NaniteSwarm : DamageOverTimeEffect
    {
        public NaniteSwarm() : base("Nanite Swarm", "A swarm of robotic bugs tears at you every round.", 4, 7, false) { }
    }

    public class DamageModEffect : StatusEffect
    {
        private double outgoing;
        private double incoming;
        public DamageModEffect(string name, string description, int duration, double outgoing, double incoming)
            : base(name, description, duration, false)
        {
            this.outgoing = outgoing;
            this.incoming = incoming;
        }
        public override int ModifyOutgoingDamage(int damage)
        {
            return (int)(damage * outgoing);
        }
        public override int ModifyIncomingDamage(int damage)
        {
            return (int)(damage * incoming);
        }
    }

    public class Companions : StatusEffect
    {
        private Humanoid foe;
        private int damagePerRound;
        private double incoming;
        public Companions(string name, string description, int duration, Humanoid foe, int damagePerRound, double incoming)
            : base(name, description, duration, false)
        {
            this.foe = foe;
            this.damagePerRound = damagePerRound;
            this.incoming = incoming;
        }
        public override void OnTick(Humanoid target)
        {
            if (foe != null && foe.Health > 0)
            {
                foe.Health -= damagePerRound;
                if (foe.Health < 0)
                {
                    foe.Health = 0;
                }
                Console.WriteLine($"{Name} hit {foe.Name} for {damagePerRound} damage! {foe.Name} has {foe.Health} health left.");
            }
        }
        public override int ModifyIncomingDamage(int damage)
        {
            return (int)(damage * incoming);
        }
    }
}
