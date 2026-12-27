using ProjeOyun.Entities.Interfaces;
using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Entities.Models.Concrete
{
    public class Druid : Character, ISpellCaster, IHealable
    {
        private const int NatureClawDamage = 33;
        private const int NatureClawManaCost = 20;
        private const int LifeSpringHeal = 35;
        private const int LifeSpringManaCost = 35;
        private const int ManaRegenPerTurn = 15;

        public int Mana => ResourceValue;

        public int MaxMana => MaxResourceValue;

        public Druid(string name = "Druid")
            : base(
                name: name,
                className: "Druid",
                maxHealth: 218,
                armor: 2,
                attackPower: 20,
                resourceKey: "resource.mana",
                maxResourceValue: 120)
        {
        }

        public bool HasEnoughMana(int cost) => Mana >= cost;

        public void RestoreMana(int amount)
        {
            if (amount > 0)
            {
                ModifyResource(amount);
            }
        }

        public override string OnTurnStart()
        {
            string baseMessage = base.OnTurnStart();
            if (!IsAlive)
            {
                return baseMessage;
            }

            int previousMana = Mana;
            RestoreMana(ManaRegenPerTurn);
            int restored = Mana - previousMana;

            if (restored <= 0)
            {
                return baseMessage;
            }

            string manaMessage = FormatText("log.resource_regen", Name, restored, new LocalizedKey(ResourceKey));
            return string.IsNullOrEmpty(baseMessage) ? manaMessage : $"{baseMessage} {manaMessage}";
        }

        public string Heal(Character target)
        {
            ArgumentNullException.ThrowIfNull(target);

            if (!IsAlive)
            {
                return FormatText("log.dead_cannot_heal", Name);
            }

            if (!target.IsAlive)
            {
                return FormatText("log.target_already_defeated", target.Name);
            }

            if (!HasEnoughMana(LifeSpringManaCost))
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.druid.2"), LifeSpringManaCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-LifeSpringManaCost);
            int healed = target.RestoreHealth(LifeSpringHeal);
            return FormatText("log.healed", Name, new LocalizedKey("skill.druid.2"), target.Name, healed);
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

            if (!HasEnoughMana(NatureClawManaCost))
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.druid.1"), NatureClawManaCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-NatureClawManaCost);
            int dealt = target.TakeDamage(NatureClawDamage);
            string message = FormatText("log.ability_damage", Name, new LocalizedKey("skill.druid.1"), target.Name, dealt);

            if (!target.IsAlive)
            {
                message += " " + FormatText("log.defeated", target.Name);
            }

            return message;
        }

        public override string SpecialAbility2(Character target) => Heal(this);

        public override string[] GetAbilityNames() =>
        [
            FormatImmediate("skill.druid.1"),
            FormatImmediate("skill.druid.2")
        ];
    }
}
