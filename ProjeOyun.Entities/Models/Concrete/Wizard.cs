using ProjeOyun.Entities.Interfaces;
using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Entities.Models.Concrete
{
    public class Wizard : Character, ISpellCaster
    {
        private const int FireballDamage = 38;
        private const int FireballManaCost = 34;
        private const int FrostLanceDamage = 27;
        private const int FrostLanceManaCost = 30;
        private const int FrostLanceStunChance = 15;
        private const int ManaRegenPerTurn = 16;

        public int Mana => ResourceValue;

        public int MaxMana => MaxResourceValue;

        public Wizard(string name = "Wizard")
            : base(
                name: name,
                className: "Wizard",
                maxHealth: 166,
                armor: 3,
                attackPower: 17,
                resourceKey: "resource.mana",
                maxResourceValue: 150)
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

            if (!HasEnoughMana(FireballManaCost))
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.wizard.1"), FireballManaCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-FireballManaCost);
            int dealt = target.TakeArmorPiercingDamage(FireballDamage);
            string message = FormatText("log.ability_spell_damage", Name, new LocalizedKey("skill.wizard.1"), target.Name, dealt);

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

            if (!HasEnoughMana(FrostLanceManaCost))
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.wizard.2"), FrostLanceManaCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-FrostLanceManaCost);
            int dealt = target.TakeArmorPiercingDamage(FrostLanceDamage);
            string message = FormatText("log.ability_piercing_damage", Name, new LocalizedKey("skill.wizard.2"), target.Name, dealt);

            if (target.IsAlive)
            {
                if (Random.Shared.Next(100) < FrostLanceStunChance)
                {
                    target.IsStunned = true;
                    message += " " + FormatText("log.stun_applied", target.Name);
                }
            }
            else
            {
                message += " " + FormatText("log.defeated", target.Name);
            }

            return message;
        }

        public override string[] GetAbilityNames() =>
        [
            FormatImmediate("skill.wizard.1"),
            FormatImmediate("skill.wizard.2")
        ];
    }
}
