using System.ComponentModel;
using System.Drawing.Drawing2D;
using ProjeOyun.Business.Services;
using ProjeOyun.Entities.Interfaces;
using ProjeOyun.Entities.Models.Abstract;
using ProjeOyun.Entities.Models.Concrete;

namespace ProjeOyun
{
    public partial class ArenaForm : Form
    {
        private static readonly int[] ShakeOffsets = [8, -8, 6, -6, 4, -4, 2, -2, 0];

        private readonly CharacterType _playerType;
        private readonly CharacterType _rivalType;
        private readonly string? _playerName;
        private readonly TournamentManager? _tournamentManager;
        private readonly List<IReadOnlyList<BattleLogEntry>> _roundLogSnapshots = new();
        private BattleManager _battle;
        private int _lastLogIndex;
        private bool _awaitingNextRound;
        private int _finishedRoundNumber;
        private string _resultDetailKey = string.Empty;
        private object[] _resultDetailArgs = [];

        private readonly System.Windows.Forms.Timer _aiTimer;
        private readonly System.Windows.Forms.Timer _stunTimer;
        private readonly System.Windows.Forms.Timer _shakeTimer;
        private int _shakeStep;
        private bool _shakePlayer;
        private bool _shakeEnemy;

        private Label _lblTurnInfo = null!;
        private Label _lblModeBadge = null!;
        private HeraldicToggleButton _btnLanguageToggle = null!;

        private Panel _playerWrap = null!;
        private Panel _enemyWrap = null!;
        private FighterCardPanel _playerCard = null!;
        private FighterCardPanel _enemyCard = null!;

        private Label _lblActionsTitle = null!;
        private Label _lblLogTitle = null!;
        private ActionButton _btnBasicAttack = null!;
        private ActionButton _btnAbility1 = null!;
        private ActionButton _btnAbility2 = null!;
        private ActionButton _btnShield = null!;
        private RichTextBox _rtbLog = null!;

        private Panel _resultOverlay = null!;
        private Label _lblResultTitle = null!;
        private Label _lblResultDetail = null!;
        private SealActionButton _btnNextRival = null!;
        private SealActionButton _btnPlayAgain = null!;
        private SealActionButton _btnBackSelect = null!;

        public ArenaForm(
            BattleManager battleManager,
            TournamentManager? tournamentManager,
            CharacterType playerType,
            CharacterType rivalType,
            string? playerName)
        {
            ArgumentNullException.ThrowIfNull(battleManager);

            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

            _battle = battleManager;
            _tournamentManager = tournamentManager;
            _playerType = playerType;
            _rivalType = rivalType;
            _playerName = playerName;

            _aiTimer = new System.Windows.Forms.Timer { Interval = 700 };
            _aiTimer.Tick += AiTimer_Tick;

            _stunTimer = new System.Windows.Forms.Timer { Interval = 700 };
            _stunTimer.Tick += StunTimer_Tick;

            _shakeTimer = new System.Windows.Forms.Timer { Interval = 25 };
            _shakeTimer.Tick += ShakeTimer_Tick;

            BuildLayout();
            BindBattle(isFreshStart: true);
            LanguageManager.LanguageChanged += OnLanguageChanged;
        }

        private int S(int px) => (int)Math.Round(px * (DeviceDpi / 96F));

        private void OnLanguageChanged()
        {
            if (IsDisposed) return;
            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            Text = LanguageManager.GetText("ui.arena_window");
            _lblActionsTitle.Text = LanguageManager.GetText("ui.actions_title");
            _lblLogTitle.Text = LanguageManager.GetText("ui.log_title");
            _btnNextRival.Text = LanguageManager.GetText("ui.btn_next_enemy");
            _btnPlayAgain.Text = LanguageManager.GetText("ui.btn_play_again");
            _btnBackSelect.Text = LanguageManager.GetText("ui.btn_back_select");

            _btnLanguageToggle.Text = LanguageManager.CurrentLanguage == LanguageManager.Turkish
                ? "[TR] | EN"
                : "TR | [EN]";

            RefreshUI();
            RebuildColoredLog();

            if (_resultOverlay.Visible)
            {
                RefreshResultOverlayText();
            }
        }

        private void BuildLayout()
        {
            TableLayoutPanel root = new()
            {
                Dock = DockStyle.Fill,
                BackColor = MedievalTheme.ObsidianBg,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(S(24), S(14), S(24), S(18))
            };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 63));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 37));

            root.Controls.Add(BuildHeader(), 0, 0);
            root.Controls.Add(BuildArenaArea(), 0, 1);
            root.Controls.Add(BuildBottomArea(), 0, 2);

            Controls.Add(root);

            BuildResultOverlay();
            Controls.Add(_resultOverlay);
            _resultOverlay.BringToFront();
        }

        private Control BuildHeader()
        {
            TableLayoutPanel wrapper = new()
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 0, 0, S(4))
            };
            wrapper.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            wrapper.RowStyles.Add(new RowStyle(SizeType.Absolute, S(16)));

            TableLayoutPanel topRow = new()
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 0, 0, S(4))
            };
            topRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(132)));
            topRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            topRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(132)));

            TableLayoutPanel centerStack = new()
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            centerStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            centerStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _lblTurnInfo = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = MedievalTheme.HeadingFont(18.5F, FontStyle.Bold),
                ForeColor = MedievalTheme.AntiqueGold,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, S(3))
            };

            _lblModeBadge = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = MedievalTheme.BodyFont(9.8F, FontStyle.Italic),
                ForeColor = MedievalTheme.StoneMuted,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, S(1), 0, S(2))
            };

            centerStack.Controls.Add(_lblTurnInfo, 0, 0);
            centerStack.Controls.Add(_lblModeBadge, 0, 1);

            Panel toggleWrap = new() { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            _btnLanguageToggle = new HeraldicToggleButton
            {
                Size = new Size(S(118), S(36)),
                Font = MedievalTheme.HeadingFont(8.8F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            _btnLanguageToggle.Click += (_, _) => LanguageManager.ToggleLanguage();
            toggleWrap.Controls.Add(_btnLanguageToggle);
            toggleWrap.Resize += (_, _) =>
            {
                _btnLanguageToggle.Location = new Point(
                    Math.Max(0, toggleWrap.ClientSize.Width - _btnLanguageToggle.Width),
                    S(4));
            };

            topRow.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent }, 0, 0);
            topRow.Controls.Add(centerStack, 1, 0);
            topRow.Controls.Add(toggleWrap, 2, 0);

            MedievalTheme.TaperedDividerControl divider = new() { Dock = DockStyle.Fill };

            wrapper.Controls.Add(topRow, 0, 0);
            wrapper.Controls.Add(divider, 0, 1);
            return wrapper;
        }

        private Control BuildArenaArea()
        {
            TableLayoutPanel arena = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, S(8), 0, S(12))
            };
            arena.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            arena.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8));
            arena.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));

            _playerWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(S(10), S(4), S(10), S(4)) };
            _playerCard = new FighterCardPanel(isPlayer: true);
            _playerWrap.Controls.Add(_playerCard);
            _playerWrap.Resize += (_, _) => PositionFighterCard(_playerWrap, _playerCard, 0);

            MedievalTheme.VsCrestControl vsCrest = new() { Dock = DockStyle.Fill };

            _enemyWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(S(10), S(4), S(10), S(4)) };
            _enemyCard = new FighterCardPanel(isPlayer: false);
            _enemyWrap.Controls.Add(_enemyCard);
            _enemyWrap.Resize += (_, _) => PositionFighterCard(_enemyWrap, _enemyCard, 0);

            arena.Controls.Add(_playerWrap, 0, 0);
            arena.Controls.Add(vsCrest, 1, 0);
            arena.Controls.Add(_enemyWrap, 2, 0);
            return arena;
        }

        private static void PositionFighterCard(Panel wrap, FighterCardPanel card, int offsetX)
        {
            int w = Math.Max(200, wrap.ClientSize.Width - 20);
            int h = Math.Max(180, wrap.ClientSize.Height - 8);
            card.Bounds = new Rectangle(10 + offsetX, 4, w, h);
        }

        private Control BuildBottomArea()
        {
            TableLayoutPanel bottom = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty
            };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));

            TableLayoutPanel actionsWrap = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 0, S(12), 0),
                Margin = Padding.Empty
            };
            actionsWrap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            actionsWrap.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _lblActionsTitle = CreateSectionHeader();

            AntiqueFramePanel actionsCard = new()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(S(14)),
                FillColor = MedievalTheme.LeatherCard,
                ActiveFrame = false,
                DrawCornerDiamonds = true
            };

            TableLayoutPanel buttonGrid = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            buttonGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttonGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            buttonGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            buttonGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            _btnBasicAttack = new ActionButton
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(S(5)),
                BaseFill = Color.FromArgb(62, 42, 26),
                HoverFill = Color.FromArgb(84, 58, 34),
                BorderColor = MedievalTheme.AntiqueGold
            };
            _btnBasicAttack.Click += (_, _) => TriggerPlayerMove(BattleManager.MoveBasicAttack);

            _btnAbility1 = new ActionButton
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(S(5)),
                BaseFill = MedievalTheme.CrimsonWax,
                HoverFill = MedievalTheme.CrimsonHover,
                BorderColor = MedievalTheme.AntiqueGold
            };
            _btnAbility1.Click += (_, _) => TriggerPlayerMove(BattleManager.MoveSpecialAbility1);

            _btnAbility2 = new ActionButton
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(S(5)),
                BaseFill = Color.FromArgb(62, 34, 48),
                HoverFill = Color.FromArgb(84, 46, 62),
                BorderColor = MedievalTheme.AntiqueGold
            };
            _btnAbility2.Click += (_, _) => TriggerPlayerMove(BattleManager.MoveSpecialAbility2);

            _btnShield = new ActionButton
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(S(5)),
                BaseFill = Color.FromArgb(30, 52, 74),
                HoverFill = Color.FromArgb(42, 72, 102),
                BorderColor = MedievalTheme.AntiqueGold
            };
            _btnShield.Click += (_, _) => TriggerPlayerMove(BattleManager.MoveActivateShield);

            buttonGrid.Controls.Add(_btnBasicAttack, 0, 0);
            buttonGrid.Controls.Add(_btnAbility1, 1, 0);
            buttonGrid.Controls.Add(_btnAbility2, 0, 1);
            buttonGrid.Controls.Add(_btnShield, 1, 1);

            actionsCard.Controls.Add(buttonGrid);
            actionsWrap.Controls.Add(_lblActionsTitle, 0, 0);
            actionsWrap.Controls.Add(actionsCard, 0, 1);

            TableLayoutPanel logWrap = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(S(6), 0, 0, 0),
                Margin = Padding.Empty
            };
            logWrap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            logWrap.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _lblLogTitle = CreateSectionHeader();

            AntiqueFramePanel logCard = new()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(S(14), S(10), S(14), S(12)),
                FillColor = MedievalTheme.ParchmentWell,
                ActiveFrame = true,
                DrawCornerDiamonds = true
            };

            TableLayoutPanel logInner = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            logInner.RowStyles.Add(new RowStyle(SizeType.Absolute, S(12)));
            logInner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            MedievalTheme.TaperedDividerControl logDivider = new() { Dock = DockStyle.Fill };

            _rtbLog = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = MedievalTheme.ParchmentWell,
                ForeColor = MedievalTheme.LogDefault,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                Font = MedievalTheme.BodyFont(9.4F, FontStyle.Regular),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                DetectUrls = false,
                TabStop = false
            };

            logInner.Controls.Add(logDivider, 0, 0);
            logInner.Controls.Add(_rtbLog, 0, 1);
            logCard.Controls.Add(logInner);
            logWrap.Controls.Add(_lblLogTitle, 0, 0);
            logWrap.Controls.Add(logCard, 0, 1);

            bottom.Controls.Add(actionsWrap, 0, 0);
            bottom.Controls.Add(logWrap, 1, 0);
            return bottom;
        }

        private void BuildResultOverlay()
        {
            _resultOverlay = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 15, 12),
                Visible = false
            };

            AntiqueFramePanel card = new()
            {
                Size = new Size(S(600), S(326)),
                Padding = new Padding(S(24), S(18), S(24), S(18)),
                FillColor = MedievalTheme.LeatherCard,
                ActiveFrame = true,
                DrawGlow = true,
                DrawCornerDiamonds = true
            };

            TableLayoutPanel stack = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent
            };
            stack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, S(18)));
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, S(68)));

            _lblResultTitle = new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = MedievalTheme.HeadingFont(24F, FontStyle.Bold),
                ForeColor = MedievalTheme.AntiqueGold,
                TextAlign = ContentAlignment.BottomCenter,
                Padding = new Padding(0, S(8), 0, S(4))
            };

            MedievalTheme.TaperedDividerControl divider = new() { Dock = DockStyle.Fill };

            _lblResultDetail = new Label
            {
                Dock = DockStyle.Fill,
                Font = MedievalTheme.BodyFont(10.6F, FontStyle.Regular),
                ForeColor = MedievalTheme.IvoryText,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(S(16), S(6), S(16), S(6))
            };

            FlowLayoutPanel buttons = new()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, S(8), 0, 0)
            };

            _btnNextRival = new SealActionButton { Size = new Size(S(220), S(48)), Margin = new Padding(S(8), 0, S(8), 0), IsCrimson = true };
            _btnNextRival.Click += (_, _) => AdvanceToNextRival();

            _btnPlayAgain = new SealActionButton { Size = new Size(S(190), S(48)), Margin = new Padding(S(8), 0, S(8), 0), IsCrimson = true };
            _btnPlayAgain.Click += (_, _) => PlayAgain();

            _btnBackSelect = new SealActionButton { Size = new Size(S(240), S(48)), Margin = new Padding(S(8), 0, S(8), 0), IsCrimson = false };
            _btnBackSelect.Click += (_, _) => Close();

            buttons.Controls.Add(_btnNextRival);
            buttons.Controls.Add(_btnPlayAgain);
            buttons.Controls.Add(_btnBackSelect);

            void CenterButtons()
            {
                int totalWidth = buttons.Controls.Cast<Control>()
                    .Where(c => c.Visible)
                    .Sum(c => c.Width + c.Margin.Horizontal);
                int left = Math.Max(4, (buttons.ClientSize.Width - totalWidth) / 2);
                buttons.Padding = new Padding(left, S(8), 0, 0);
            }

            stack.Controls.Add(_lblResultTitle, 0, 0);
            stack.Controls.Add(divider, 0, 1);
            stack.Controls.Add(_lblResultDetail, 0, 2);
            stack.Controls.Add(buttons, 0, 3);
            card.Controls.Add(stack);
            _resultOverlay.Controls.Add(card);

            void CenterCard()
            {
                card.Location = new Point(
                    (_resultOverlay.ClientSize.Width - card.Width) / 2,
                    (_resultOverlay.ClientSize.Height - card.Height) / 2);
                CenterButtons();
            }

            _resultOverlay.Resize += (_, _) => CenterCard();
            _resultOverlay.VisibleChanged += (_, _) => { if (_resultOverlay.Visible) CenterCard(); };
        }

        private Label CreateSectionHeader() => new()
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Font = MedievalTheme.HeadingFont(9.4F, FontStyle.Bold),
            ForeColor = MedievalTheme.AntiqueGold,
            TextAlign = ContentAlignment.BottomLeft,
            Padding = new Padding(S(2), S(2), 0, S(4)),
            Margin = Padding.Empty
        };

        private void BindBattle(bool isFreshStart)
        {
            _aiTimer.Stop();
            _stunTimer.Stop();
            _resultOverlay.Visible = false;
            _awaitingNextRound = false;

            if (isFreshStart)
            {
                _roundLogSnapshots.Clear();
                _rtbLog.Clear();
            }
            else
            {
                AppendColoredLine("════════════════════════════════════", MedievalTheme.BronzeDark);
            }

            _lastLogIndex = 0;

            CharacterType playerVisual = ParseType(_battle.Player.ClassName, _playerType);
            CharacterType enemyVisual = ParseType(_battle.Enemy.ClassName, _rivalType);

            _playerCard.SetVisual(CharacterVisualData.Get(playerVisual));
            _enemyCard.SetVisual(CharacterVisualData.Get(enemyVisual));
            _btnShield.Visible = _battle.Player is IShieldable;

            PositionFighterCard(_playerWrap, _playerCard, 0);
            PositionFighterCard(_enemyWrap, _enemyCard, 0);

            ApplyLanguage();
            PreparePlayerTurnStart();
        }

        private void PreparePlayerTurnStart()
        {
            if (_battle.IsBattleOver)
            {
                HandleMatchEnd();
                return;
            }

            if (!_battle.IsPlayerTurn)
            {
                RefreshUI();
                _aiTimer.Start();
                return;
            }

            int prevHp = _battle.Player.Health;
            _battle.ProcessTurnStart();
            FlushNewLogEntries();

            if (_battle.Player.Health < prevHp)
            {
                TriggerShake(player: true, enemy: false);
            }

            RefreshUI();

            if (_battle.IsBattleOver)
            {
                HandleMatchEnd();
                return;
            }

            if (_battle.Player.IsStunned)
            {
                DisableAllActionButtons();
                _lblTurnInfo.Text = LanguageManager.GetText("ui.turn_stunned", _battle.TurnNumber);
                _lblTurnInfo.ForeColor = MedievalTheme.LogSpellShield;
                _stunTimer.Start();
            }
        }

        private void TriggerPlayerMove(int moveType)
        {
            if (_battle.IsBattleOver || !_battle.IsPlayerTurn || _aiTimer.Enabled || _stunTimer.Enabled)
            {
                return;
            }

            int prevPlayerHp = _battle.Player.Health;
            int prevEnemyHp = _battle.Enemy.Health;

            _battle.ExecutePlayerMove(moveType);
            FlushNewLogEntries();

            TriggerShake(_battle.Player.Health < prevPlayerHp, _battle.Enemy.Health < prevEnemyHp);
            RefreshUI();

            if (_battle.IsBattleOver)
            {
                HandleMatchEnd();
                return;
            }

            if (!_battle.IsPlayerTurn)
            {
                _aiTimer.Start();
            }
        }

        private void StunTimer_Tick(object? sender, EventArgs e)
        {
            _stunTimer.Stop();
            if (_battle.IsBattleOver || !_battle.IsPlayerTurn) return;

            _battle.ExecutePlayerMove(BattleManager.MoveBasicAttack);
            FlushNewLogEntries();
            RefreshUI();

            if (_battle.IsBattleOver)
            {
                HandleMatchEnd();
                return;
            }

            if (!_battle.IsPlayerTurn)
            {
                _aiTimer.Start();
            }
        }

        private void AiTimer_Tick(object? sender, EventArgs e)
        {
            _aiTimer.Stop();
            if (_battle.IsBattleOver || _battle.IsPlayerTurn) return;

            int prevPlayerHp = _battle.Player.Health;
            int prevEnemyHp = _battle.Enemy.Health;

            _battle.ExecuteAiMove();
            FlushNewLogEntries();

            TriggerShake(_battle.Player.Health < prevPlayerHp, _battle.Enemy.Health < prevEnemyHp);
            RefreshUI();

            if (_battle.IsBattleOver)
            {
                HandleMatchEnd();
                return;
            }

            PreparePlayerTurnStart();
        }

        private void HandleMatchEnd()
        {
            _aiTimer.Stop();
            _stunTimer.Stop();
            DisableAllActionButtons();

            _lblTurnInfo.Text = LanguageManager.GetText("ui.battle_over");
            _lblTurnInfo.ForeColor = MedievalTheme.AntiqueGold;

            if (_tournamentManager is not null && _tournamentManager.Mode == GameMode.Tournament)
            {
                _finishedRoundNumber = _tournamentManager.CurrentRound;
                int beforeHealHp = _tournamentManager.Player?.Health ?? 0;
                _tournamentManager.EvaluateAndAdvance();

                if (!_tournamentManager.IsFinished && _tournamentManager.ActiveBattle is not null)
                {
                    int restored = (_tournamentManager.Player?.Health ?? beforeHealHp) - beforeHealHp;
                    Character nextRival = _tournamentManager.ActiveBattle.Enemy;

                    _awaitingNextRound = true;
                    _resultDetailKey = "log.tournament_round_advance";
                    _resultDetailArgs =
                    [
                        _battle.Player.Name,
                        _finishedRoundNumber,
                        restored,
                        _tournamentManager.CurrentRound,
                        nextRival.Name,
                        nextRival.ClassName
                    ];

                    _btnNextRival.Visible = true;
                    _btnPlayAgain.Visible = false;
                    _btnBackSelect.Visible = true;
                    RefreshResultOverlayText();
                    _resultOverlay.Visible = true;
                    return;
                }

                _awaitingNextRound = false;
                if (_tournamentManager.PlayerWon)
                {
                    _resultDetailKey = "log.tournament_champion";
                    _resultDetailArgs = [_battle.Player.Name];
                }
                else
                {
                    _resultDetailKey = "log.tournament_eliminated";
                    _resultDetailArgs = [_battle.Player.Name, _finishedRoundNumber];
                }
            }
            else
            {
                _awaitingNextRound = false;
                bool playerWon = _battle.Winner == _battle.Player;
                _resultDetailKey = playerWon ? "ui.result_single_win" : "ui.result_single_lose";
                _resultDetailArgs = [_battle.Player.Name, _battle.Enemy.Name, _battle.TurnNumber];
            }

            _btnNextRival.Visible = false;
            _btnPlayAgain.Visible = true;
            _btnBackSelect.Visible = true;
            RefreshResultOverlayText();
            _resultOverlay.Visible = true;
        }

        private void RefreshResultOverlayText()
        {
            if (_awaitingNextRound)
            {
                _lblResultTitle.Text = LanguageManager.GetText("ui.result_round_win", _finishedRoundNumber);
                _lblResultTitle.ForeColor = MedievalTheme.LogHeal;
                string detail = LanguageManager.GetText(_resultDetailKey, _resultDetailArgs);
                _lblResultDetail.Text = LanguageManager.GetText("ui.result_next_hint", detail);
            }
            else if (_tournamentManager is not null && _tournamentManager.Mode == GameMode.Tournament)
            {
                bool champion = _tournamentManager.PlayerWon;
                _lblResultTitle.Text = LanguageManager.GetText(champion ? "ui.result_champion" : "ui.result_defeat");
                _lblResultTitle.ForeColor = champion ? MedievalTheme.GoldBright : MedievalTheme.LogDamage;
                _lblResultDetail.Text = LanguageManager.GetText(_resultDetailKey, _resultDetailArgs);
            }
            else
            {
                bool won = _battle.Winner == _battle.Player;
                _lblResultTitle.Text = LanguageManager.GetText(won ? "ui.result_victory" : "ui.result_defeat");
                _lblResultTitle.ForeColor = won ? MedievalTheme.LogHeal : MedievalTheme.LogDamage;
                _lblResultDetail.Text = LanguageManager.GetText(_resultDetailKey, _resultDetailArgs);
            }
        }

        private void AdvanceToNextRival()
        {
            if (!_awaitingNextRound || _tournamentManager?.ActiveBattle is null) return;

            _roundLogSnapshots.Add(_battle.LogEntries.ToList());
            _battle = _tournamentManager.ActiveBattle;
            BindBattle(isFreshStart: false);
        }

        private void PlayAgain()
        {
            if (_tournamentManager is not null && _tournamentManager.Mode == GameMode.Tournament)
            {
                _battle = _tournamentManager.StartNewGame(_playerType, GameMode.Tournament, _playerName);
            }
            else
            {
                Character player = CharacterFactory.Create(_playerType, _playerName);
                Character rival = CharacterFactory.Create(_rivalType, LanguageManager.GetText("enemy.prefix", _rivalType));
                _battle = new BattleManager(player, rival);
            }

            BindBattle(isFreshStart: true);
        }

        private void RefreshUI()
        {
            if (_battle.IsBattleOver)
            {
                _lblTurnInfo.Text = LanguageManager.GetText("ui.battle_over");
                _lblTurnInfo.ForeColor = MedievalTheme.AntiqueGold;
            }
            else if (_battle.IsPlayerTurn && _battle.Player.IsStunned && _stunTimer.Enabled)
            {
                _lblTurnInfo.Text = LanguageManager.GetText("ui.turn_stunned", _battle.TurnNumber);
                _lblTurnInfo.ForeColor = MedievalTheme.LogSpellShield;
            }
            else if (_battle.IsPlayerTurn)
            {
                _lblTurnInfo.Text = LanguageManager.GetText("ui.turn_player", _battle.TurnNumber);
                _lblTurnInfo.ForeColor = MedievalTheme.AntiqueGold;
            }
            else
            {
                _lblTurnInfo.Text = LanguageManager.GetText("ui.turn_enemy", _battle.TurnNumber);
                _lblTurnInfo.ForeColor = MedievalTheme.StoneMuted;
            }

            if (_tournamentManager is not null && _tournamentManager.Mode == GameMode.Tournament)
            {
                _lblModeBadge.Text = LanguageManager.GetText("ui.badge_tournament", _tournamentManager.CurrentRound, _tournamentManager.TotalRounds);
                _lblModeBadge.ForeColor = MedievalTheme.GoldBright;
            }
            else
            {
                _lblModeBadge.Text = LanguageManager.GetText("ui.badge_single");
                _lblModeBadge.ForeColor = MedievalTheme.StoneMuted;
            }

            _playerCard.UpdateCharacter(_battle.Player, isActive: !_battle.IsBattleOver && _battle.IsPlayerTurn);
            _enemyCard.UpdateCharacter(_battle.Enemy, isActive: !_battle.IsBattleOver && !_battle.IsPlayerTurn);

            RefreshActionButtons();
        }

        private void RefreshActionButtons()
        {
            Character p = _battle.Player;
            string[] abilities = p.GetAbilityNames();
            bool canAct = !_battle.IsBattleOver && _battle.IsPlayerTurn && !p.IsStunned;

            _btnBasicAttack.Text = $"{LanguageManager.GetText("action.basic_attack")}\n({LanguageManager.GetText("action.basic_sub", p.AttackPower)})";
            _btnBasicAttack.Enabled = canAct;

            string a1 = abilities.Length > 0 ? abilities[0] : "Ability 1";
            string a2 = abilities.Length > 1 ? abilities[1] : "Ability 2";

            (bool a1Ok, string a1Sub) = GetAbilityState(p, 1);
            (bool a2Ok, string a2Sub) = GetAbilityState(p, 2);

            _btnAbility1.Text = $"{a1}\n({a1Sub})";
            _btnAbility1.Enabled = canAct && a1Ok;

            _btnAbility2.Text = $"{a2}\n({a2Sub})";
            _btnAbility2.Enabled = canAct && a2Ok;

            if (p is IShieldable)
            {
                _btnShield.Visible = true;
                (bool shieldOk, string shieldSub) = GetShieldState(p);
                _btnShield.Text = $"{LanguageManager.GetText("action.shield")}\n({shieldSub})";
                _btnShield.Enabled = canAct && shieldOk;
            }
            else
            {
                _btnShield.Visible = false;
                _btnShield.Enabled = false;
            }
        }

        private void DisableAllActionButtons()
        {
            _btnBasicAttack.Enabled = false;
            _btnAbility1.Enabled = false;
            _btnAbility2.Enabled = false;
            _btnShield.Enabled = false;
        }

        private static (bool CanUse, string Label) GetAbilityState(Character c, int slot) => (c, slot) switch
        {
            (Barbarian, 1) => (true, LanguageManager.GetText("action.free")),
            (Barbarian b, 2) when b.DevastatingSwingCooldown > 0 => (false, LanguageManager.GetText("action.cd_short", b.DevastatingSwingCooldown)),
            (Barbarian, 2) => (true, LanguageManager.GetText("action.barb2_sub")),
            (Paladin, 1) => (c.ResourceValue >= 20, LanguageManager.GetText("action.pal1_sub")),
            (Paladin, 2) => (c.ResourceValue >= 35, LanguageManager.GetText("action.pal2_sub")),
            (Fighter, 1) => (c.ResourceValue >= 25, LanguageManager.GetText("action.fgt1_sub")),
            (Fighter, 2) => (c.ResourceValue >= 30, LanguageManager.GetText("action.fgt2_sub")),
            (Druid, 1) => (c.ResourceValue >= 20, LanguageManager.GetText("action.dru1_sub")),
            (Druid, 2) => (c.ResourceValue >= 35, LanguageManager.GetText("action.dru2_sub")),
            (Ranger, 1) => (c.ResourceValue >= 25, LanguageManager.GetText("action.rng1_sub")),
            (Ranger, 2) => (c.ResourceValue >= 26, LanguageManager.GetText("action.rng2_sub")),
            (Rogue, 1) => (c.ResourceValue >= 23, LanguageManager.GetText("action.rog1_sub")),
            (Rogue, 2) => (c.ResourceValue >= 23, LanguageManager.GetText("action.rog2_sub")),
            (Wizard, 1) => (c.ResourceValue >= 34, LanguageManager.GetText("action.wiz1_sub")),
            (Wizard, 2) => (c.ResourceValue >= 30, LanguageManager.GetText("action.wiz2_sub")),
            _ => (true, string.Empty)
        };

        private static (bool CanUse, string Label) GetShieldState(Character c) => c switch
        {
            Paladin => (c.ResourceValue >= 25, LanguageManager.GetText("action.pal_shield_sub")),
            Fighter => (c.ResourceValue >= 30, LanguageManager.GetText("action.fgt2_sub")),
            _ => (false, string.Empty)
        };

        private static CharacterType ParseType(string className, CharacterType fallback) =>
            Enum.TryParse<CharacterType>(className, ignoreCase: true, out CharacterType type) ? type : fallback;

        private void TriggerShake(bool player, bool enemy)
        {
            if (!player && !enemy) return;
            _shakePlayer = player;
            _shakeEnemy = enemy;
            _shakeStep = 0;
            _shakeTimer.Start();
        }

        private void ShakeTimer_Tick(object? sender, EventArgs e)
        {
            if (_shakeStep >= ShakeOffsets.Length)
            {
                _shakeTimer.Stop();
                _shakePlayer = false;
                _shakeEnemy = false;
                PositionFighterCard(_playerWrap, _playerCard, 0);
                PositionFighterCard(_enemyWrap, _enemyCard, 0);
                return;
            }

            int offset = ShakeOffsets[_shakeStep++];
            if (_shakePlayer) PositionFighterCard(_playerWrap, _playerCard, offset);
            if (_shakeEnemy) PositionFighterCard(_enemyWrap, _enemyCard, offset);
        }

        private void FlushNewLogEntries()
        {
            while (_lastLogIndex < _battle.LogEntries.Count)
            {
                BattleLogEntry entry = _battle.LogEntries[_lastLogIndex++];
                AppendColoredLine(entry.Format(), CategoryToColor(entry.Category));
            }
        }

        private void RebuildColoredLog()
        {
            _rtbLog.SuspendLayout();
            _rtbLog.Clear();

            for (int r = 0; r < _roundLogSnapshots.Count; r++)
            {
                foreach (BattleLogEntry entry in _roundLogSnapshots[r])
                {
                    AppendColoredLine(entry.Format(), CategoryToColor(entry.Category));
                }
                AppendColoredLine("════════════════════════════════════", MedievalTheme.BronzeDark);
            }

            foreach (BattleLogEntry entry in _battle.LogEntries)
            {
                AppendColoredLine(entry.Format(), CategoryToColor(entry.Category));
            }

            _lastLogIndex = _battle.LogEntries.Count;
            _rtbLog.ResumeLayout();
        }

        private void AppendColoredLine(string text, Color color)
        {
            _rtbLog.SelectionStart = _rtbLog.TextLength;
            _rtbLog.SelectionLength = 0;
            _rtbLog.SelectionColor = color;
            _rtbLog.AppendText(text + Environment.NewLine);
            _rtbLog.SelectionColor = _rtbLog.ForeColor;
            _rtbLog.ScrollToCaret();
        }

        private static Color CategoryToColor(BattleLogCategory category) => category switch
        {
            BattleLogCategory.Damage => MedievalTheme.LogDamage,
            BattleLogCategory.Heal => MedievalTheme.LogHeal,
            BattleLogCategory.RageOrCrit => MedievalTheme.LogRageCrit,
            BattleLogCategory.SpellOrShield => MedievalTheme.LogSpellShield,
            BattleLogCategory.DodgeOrMiss => MedievalTheme.LogDodgeMiss,
            BattleLogCategory.System => MedievalTheme.LogSystem,
            _ => MedievalTheme.LogDefault
        };

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LanguageManager.LanguageChanged -= OnLanguageChanged;
            _aiTimer.Stop();
            _stunTimer.Stop();
            _shakeTimer.Stop();
            _aiTimer.Dispose();
            _stunTimer.Dispose();
            _shakeTimer.Dispose();
            base.OnFormClosed(e);
        }

        private sealed class FighterCardPanel : Panel
        {
            private readonly bool _isPlayer;
            private bool _isActive;
            private CharacterVisualInfo _visual = CharacterVisualData.Get(CharacterType.Barbarian);

            private readonly AntiqueFramePanel _portraitFrame;
            private readonly PictureBox _picPortrait;
            private readonly EmblemPanel _emblem;
            private readonly Label _lblSide;
            private readonly Label _lblName;
            private readonly Label _lblClassRole;
            private readonly Label _lblStats;
            private readonly DynamicHealthBar _healthBar;
            private readonly ResourceBar _resourceBar;
            private readonly FlowLayoutPanel _badges;

            public FighterCardPanel(bool isPlayer)
            {
                _isPlayer = isPlayer;
                DoubleBuffered = true;
                BackColor = Color.Transparent;
                Padding = new Padding(18, 14, 18, 14);
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

                TableLayoutPanel inner = new()
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 6,
                    BackColor = Color.Transparent
                };
                inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
                inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
                inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
                inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
                inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

                TableLayoutPanel headerStack = new()
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    ColumnCount = 2,
                    RowCount = 2,
                    BackColor = Color.Transparent,
                    Margin = new Padding(0, 0, 0, 6)
                };
                headerStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                headerStack.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                headerStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                headerStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                _lblSide = new Label
                {
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    Font = MedievalTheme.HeadingFont(7.8F, FontStyle.Bold),
                    ForeColor = _isPlayer ? MedievalTheme.AntiqueGold : Color.FromArgb(214, 96, 86),
                    TextAlign = ContentAlignment.BottomLeft
                };
                _lblName = new Label
                {
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    Font = MedievalTheme.HeadingFont(14F, FontStyle.Bold),
                    ForeColor = MedievalTheme.IvoryText,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                _lblClassRole = new Label
                {
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    Font = MedievalTheme.BodyFont(8.4F, FontStyle.Italic),
                    ForeColor = MedievalTheme.StoneMuted,
                    TextAlign = ContentAlignment.BottomRight,
                    Padding = new Padding(6, 0, 0, 4)
                };

                headerStack.Controls.Add(_lblSide, 0, 0);
                headerStack.Controls.Add(_lblName, 0, 1);
                headerStack.Controls.Add(_lblClassRole, 1, 1);

                _portraitFrame = new AntiqueFramePanel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(9),
                    Margin = new Padding(0, 2, 0, 8),
                    FillColor = MedievalTheme.ParchmentWell,
                    ActiveFrame = true,
                    DrawCornerDiamonds = true
                };

                _picPortrait = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    BackColor = MedievalTheme.ParchmentWell,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Visible = false
                };

                _emblem = new EmblemPanel { Size = new Size(92, 92), Visible = true };
                _portraitFrame.Resize += (_, _) =>
                {
                    _emblem.Location = new Point(
                        Math.Max(0, (_portraitFrame.ClientSize.Width - _emblem.Width) / 2),
                        Math.Max(0, (_portraitFrame.ClientSize.Height - _emblem.Height) / 2));
                };

                _portraitFrame.Controls.Add(_picPortrait);
                _portraitFrame.Controls.Add(_emblem);

                _healthBar = new DynamicHealthBar { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 4) };
                _resourceBar = new ResourceBar { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 4) };

                _lblStats = new Label
                {
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    Font = MedievalTheme.BodyFont(9F, FontStyle.Bold),
                    ForeColor = MedievalTheme.StoneMuted,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(0, 3, 0, 3)
                };

                _badges = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    MinimumSize = new Size(0, 28),
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,
                    BackColor = Color.Transparent,
                    Padding = new Padding(0, 2, 0, 0)
                };

                inner.Controls.Add(headerStack, 0, 0);
                inner.Controls.Add(_portraitFrame, 0, 1);
                inner.Controls.Add(_healthBar, 0, 2);
                inner.Controls.Add(_resourceBar, 0, 3);
                inner.Controls.Add(_lblStats, 0, 4);
                inner.Controls.Add(_badges, 0, 5);
                Controls.Add(inner);
            }

            public void SetVisual(CharacterVisualInfo visual)
            {
                _visual = visual;
                _resourceBar.BarColor = visual.ResourceColor;

                Image? portrait = CharacterVisualData.LoadPortrait(visual.Type);
                if (portrait is not null)
                {
                    _picPortrait.Image = portrait;
                    _picPortrait.Visible = true;
                    _emblem.Visible = false;
                }
                else
                {
                    _picPortrait.Image = null;
                    _picPortrait.Visible = false;
                    _emblem.Symbol = visual.Symbol;
                    _emblem.AccentColor = visual.AccentColor;
                    _emblem.Visible = true;
                    _emblem.Invalidate();
                }

                _portraitFrame.Invalidate();
            }

            public void UpdateCharacter(Character c, bool isActive)
            {
                _isActive = isActive;
                _portraitFrame.ActiveFrame = isActive;
                _portraitFrame.Invalidate();

                _lblSide.Text = LanguageManager.GetText(_isPlayer ? "ui.label_player" : "ui.label_enemy");
                _lblName.Text = c.Name;
                _lblName.ForeColor = isActive ? MedievalTheme.IvoryText : MedievalTheme.StoneMuted;
                _lblClassRole.Text = $"{c.ClassName}  •  {LanguageManager.GetText(_visual.RoleKey)}";

                string armorText = c.Armor == 0 ? LanguageManager.GetText("ui.unarmored") : c.Armor.ToString();
                _lblStats.Text = LanguageManager.GetText("ui.label_stats_line", armorText, c.AttackPower);

                _healthBar.SetValue(c.Health, c.MaxHealth);
                _resourceBar.Title = c.ResourceName;
                _resourceBar.SetValue(c.ResourceValue, c.MaxResourceValue);

                UpdateBadges(c);
                Invalidate();
            }

            private void UpdateBadges(Character c)
            {
                _badges.SuspendLayout();
                _badges.Controls.Clear();

                if (c is IShieldable shieldable && shieldable.ShieldPoints > 0)
                {
                    AddBadge(LanguageManager.GetText("ui.status_shield", shieldable.ShieldPoints),
                        Color.FromArgb(32, 62, 92), Color.FromArgb(182, 214, 240));
                }

                if (c.PoisonTurns > 0)
                {
                    AddBadge(LanguageManager.GetText("ui.status_poison", c.PoisonTurns),
                        Color.FromArgb(44, 78, 42), Color.FromArgb(196, 232, 168));
                }

                if (c.IsStunned)
                {
                    AddBadge(LanguageManager.GetText("ui.status_stunned"),
                        Color.FromArgb(40, 68, 98), Color.FromArgb(192, 224, 248));
                }

                if (c is Barbarian b && b.IsRageBurstActive)
                {
                    AddBadge(LanguageManager.GetText("ui.status_rage", b.RageBurstTurnsLeft),
                        MedievalTheme.CrimsonWax, MedievalTheme.GoldBright);
                }

                if (c is Fighter f && f.NextAttackBonus > 0)
                {
                    AddBadge(LanguageManager.GetText("ui.status_bonus", f.NextAttackBonus),
                        Color.FromArgb(88, 66, 26), MedievalTheme.GoldBright);
                }

                _badges.ResumeLayout();
            }

            private void AddBadge(string text, Color back, Color fore)
            {
                _badges.Controls.Add(new Label
                {
                    Text = text,
                    AutoSize = true,
                    BackColor = back,
                    ForeColor = fore,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = MedievalTheme.BodyFont(8.2F, FontStyle.Bold),
                    Padding = new Padding(8, 3, 8, 3),
                    Margin = new Padding(0, 2, 8, 4)
                });
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Color fill = _isActive ? MedievalTheme.LeatherCard : MedievalTheme.LeatherInactive;
                MedievalTheme.DrawDoubleAntiqueFrame(
                    e.Graphics,
                    ClientRectangle,
                    fill,
                    active: _isActive,
                    drawGlow: _isActive,
                    drawCornerDiamonds: true,
                    diamondRadius: 4.2F);
            }
        }

        private sealed class DynamicHealthBar : Panel
        {
            private static readonly Font BarFont = MedievalTheme.BodyFont(7.8F, FontStyle.Bold);
            private int _health;
            private int _maxHealth = 1;

            public DynamicHealthBar()
            {
                DoubleBuffered = true;
                BackColor = Color.Transparent;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            }

            private int DpiScale(int px) => (int)Math.Round(px * (DeviceDpi / 96F));

            public void SetValue(int health, int maxHealth)
            {
                _health = health;
                _maxHealth = Math.Max(1, maxHealth);
                Invalidate();
            }

            public override Size GetPreferredSize(Size proposedSize)
            {
                int textH = TextRenderer.MeasureText("Ay", BarFont).Height;
                return new Size(proposedSize.Width > 0 ? proposedSize.Width : 240, textH + DpiScale(5) + DpiScale(20) + DpiScale(2));
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                float ratio = Math.Clamp((float)_health / _maxHealth, 0F, 1F);
                int pct = (int)Math.Round(ratio * 100);

                Color topColor = ratio > 0.60F
                    ? MedievalTheme.HpHigh
                    : (ratio >= 0.30F ? MedievalTheme.HpMid : MedievalTheme.HpLow);
                Color bottomColor = ratio > 0.60F
                    ? ControlPaint.Dark(MedievalTheme.HpHigh, 0.25F)
                    : (ratio >= 0.30F ? ControlPaint.Dark(MedievalTheme.HpMid, 0.25F) : MedievalTheme.HpRubyDark);

                int textH = TextRenderer.MeasureText(e.Graphics, "Ay", BarFont).Height;
                int barH = Math.Clamp(Height - textH - 6, 12, 18);
                int totalH = textH + 4 + barH;
                int startY = Math.Max(0, (Height - totalH) / 2);

                Rectangle topRect = new(0, startY, Width, textH);
                TextRenderer.DrawText(e.Graphics, LanguageManager.GetText("ui.label_hp_bar"), BarFont, topRect, MedievalTheme.StoneMuted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(e.Graphics, $"{_health} / {_maxHealth}  ({pct}%)", BarFont, topRect, MedievalTheme.IvoryText, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                Rectangle barRect = new(0, startY + textH + 4, Width - 1, barH);

                using (SolidBrush bgBrush = new(MedievalTheme.ObsidianBg))
                {
                    e.Graphics.FillRectangle(bgBrush, barRect);
                }

                if (ratio > 0F)
                {
                    int fillW = Math.Max(8, (int)(barRect.Width * ratio));
                    Rectangle fillRect = new(barRect.X + 1, barRect.Y + 1, Math.Max(2, fillW - 2), Math.Max(2, barRect.Height - 2));
                    using LinearGradientBrush fillBrush = new(fillRect, topColor, bottomColor, LinearGradientMode.Vertical);
                    e.Graphics.FillRectangle(fillBrush, fillRect);
                }

                using Pen outer = new(MedievalTheme.BronzeDark, 1.5F);
                e.Graphics.DrawRectangle(outer, barRect);
            }
        }

        private sealed class ResourceBar : Panel
        {
            private static readonly Font BarFont = MedievalTheme.BodyFont(7.6F, FontStyle.Bold);
            private int _value;
            private int _max = 1;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Title { get; set; } = "Resource";
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color BarColor { get; set; } = MedievalTheme.ResourceMana;

            public ResourceBar()
            {
                DoubleBuffered = true;
                BackColor = Color.Transparent;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            }

            private int DpiScale(int px) => (int)Math.Round(px * (DeviceDpi / 96F));

            public void SetValue(int value, int max)
            {
                _value = value;
                _max = Math.Max(1, max);
                Invalidate();
            }

            public override Size GetPreferredSize(Size proposedSize)
            {
                int textH = TextRenderer.MeasureText("Ay", BarFont).Height;
                return new Size(proposedSize.Width > 0 ? proposedSize.Width : 240, textH + DpiScale(4) + DpiScale(14) + DpiScale(2));
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                float ratio = Math.Clamp((float)_value / _max, 0F, 1F);

                int textH = TextRenderer.MeasureText(e.Graphics, "Ay", BarFont).Height;
                int barH = Math.Clamp(Height - textH - 5, 10, 14);
                int totalH = textH + 3 + barH;
                int startY = Math.Max(0, (Height - totalH) / 2);

                Rectangle topRect = new(0, startY, Width, textH);
                TextRenderer.DrawText(e.Graphics, Title.ToUpperInvariant(), BarFont, topRect, MedievalTheme.StoneMuted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(e.Graphics, $"{_value} / {_max}", BarFont, topRect, MedievalTheme.IvoryText, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                Rectangle barRect = new(0, startY + textH + 3, Width - 1, barH);

                using (SolidBrush bgBrush = new(MedievalTheme.ObsidianBg))
                {
                    e.Graphics.FillRectangle(bgBrush, barRect);
                }

                if (ratio > 0F)
                {
                    int fillW = Math.Max(6, (int)(barRect.Width * ratio));
                    Rectangle fillRect = new(barRect.X + 1, barRect.Y + 1, Math.Max(2, fillW - 2), Math.Max(2, barRect.Height - 2));
                    using LinearGradientBrush fillBrush = new(
                        fillRect,
                        ControlPaint.Light(BarColor, 0.22F),
                        ControlPaint.Dark(BarColor, 0.25F),
                        LinearGradientMode.Vertical);
                    e.Graphics.FillRectangle(fillBrush, fillRect);
                }

                using Pen border = new(MedievalTheme.BronzeDark, 1.3F);
                e.Graphics.DrawRectangle(border, barRect);
            }
        }

        private sealed class EmblemPanel : Panel
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Symbol { get; set; } = "⚔";
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color AccentColor { get; set; } = MedievalTheme.AntiqueGold;

            public EmblemPanel()
            {
                DoubleBuffered = true;
                BackColor = Color.Transparent;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                RectangleF circle = new(2F, 2F, Width - 5F, Height - 5F);

                using SolidBrush bg = new(Color.FromArgb(46, AccentColor));
                e.Graphics.FillEllipse(bg, circle);
                using Pen border = new(MedievalTheme.AntiqueGold, 2F);
                e.Graphics.DrawEllipse(border, circle);

                float pt = Math.Max(16F, Width * 0.36F);
                using Font font = MedievalTheme.SymbolFont(pt);
                TextRenderer.DrawText(e.Graphics, Symbol, font, ClientRectangle, AccentColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private sealed class HeraldicToggleButton : Button
        {
            private bool _hovered;
            private bool _pressed;

            public HeraldicToggleButton()
            {
                FlatStyle = FlatStyle.Flat;
                FlatAppearance.BorderSize = 0;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

                MouseEnter += (_, _) => { _hovered = true; Invalidate(); };
                MouseLeave += (_, _) => { _hovered = false; _pressed = false; Invalidate(); };
                MouseDown += (_, _) => { _pressed = true; Invalidate(); };
                MouseUp += (_, _) => { _pressed = false; Invalidate(); };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(MedievalTheme.ObsidianBg);
                MedievalTheme.DrawHeraldicButton(
                    e.Graphics,
                    ClientRectangle,
                    MedievalTheme.LeatherCard,
                    MedievalTheme.ParchmentHover,
                    MedievalTheme.SelectedLeather,
                    MedievalTheme.AntiqueGold,
                    _hovered,
                    _pressed,
                    Enabled);

                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle,
                    _hovered ? MedievalTheme.GoldBright : MedievalTheme.AntiqueGold,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private sealed class ActionButton : Button
        {
            private bool _hovered;
            private bool _pressed;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color BaseFill { get; set; } = MedievalTheme.CrimsonWax;
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color HoverFill { get; set; } = MedievalTheme.CrimsonHover;
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color BorderColor { get; set; } = MedievalTheme.AntiqueGold;

            public ActionButton()
            {
                FlatStyle = FlatStyle.Flat;
                FlatAppearance.BorderSize = 0;
                Cursor = Cursors.Hand;
                Font = MedievalTheme.HeadingFont(8.6F, FontStyle.Bold);
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

                MouseEnter += (_, _) => { _hovered = true; Invalidate(); };
                MouseLeave += (_, _) => { _hovered = false; _pressed = false; Invalidate(); };
                MouseDown += (_, _) => { _pressed = true; Invalidate(); };
                MouseUp += (_, _) => { _pressed = false; Invalidate(); };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(MedievalTheme.LeatherCard);
                MedievalTheme.DrawHeraldicButton(
                    e.Graphics,
                    ClientRectangle,
                    BaseFill,
                    HoverFill,
                    ControlPaint.Dark(BaseFill, 0.25F),
                    BorderColor,
                    _hovered,
                    _pressed,
                    Enabled);

                Color mainText = !Enabled
                    ? MedievalTheme.DisabledText
                    : (_hovered ? MedievalTheme.GoldBright : MedievalTheme.IvoryText);
                Color subText = !Enabled ? Color.FromArgb(95, 88, 76) : MedievalTheme.StoneMuted;

                string[] lines = Text.Split('\n');
                string title = lines[0];
                string subtitle = lines.Length > 1 ? lines[1] : string.Empty;

                using Font subFont = MedievalTheme.BodyFont(7.0F, FontStyle.Italic);
                int titleH = TextRenderer.MeasureText(e.Graphics, "Ay", Font).Height;
                int subH = string.IsNullOrEmpty(subtitle) ? 0 : TextRenderer.MeasureText(e.Graphics, "Ay", subFont).Height;
                int gap = string.IsNullOrEmpty(subtitle) ? 0 : 2;
                int totalH = titleH + gap + subH;
                int startY = (Height - totalH) / 2;

                Rectangle titleRect = new(10, startY, Width - 20, titleH);
                TextRenderer.DrawText(e.Graphics, title, Font, titleRect, mainText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                if (!string.IsNullOrEmpty(subtitle))
                {
                    Rectangle subRect = new(10, startY + titleH + gap, Width - 20, subH);
                    TextRenderer.DrawText(e.Graphics, subtitle, subFont, subRect, subText,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }
        }

        private sealed class SealActionButton : Button
        {
            private bool _hovered;
            private bool _pressed;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool IsCrimson { get; set; } = true;

            public SealActionButton()
            {
                FlatStyle = FlatStyle.Flat;
                FlatAppearance.BorderSize = 0;
                Cursor = Cursors.Hand;
                Font = MedievalTheme.HeadingFont(10.2F, FontStyle.Bold);
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

                MouseEnter += (_, _) => { _hovered = true; Invalidate(); };
                MouseLeave += (_, _) => { _hovered = false; _pressed = false; Invalidate(); };
                MouseDown += (_, _) => { _pressed = true; Invalidate(); };
                MouseUp += (_, _) => { _pressed = false; Invalidate(); };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(MedievalTheme.LeatherCard);
                Color baseFill = IsCrimson ? MedievalTheme.CrimsonWax : MedievalTheme.ParchmentWell;
                Color hoverFill = IsCrimson ? MedievalTheme.CrimsonHover : MedievalTheme.ParchmentHover;
                Color pressedFill = IsCrimson ? MedievalTheme.CrimsonPressed : MedievalTheme.SelectedLeather;

                MedievalTheme.DrawHeraldicButton(
                    e.Graphics,
                    ClientRectangle,
                    baseFill,
                    hoverFill,
                    pressedFill,
                    MedievalTheme.AntiqueGold,
                    _hovered,
                    _pressed,
                    Enabled);

                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle,
                    _hovered ? MedievalTheme.GoldBright : MedievalTheme.IvoryText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private sealed class AntiqueFramePanel : Panel
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color FillColor { get; set; } = MedievalTheme.LeatherCard;
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool ActiveFrame { get; set; }
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool DrawGlow { get; set; }
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool DrawCornerDiamonds { get; set; } = true;

            public AntiqueFramePanel()
            {
                DoubleBuffered = true;
                BackColor = Color.Transparent;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                MedievalTheme.DrawDoubleAntiqueFrame(
                    e.Graphics,
                    ClientRectangle,
                    FillColor,
                    active: ActiveFrame,
                    drawGlow: DrawGlow,
                    drawCornerDiamonds: DrawCornerDiamonds);
            }
        }
    }
}
