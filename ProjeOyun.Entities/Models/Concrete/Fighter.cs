using ProjeOyun.Entities.Interfaces;
using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Entities.Models.Concrete
{
    public class Fighter : Character, IShieldable
    {
        private const int TwinBladeDamage = 34;
        private const int TwinBladeStaminaCost = 25;
        private const int DefenseStanceShield = 20;
        private const int DefenseStanceBonusDamage = 8;
        private const int DefenseStanceStaminaCost = 30;
        private const int StaminaRegenPerTurn = 15;

        private int _shieldPoints;
        private int _nextAttackBonus;

        public int ShieldPoints
        {
            get => _shieldPoints;
            set => _shieldPoints = Math.Max(0, value);
        }

        public int NextAttackBonus => _nextAttackBonus;

        public Fighter(string name = "Fighter")
            : base(
                name: name,
                className: "Fighter",
                maxHealth: 210,
                armor: 7,
                attackPower: 21,
                resourceKey: "resource.stamina",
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
            ModifyResource(StaminaRegenPerTurn);
            int restored = ResourceValue - previousResource;

            if (restored <= 0)
            {
                return baseMessage;
            }

            string resourceMessage = FormatText("log.resource_regen", Name, restored, new LocalizedKey(ResourceKey));
            return string.IsNullOrEmpty(baseMessage) ? resourceMessage : $"{baseMessage} {resourceMessage}";
        }

        public string ActivateShield()
        {
            if (!IsAlive)
            {
                return FormatText("log.dead_cannot_shield", Name);
            }

            if (ResourceValue < DefenseStanceStaminaCost)
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.fighter.2"), DefenseStanceStaminaCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-DefenseStanceStaminaCost);
            ShieldPoints += DefenseStanceShield;
            _nextAttackBonus = DefenseStanceBonusDamage;

            return FormatText("log.defensive_stance", Name, DefenseStanceShield, DefenseStanceBonusDamage);
        }

        public override string BasicAttack(Character target)
        {
            ArgumentNullException.ThrowIfNull(target);

            if (!IsAlive)
            {
                return FormatText("log.dead_cannot_attack", Name);
            }

            if (!target.IsAlive)
            {
                return FormatText("log.target_already_defeated", target.Name);
            }

            int bonus = ConsumeBonus();
            int dealt = target.TakeDamage(AttackPower + bonus);
            string message = bonus > 0
                ? FormatText("log.basic_attack_bonus", Name, target.Name, dealt, bonus)
                : FormatText("log.basic_attack", Name, target.Name, dealt);

            if (!target.IsAlive)
            {
                message += " " + FormatText("log.defeated", target.Name);
            }

            return message;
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

            if (ResourceValue < TwinBladeStaminaCost)
            {
                return FormatText("log.not_enough_resource", Name, new LocalizedKey("skill.fighter.1"), TwinBladeStaminaCost, new LocalizedKey(ResourceKey));
            }

            ModifyResource(-TwinBladeStaminaCost);
            int bonus = ConsumeBonus();
            int dealt = target.TakeDamage(TwinBladeDamage + bonus);
            string message = bonus > 0
                ? FormatText("log.ability_damage_bonus", Name, new LocalizedKey("skill.fighter.1"), target.Name, dealt, bonus)
                : FormatText("log.ability_damage", Name, new LocalizedKey("skill.fighter.1"), target.Name, dealt);

            if (!target.IsAlive)
            {
                message += " " + FormatText("log.defeated", target.Name);
            }

            return message;
        }

        public override string SpecialAbility2(Character target) => ActivateShield();

        public override string[] GetAbilityNames() =>
        [
            FormatImmediate("skill.fighter.1"),
            FormatImmediate("skill.fighter.2")
        ];

        private int ConsumeBonus()
        {
            int bonus = _nextAttackBonus;
            _nextAttackBonus = 0;
            return bonus;
        }
    }
}
