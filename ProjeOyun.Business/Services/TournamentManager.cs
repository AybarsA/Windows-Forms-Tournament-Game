using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun.Business.Services
{
    public enum GameMode
    {
        SingleMatch,

        Tournament
    }

    public class TournamentManager
    {
        private const int TournamentRoundCount = 3;
        private const double BetweenRoundHealRatio = 0.50;

        private readonly List<Character> _rivals = new();

        public GameMode Mode { get; private set; }

        public Character? Player { get; private set; }

        public BattleManager? ActiveBattle { get; private set; }

        public int CurrentRound { get; private set; }

        public int TotalRounds => Mode == GameMode.SingleMatch ? 1 : TournamentRoundCount;

        public bool IsFinished { get; private set; }

        public bool PlayerWon { get; private set; }

        public IReadOnlyList<Character> Rivals => _rivals;

        public BattleManager StartNewGame(CharacterType playerType, GameMode mode, string? customName = null)
        {
            Character player = CharacterFactory.Create(playerType, customName);
            return StartNewGame(player, mode);
        }

        public BattleManager StartNewGame(Character player, GameMode mode)
        {
            ArgumentNullException.ThrowIfNull(player);

            LanguageManager.EnsureInitialized();
            Player = player;
            Mode = mode;
            CurrentRound = 1;
            IsFinished = false;
            PlayerWon = false;
            _rivals.Clear();

            GenerateRivals(player.ClassName, TotalRounds);
            ActiveBattle = new BattleManager(Player, _rivals[0]);
            return ActiveBattle;
        }

        public string EvaluateAndAdvance()
        {
            if (Player is null || ActiveBattle is null)
            {
                return LanguageManager.GetText("log.tournament_no_game");
            }

            if (IsFinished)
            {
                return LanguageManager.GetText(PlayerWon ? "log.tournament_already_won" : "log.tournament_already_lost");
            }

            if (!ActiveBattle.IsBattleOver)
            {
                return LanguageManager.GetText("log.tournament_in_progress");
            }

            if (!Player.IsAlive)
            {
                IsFinished = true;
                PlayerWon = false;
                return LanguageManager.GetText("log.tournament_eliminated", Player.Name, CurrentRound);
            }

            if (CurrentRound >= TotalRounds)
            {
                IsFinished = true;
                PlayerWon = true;
                return Mode == GameMode.SingleMatch
                    ? LanguageManager.GetText("log.tournament_won_single", Player.Name)
                    : LanguageManager.GetText("log.tournament_champion", Player.Name);
            }

            int healAmount = (int)Math.Round(Player.MaxHealth * BetweenRoundHealRatio);
            int restored = Player.RestoreHealth(healAmount);
            Player.PoisonTurns = 0;
            Player.IsStunned = false;

            int wonRound = CurrentRound;
            CurrentRound++;
            Character nextRival = _rivals[CurrentRound - 1];
            ActiveBattle = new BattleManager(Player, nextRival);

            return LanguageManager.GetText(
                "log.tournament_round_advance",
                Player.Name,
                wonRound,
                restored,
                CurrentRound,
                nextRival.Name,
                nextRival.ClassName);
        }

        private void GenerateRivals(string playerClassName, int count)
        {
            List<CharacterType> pool = Enum.GetValues<CharacterType>()
                .Where(t => !string.Equals(t.ToString(), playerClassName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (pool.Count < count)
            {
                pool = Enum.GetValues<CharacterType>().ToList();
            }

            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }

            for (int i = 0; i < count; i++)
            {
                CharacterType rivalType = pool[i];
                _rivals.Add(CharacterFactory.Create(rivalType, rivalType.ToString()));
            }
        }
    }
}
