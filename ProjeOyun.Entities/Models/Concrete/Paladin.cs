using ProjeOyun.Entities.Interfaces;
using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Entities.Models.Concrete
{
    public class Paladin : Character, IShieldable, IHealable, ISpellCaster
    {
        private const int HolyStrikeDamage = 32;
        private const int HolyStrikeManaCost = 20;
        private const int LightTouchHeal = 31;
        private const int LightTouchManaCost = 35;
        private const int ShieldAmount = 20;
        private const int ShieldManaCost = 25;
        private const int ManaRegenPerTurn = 15;

        private int _shieldPoints;

        public int ShieldPoints
        {
            get => _shieldPoints;
            set => _shieldPoints = Math.Max(0, value);
        }

        public int Mana => ResourceValue;

        public int MaxMana => MaxResourceValue;

        public Paladin(string name = "Paladin")
            : base(
                name: name,
                className: "Paladin",
                maxHealth: 218,
                armor: 7,
                attackPower: 20,
                resourceKey: "resource.mana",
                maxResourceValue: 100)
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

        public string ActivateShield()
        {
            if (!IsAlive)
            {
                return FormatText("log.dead_cannot_shield", Name);
            }

            if (!HasEnoughMana(ShieldManaCost))
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("action.shield"), ShieldManaCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-ShieldManaCost);
            ShieldPoints += ShieldAmount;
            return FormatText("log.shield_activated", Name, ShieldAmount, ShieldPoints);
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

            if (!HasEnoughMana(LightTouchManaCost))
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.paladin.2"), LightTouchManaCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-LightTouchManaCost);
            int healed = target.RestoreHealth(LightTouchHeal);
            return FormatText("log.healed", Name, new LocalizedKey("skill.paladin.2"), target.Name, healed);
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

            if (!HasEnoughMana(HolyStrikeManaCost))
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.paladin.1"), HolyStrikeManaCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-HolyStrikeManaCost);
            int dealt = target.TakeDamage(HolyStrikeDamage);
            string message = FormatText("log.ability_damage", Name, new LocalizedKey("skill.paladin.1"), target.Name, dealt);

            if (!target.IsAlive)
            {
                message += " " + FormatText("log.defeated", target.Name);
            }

            return message;
        }

        public override string SpecialAbility2(Character target) => Heal(this);

        public override string[] GetAbilityNames() =>
        [
            FormatImmediate("skill.paladin.1"),
            FormatImmediate("skill.paladin.2")
        ];
    }
}
