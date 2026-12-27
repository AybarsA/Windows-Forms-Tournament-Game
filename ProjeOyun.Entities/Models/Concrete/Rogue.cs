using ProjeOyun.Entities.Interfaces;
using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Entities.Models.Concrete
{
    public class Rogue : Character, IPoisonable
    {
        private const int DodgeChance = 16;
        private const int ShadowDaggerDamage = 28;
        private const int ShadowDaggerCritChance = 35;
        private const double CritMultiplier = 1.5;
        private const int ShadowDaggerEnergyCost = 23;
        private const int PoisonedBladeDamage = 20;
        private const int PoisonedBladeEnergyCost = 23;
        private const int PoisonDurationTurns = 3;
        private const int EnergyRegenPerTurn = 15;

        public bool DodgedLastAttack { get; private set; }

        public Rogue(string name = "Rogue")
            : base(
                name: name,
                className: "Rogue",
                maxHealth: 180,
                armor: 4,
                attackPower: 21,
                resourceKey: "resource.energy",
                maxResourceValue: 100)
        {
        }

        public override int TakeDamage(int amount)
        {
            DodgedLastAttack = false;

            if (amount <= 0 || !IsAlive)
            {
                return 0;
            }

            if (Random.Shared.Next(100) < DodgeChance)
            {
                DodgedLastAttack = true;
                return 0;
            }

            return base.TakeDamage(amount);
        }

        public override string OnTurnStart()
        {
            string baseMessage = base.OnTurnStart();
            if (!IsAlive)
            {
                return baseMessage;
            }

            int previousResource = ResourceValue;
            ModifyResource(EnergyRegenPerTurn);
            int restored = ResourceValue - previousResource;

            if (restored <= 0)
            {
                return baseMessage;
            }

            string resourceMessage = FormatText("log.resource_regen", Name, restored, new LocalizedKey(ResourceKey));
            return string.IsNullOrEmpty(baseMessage) ? resourceMessage : $"{baseMessage} {resourceMessage}";
        }

        public string ApplyPoison(Character target)
        {
            ArgumentNullException.ThrowIfNull(target);

            if (!target.IsAlive)
            {
                return FormatText("log.target_already_defeated", target.Name);
            }

            target.PoisonTurns = Math.Max(target.PoisonTurns, PoisonDurationTurns);
            return FormatText("log.poison_applied", target.Name, target.PoisonTurns, DefaultPoisonDamage);
        }

        public override string SpecialAbility1(Character target)
        {
            ArgumentNullException.ThrowIfNull(target);

            if (!IsAlive)
            {
                return FormatText("log.dead_cannot_use_ability", Name);
            }

            if (!target.IsAlive)
            {
                return FormatText("log.target_already_defeated", target.Name);
            }

            if (ResourceValue < ShadowDaggerEnergyCost)
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.rogue.1"), ShadowDaggerEnergyCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-ShadowDaggerEnergyCost);

            bool isCrit = Random.Shared.Next(100) < ShadowDaggerCritChance;
            int rawDamage = isCrit
                ? (int)Math.Round(ShadowDaggerDamage * CritMultiplier)
                : ShadowDaggerDamage;

            int dealt = target.TakeDamage(rawDamage);
            string key = isCrit ? "log.ability_damage_crit" : "log.ability_damage";
            string message = FormatText(key, Name, new LocalizedKey("skill.rogue.1"), target.Name, dealt);

            if (!target.IsAlive)
            {
                message += " " + FormatText("log.defeated", target.Name);
            }

            return message;
        }

        public override string SpecialAbility2(Character target)
        {
            ArgumentNullException.ThrowIfNull(target);

            if (!IsAlive)
            {
                return FormatText("log.dead_cannot_use_ability", Name);
            }

            if (!target.IsAlive)
            {
                return FormatText("log.target_already_defeated", target.Name);
            }

            if (ResourceValue < PoisonedBladeEnergyCost)
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.rogue.2"), PoisonedBladeEnergyCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-PoisonedBladeEnergyCost);
            int dealt = target.TakeDamage(PoisonedBladeDamage);
            string message = FormatText("log.ability_damage", Name, new LocalizedKey("skill.rogue.2"), target.Name, dealt);

            if (target.IsAlive)
            {
                message += " " + ApplyPoison(target);
            }
            else
            {
                message += " " + FormatText("log.defeated", target.Name);
            }

            return message;
        }

        public override string[] GetAbilityNames() =>
        [
            FormatImmediate("skill.rogue.1"),
            FormatImmediate("skill.rogue.2")
        ];
    }
}
