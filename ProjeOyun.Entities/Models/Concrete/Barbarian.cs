using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Entities.Models.Concrete
{
    public class Barbarian : Character
    {
        private const int RagePerHit = 25;
        private const int RageBurstDuration = 2;
        private const double RageBurstMultiplier = 1.5;
        private const int AxeStrikeDamage = 25;
        private const int DevastatingSwingDamage = 32;

        private int _rageBurstTurnsLeft;
        private bool _rageJustActivated;
        private int _devastatingSwingCooldown;

        public bool IsRageBurstActive => _rageBurstTurnsLeft > 0;

        public int RageBurstTurnsLeft => _rageBurstTurnsLeft;

        public int DevastatingSwingCooldown => _devastatingSwingCooldown;

        public Barbarian(string name = "Barbarian")
            : base(
                name: name,
                className: "Barbarian",
                maxHealth: 218,
                armor: 5,
                attackPower: 21,
                resourceKey: "resource.rage",
                maxResourceValue: 100,
                initialResource: 0)
        {
        }

        public override int TakeDamage(int amount)
        {
            int damageTaken = base.TakeDamage(amount);

            if (IsAlive && damageTaken > 0 && !IsRageBurstActive)
            {
                ModifyResource(RagePerHit);

                if (ResourceValue >= MaxResourceValue)
                {
                    _rageBurstTurnsLeft = RageBurstDuration;
                    _rageJustActivated = true;
                }
            }

            return damageTaken;
        }

        public override string OnTurnStart()
        {
            string baseMessage = base.OnTurnStart();
            if (!IsAlive)
            {
                return baseMessage;
            }

            List<string> messages = new();
            if (!string.IsNullOrEmpty(baseMessage))
            {
                messages.Add(baseMessage);
            }

            if (_devastatingSwingCooldown > 0)
            {
                _devastatingSwingCooldown--;
            }

            if (_rageBurstTurnsLeft > 0)
            {
                if (_rageJustActivated)
                {
                    _rageJustActivated = false;
                    messages.Add(FormatText("log.rage_active", Name, _rageBurstTurnsLeft));
                }
                else
                {
                    _rageBurstTurnsLeft--;
                    if (_rageBurstTurnsLeft == 0)
                    {
                        ModifyResource(-MaxResourceValue);
                        messages.Add(FormatText("log.rage_ended", Name));
                    }
                    else
                    {
                        messages.Add(FormatText("log.rage_active", Name, _rageBurstTurnsLeft));
                    }
                }
            }

            return string.Join(" ", messages);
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

            int rawDamage = CalculateDamage(AttackPower);
            int dealt = target.TakeDamage(rawDamage);
            string key = IsRageBurstActive ? "log.basic_attack_rage" : "log.basic_attack";
            string message = FormatText(key, Name, target.Name, dealt);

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

            int rawDamage = CalculateDamage(AxeStrikeDamage);
            int dealt = target.TakeDamage(rawDamage);
            string key = IsRageBurstActive ? "log.ability_damage_rage" : "log.ability_damage";
            string message = FormatText(key, Name, new LocalizedKey("skill.barbarian.1"), target.Name, dealt);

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

            if (_devastatingSwingCooldown > 0)
            {
                return FormatText("log.ability_cooldown", new LocalizedKey("skill.barbarian.2"), _devastatingSwingCooldown);
            }

            _devastatingSwingCooldown = 2;

            int rawDamage = CalculateDamage(DevastatingSwingDamage);
            int dealt = target.TakeDamage(rawDamage);
            string key = IsRageBurstActive ? "log.ability_damage_rage" : "log.ability_damage";
            string message = FormatText(key, Name, new LocalizedKey("skill.barbarian.2"), target.Name, dealt);

            if (!target.IsAlive)
            {
                message += " " + FormatText("log.defeated", target.Name);
            }

            return message;
        }

        public override string[] GetAbilityNames() =>
        [
            FormatImmediate("skill.barbarian.1"),
            FormatImmediate("skill.barbarian.2")
        ];

        private int CalculateDamage(int baseDamage)
        {
            return IsRageBurstActive
                ? (int)Math.Round(baseDamage * RageBurstMultiplier)
                : baseDamage;
        }
    }
}
