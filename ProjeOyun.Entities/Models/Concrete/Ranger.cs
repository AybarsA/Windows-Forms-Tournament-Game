using ProjeOyun.Entities.Interfaces;
using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Entities.Models.Concrete
{
    public class Ranger : Character, IPoisonable
    {
        private const int SharpArrowDamage = 39;
        private const int SharpArrowFocusCost = 25;
        private const int SharpArrowMissChance = 5;
        private const int PoisonArrowDamage = 22;
        private const int PoisonArrowFocusCost = 26;
        private const int PoisonDurationTurns = 3;
        private const int FocusRegenPerTurn = 15;

        public Ranger(string name = "Ranger")
            : base(
                name: name,
                className: "Ranger",
                maxHealth: 184,
                armor: 5,
                attackPower: 21,
                resourceKey: "resource.focus",
                maxResourceValue: 100)
        {
        }

        public override string OnTurnStart()
        {
            string baseMessage = base.OnTurnStart();
            if (!IsAlive)
            {
                return baseMessage;
            }

            int previousResource = ResourceValue;
            ModifyResource(FocusRegenPerTurn);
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

            if (ResourceValue < SharpArrowFocusCost)
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.ranger.1"), SharpArrowFocusCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-SharpArrowFocusCost);

            if (Random.Shared.Next(100) < SharpArrowMissChance)
            {
                return FormatText("log.ability_missed", Name, new LocalizedKey("skill.ranger.1"));
            }

            int dealt = target.TakeDamage(SharpArrowDamage);
            string message = FormatText("log.ability_fixed_damage", Name, new LocalizedKey("skill.ranger.1"), target.Name, dealt);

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

            if (ResourceValue < PoisonArrowFocusCost)
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.ranger.2"), PoisonArrowFocusCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-PoisonArrowFocusCost);
            int dealt = target.TakeDamage(PoisonArrowDamage);
            string message = FormatText("log.ability_damage", Name, new LocalizedKey("skill.ranger.2"), target.Name, dealt);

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
            FormatImmediate("skill.ranger.1"),
            FormatImmediate("skill.ranger.2")
        ];
    }
}
