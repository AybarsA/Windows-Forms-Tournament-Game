using ProjeOyun.Entities.Interfaces;
using ProjeOyun.Entities.Models.Abstract;
using ProjeOyun.Entities.Models.Concrete;

namespace ProjeOyun.Business.Services
{
    public enum BattleLogCategory
    {
        System,
        Damage,
        Heal,
        RageOrCrit,
        SpellOrShield,
        DodgeOrMiss,
        Normal
    }

    public sealed record BattleLogEntry(
        int TurnNumber,
        string Key,
        object[] Args,
        BattleLogCategory Category)
    {
        public string Format()
        {
            string body = LanguageManager.GetText(Key, Args);
            return LanguageManager.GetText("log.turn_prefix", TurnNumber, body);
        }
    }

    public class BattleManager
    {
        public const int MoveBasicAttack = 0;

        public const int MoveSpecialAbility1 = 1;

        public const int MoveSpecialAbility2 = 2;

        public const int MoveActivateShield = 3;

        private const int AiShieldChancePercent = 35;
        private const double AiHealThreshold = 0.40;

        private readonly List<BattleLogEntry> _entries = new();
        private bool _turnStartProcessed;

        public Character Player { get; }

        public Character Enemy { get; }

        public int TurnNumber { get; private set; } = 1;

        public bool IsPlayerTurn { get; private set; } = true;

        public Character ActiveCharacter => IsPlayerTurn ? Player : Enemy;

        public bool IsBattleOver => !Player.IsAlive || !Enemy.IsAlive;

        public Character? Winner
        {
            get
            {
                if (Player.IsAlive && !Enemy.IsAlive) return Player;
                if (Enemy.IsAlive && !Player.IsAlive) return Enemy;
                return null;
            }
        }

        public IReadOnlyList<BattleLogEntry> LogEntries => _entries;

        public BattleManager(Character player, Character enemy)
        {
            ArgumentNullException.ThrowIfNull(player);
            ArgumentNullException.ThrowIfNull(enemy);

            LanguageManager.EnsureInitialized();
            Player = player;
            Enemy = enemy;

            AddEntry("log.battle_started", BattleLogCategory.System, Player.Name, Player.ClassName, Enemy.Name, Enemy.ClassName);
        }

        public string ProcessTurnStart()
        {
            if (IsBattleOver || _turnStartProcessed)
            {
                return string.Empty;
            }

            _turnStartProcessed = true;
            Character.BeginLogCapture();
            string message = ActiveCharacter.OnTurnStart();
            List<LocalizedSegment> segments = Character.EndLogCapture();

            RecordCapturedSegments(segments);

            if (IsBattleOver && Winner is not null)
            {
                AddEntry("log.battle_ended", BattleLogCategory.System, Winner.Name, Winner.ClassName);
            }

            return message;
        }

        public string ExecutePlayerMove(int moveType)
        {
            if (IsBattleOver) return LanguageManager.GetText("log.battle_already_ended");
            if (!IsPlayerTurn) return LanguageManager.GetText("log.not_player_turn");

            List<string> messages = new();
            string turnStartMsg = ProcessTurnStart();
            if (!string.IsNullOrEmpty(turnStartMsg))
            {
                messages.Add(turnStartMsg);
            }

            if (IsBattleOver)
            {
                return string.Join(" ", messages);
            }

            if (HandleStun(Player, out string stunMessage))
            {
                messages.Add(stunMessage);
                SwitchTurn();
                return string.Join(" ", messages);
            }

            if (!IsMoveValid(Player, moveType, out LocalizedSegment? errorSegment))
            {
                if (errorSegment is not null)
                {
                    AddEntry(errorSegment.Key, BattleLogCategory.Normal, errorSegment.Args);
                    messages.Add(LanguageManager.GetText(errorSegment.Key, errorSegment.Args));
                }
                return string.Join(" ", messages);
            }

            string actionMsg = ExecuteMove(Player, Enemy, moveType);
            messages.Add(actionMsg);

            if (IsBattleOver && Winner is not null)
            {
                AddEntry("log.battle_ended", BattleLogCategory.System, Winner.Name, Winner.ClassName);
                messages.Add(LanguageManager.GetText("log.battle_ended", Winner.Name, Winner.ClassName));
            }
            else
            {
                SwitchTurn();
            }

            return string.Join(" ", messages);
        }

        public string ExecuteAiMove()
        {
            if (IsBattleOver) return LanguageManager.GetText("log.battle_already_ended");
            if (IsPlayerTurn) return LanguageManager.GetText("log.not_enemy_turn");

            List<string> messages = new();
            string turnStartMsg = ProcessTurnStart();
            if (!string.IsNullOrEmpty(turnStartMsg))
            {
                messages.Add(turnStartMsg);
            }

            if (IsBattleOver)
            {
                return string.Join(" ", messages);
            }

            if (HandleStun(Enemy, out string stunMessage))
            {
                messages.Add(stunMessage);
                SwitchTurn();
                return string.Join(" ", messages);
            }

            int move = ChooseAiMove();
            string actionMsg = ExecuteMove(Enemy, Player, move);
            messages.Add(actionMsg);

            if (IsBattleOver && Winner is not null)
            {
                AddEntry("log.battle_ended", BattleLogCategory.System, Winner.Name, Winner.ClassName);
                messages.Add(LanguageManager.GetText("log.battle_ended", Winner.Name, Winner.ClassName));
            }
            else
            {
                SwitchTurn();
            }

            return string.Join(" ", messages);
        }

        private bool HandleStun(Character character, out string stunMessage)
        {
            if (character.IsStunned)
            {
                character.IsStunned = false;
                AddEntry("log.stun_skipped", BattleLogCategory.SpellOrShield, character.Name);
                stunMessage = LanguageManager.GetText("log.stun_skipped", character.Name);
                return true;
            }

            stunMessage = string.Empty;
            return false;
        }

        private int ChooseAiMove()
        {
            bool lowHealth = Enemy.Health < Enemy.MaxHealth * AiHealThreshold;
            if (lowHealth && Enemy is IHealable && IsMoveValid(Enemy, MoveSpecialAbility2, out _))
            {
                return MoveSpecialAbility2;
            }

            if (Enemy is IShieldable shieldable
                && shieldable.ShieldPoints == 0
                && IsMoveValid(Enemy, MoveActivateShield, out _)
                && Random.Shared.Next(100) < AiShieldChancePercent)
            {
                return MoveActivateShield;
            }

            List<int> candidates = [MoveBasicAttack];

            if (IsMoveValid(Enemy, MoveSpecialAbility1, out _))
            {
                candidates.Add(MoveSpecialAbility1);
            }

            bool healUnnecessary = Enemy is IHealable && Enemy.Health >= Enemy.MaxHealth * 0.85;
            bool shieldUnnecessary = Enemy is Fighter fighter && (fighter.ShieldPoints > 0 || fighter.NextAttackBonus > 0);
            if (!healUnnecessary && !shieldUnnecessary && IsMoveValid(Enemy, MoveSpecialAbility2, out _))
            {
                candidates.Add(MoveSpecialAbility2);
            }

            return candidates[Random.Shared.Next(candidates.Count)];
        }

        private static bool IsMoveValid(Character attacker, int moveType, out LocalizedSegment? error)
        {
            error = null;

            switch (moveType)
            {
                case MoveBasicAttack:
                    return true;

                case MoveSpecialAbility1:
                    return CheckAbilityResource(attacker, 1, out error);

                case MoveSpecialAbility2:
                    return CheckAbilityResource(attacker, 2, out error);

                case MoveActivateShield:
                    if (attacker is not IShieldable)
                    {
                        error = new LocalizedSegment("log.not_shieldable", [attacker.Name]);
                        return false;
                    }

                    if (attacker is Paladin && attacker.ResourceValue < 25)
                    {
                        error = new LocalizedSegment("log.not_enough_resource", [attacker.Name, new LocalizedKey("action.shield"), 25, new LocalizedKey(attacker.ResourceKey)]);
                        return false;
                    }

                    if (attacker is Fighter && attacker.ResourceValue < 30)
                    {
                        error = new LocalizedSegment("log.not_enough_resource", [attacker.Name, new LocalizedKey("action.shield"), 30, new LocalizedKey(attacker.ResourceKey)]);
                        return false;
                    }

                    return true;

                default:
                    error = new LocalizedSegment("log.invalid_move", [moveType]);
                    return false;
            }
        }

        private static bool CheckAbilityResource(Character c, int slot, out LocalizedSegment? error)
        {
            error = null;

            switch (c)
            {
                case Barbarian b when slot == 2 && b.DevastatingSwingCooldown > 0:
                    error = new LocalizedSegment("log.ability_cooldown", [new LocalizedKey("skill.barbarian.2"), b.DevastatingSwingCooldown]);
                    return false;

                case Paladin when slot == 1 && c.ResourceValue < 20:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey("skill.paladin.1"), 20, new LocalizedKey(c.ResourceKey)]);
                    return false;

                case Paladin when slot == 2 && c.ResourceValue < 35:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey("skill.paladin.2"), 35, new LocalizedKey(c.ResourceKey)]);
                    return false;

                case Fighter when slot == 1 && c.ResourceValue < 25:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey("skill.fighter.1"), 25, new LocalizedKey(c.ResourceKey)]);
                    return false;

                case Fighter when slot == 2 && c.ResourceValue < 30:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey("skill.fighter.2"), 30, new LocalizedKey(c.ResourceKey)]);
                    return false;

                case Druid when slot == 1 && c.ResourceValue < 20:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey("skill.druid.1"), 20, new LocalizedKey(c.ResourceKey)]);
                    return false;

                case Druid when slot == 2 && c.ResourceValue < 35:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey("skill.druid.2"), 35, new LocalizedKey(c.ResourceKey)]);
                    return false;

                case Ranger when slot == 1 && c.ResourceValue < 25:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey("skill.ranger.1"), 25, new LocalizedKey(c.ResourceKey)]);
                    return false;

                case Ranger when slot == 2 && c.ResourceValue < 26:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey("skill.ranger.2"), 26, new LocalizedKey(c.ResourceKey)]);
                    return false;

                case Rogue when c.ResourceValue < 23:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey(slot == 1 ? "skill.rogue.1" : "skill.rogue.2"), 23, new LocalizedKey(c.ResourceKey)]);
                    return false;

                case Wizard when slot == 1 && c.ResourceValue < 34:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey("skill.wizard.1"), 34, new LocalizedKey(c.ResourceKey)]);
                    return false;

                case Wizard when slot == 2 && c.ResourceValue < 30:
                    error = new LocalizedSegment("log.not_enough_resource", [c.Name, new LocalizedKey("skill.wizard.2"), 30, new LocalizedKey(c.ResourceKey)]);
                    return false;

                default:
                    return true;
            }
        }

        private string ExecuteMove(Character attacker, Character target, int moveType)
        {
            Character.BeginLogCapture();
            string message = moveType switch
            {
                MoveBasicAttack => attacker.BasicAttack(target),
                MoveSpecialAbility1 => attacker.SpecialAbility1(target),
                MoveSpecialAbility2 => attacker.SpecialAbility2(target),
                MoveActivateShield when attacker is IShieldable shieldable => shieldable.ActivateShield(),
                _ => throw new ArgumentOutOfRangeException(nameof(moveType), moveType, "Unsupported move type.")
            };
            List<LocalizedSegment> segments = Character.EndLogCapture();

            bool isOffensive = moveType != MoveActivateShield
                && !(moveType == MoveSpecialAbility2 && (attacker is IHealable || attacker is IShieldable));

            bool missed = segments.Any(s => s.Key == "log.ability_missed");
            if (isOffensive && !missed && target is Rogue { DodgedLastAttack: true })
            {
                segments.Add(new LocalizedSegment("log.dodge_bonus", [target.Name]));
                message += " " + LanguageManager.GetText("log.dodge_bonus", target.Name);
            }

            RecordCapturedSegments(segments);
            return message;
        }

        private void RecordCapturedSegments(List<LocalizedSegment> segments)
        {
            foreach (LocalizedSegment segment in segments)
            {
                AddEntry(segment.Key, ClassifyKey(segment.Key), segment.Args);
            }
        }

        private static BattleLogCategory ClassifyKey(string key) => key switch
        {
            "log.ability_missed" or "log.dodge_bonus" => BattleLogCategory.DodgeOrMiss,
            "log.rage_active" or "log.rage_ended" or "log.basic_attack_rage" or "log.ability_damage_rage" or "log.ability_damage_crit" => BattleLogCategory.RageOrCrit,
            "log.healed" => BattleLogCategory.Heal,
            "log.shield_activated" or "log.defensive_stance" or "log.resource_regen" or "log.stun_applied" or "log.stun_skipped" or "log.ability_spell_damage" or "log.ability_piercing_damage" => BattleLogCategory.SpellOrShield,
            "log.battle_started" or "log.battle_ended" => BattleLogCategory.System,
            "log.basic_attack" or "log.basic_attack_bonus" or "log.ability_damage" or "log.ability_damage_bonus" or "log.ability_fixed_damage" or "log.poison_tick" or "log.poison_defeated" or "log.poison_applied" or "log.defeated" => BattleLogCategory.Damage,
            _ => BattleLogCategory.Normal
        };

        private void SwitchTurn()
        {
            IsPlayerTurn = !IsPlayerTurn;
            if (IsPlayerTurn)
            {
                TurnNumber++;
            }

            _turnStartProcessed = false;
        }

        private void AddEntry(string key, BattleLogCategory category, params object[] args)
        {
            _entries.Add(new BattleLogEntry(TurnNumber, key, args, category));
        }
    }
}
