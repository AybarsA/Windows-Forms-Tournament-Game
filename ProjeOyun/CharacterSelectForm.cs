using System.ComponentModel;
using System.Drawing.Drawing2D;
using ProjeOyun.Business.Services;
using ProjeOyun.Entities.Models.Abstract;

namespace ProjeOyun
{
    public partial class CharacterSelectForm : Form
    {
        private static readonly Color ArmorBarColor = Color.FromArgb(148, 134, 108);
        private static readonly Color AttackBarColor = Color.FromArgb(196, 136, 48);

        private readonly Dictionary<CharacterType, Character> _previewCharacters = new();
        private readonly Dictionary<CharacterType, HeroCardControl> _heroCards = new();
        private readonly Dictionary<CharacterType, RivalButton> _rivalButtons = new();

        private CharacterType _selectedPlayerType = CharacterType.Barbarian;
        private CharacterType _selectedRivalType = CharacterType.Paladin;
        private GameMode _selectedMode = GameMode.SingleMatch;

        private Label _lblTitle = null!;
        private Label _lblSubtitle = null!;
        private Label _lblChooseFighter = null!;
        private Label _lblHeroSummary = null!;
        private Label _lblAbilitiesHeader = null!;
        private Label _lblHeroNameHeader = null!;
        private Label _lblGameModeHeader = null!;
        private Label _lblRivalHeader = null!;
        private Label _lblTournamentInfo = null!;
        private HeraldicButton _btnLanguageToggle = null!;
        private SealButton _btnEnterArena = null!;

        private DarkCardPanel _portraitFrame = null!;
        private PictureBox _picHeroPortrait = null!;
        private EmblemPanel _emblemPanel = null!;
        private Label _lblSummaryName = null!;
        private Label _lblSummaryClassRole = null!;
        private StatBarControl _barHealth = null!;
        private StatBarControl _barArmor = null!;
        private StatBarControl _barAttack = null!;
        private StatBarControl _barResource = null!;
        private ChronicleTextBox _abilityBox1 = null!;
        private ChronicleTextBox _abilityBox2 = null!;
        private ChronicleTextBox _passiveBox = null!;

        private TextBox _txtPlayerName = null!;
        private ModeCard _cardSingleMatch = null!;
        private ModeCard _cardTournament = null!;
        private DarkCardPanel _rivalPanel = null!;
        private TableLayoutPanel _rivalGrid = null!;
        private Label _lblRivalSummary = null!;
        private DarkCardPanel _tournamentInfoBox = null!;

        public GameMode SelectedMode => _selectedMode;

        public CharacterType SelectedPlayerType => _selectedPlayerType;

        public CharacterType SelectedRivalType => _selectedRivalType;

        public TournamentManager? PreparedTournamentManager { get; private set; }

        public BattleManager? PreparedBattleManager { get; private set; }

        public CharacterSelectForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

            LoadCharactersFromFactory();
            BuildLayout();
            ApplyTranslations();
            SelectPlayer(_selectedPlayerType);
            SelectRival(_selectedRivalType);
            SelectMode(_selectedMode);

            LanguageManager.LanguageChanged += OnLanguageChanged;
        }

        private int S(int px) => (int)Math.Round(px * (DeviceDpi / 96F));

        private void LoadCharactersFromFactory()
        {
            foreach (string className in CharacterFactory.GetAllClassNames())
            {
                if (Enum.TryParse<CharacterType>(className, ignoreCase: true, out CharacterType type))
                {
                    _previewCharacters[type] = CharacterFactory.Create(className);
                }
            }
        }

        private void OnLanguageChanged()
        {
            if (IsDisposed) return;
            ApplyTranslations();
        }

        private void ApplyTranslations()
        {
            SuspendLayout();

            Text = LanguageManager.GetText("ui.select_window");
            _lblTitle.Text = LanguageManager.GetText("ui.app_title");
            _lblSubtitle.Text = LanguageManager.GetText("ui.select_subtitle");
            _lblChooseFighter.Text = LanguageManager.GetText("ui.choose_fighter");
            _lblHeroSummary.Text = LanguageManager.GetText("ui.hero_summary");
            _lblAbilitiesHeader.Text = LanguageManager.GetText("ui.abilities");
            _lblHeroNameHeader.Text = LanguageManager.GetText("ui.hero_name_label");
            _txtPlayerName.PlaceholderText = LanguageManager.GetText("ui.hero_name_placeholder");
            _lblGameModeHeader.Text = LanguageManager.GetText("ui.game_mode");
            _lblRivalHeader.Text = LanguageManager.GetText("ui.choose_enemy");
            _lblTournamentInfo.Text = LanguageManager.GetText("ui.tournament_random_info");
            _btnEnterArena.Text = LanguageManager.GetText("ui.enter_arena");

            _btnLanguageToggle.Text = LanguageManager.CurrentLanguage == LanguageManager.Turkish
                ? "[TR] | EN"
                : "TR | [EN]";

            _cardSingleMatch.UpdateText(
                LanguageManager.GetText("ui.mode_single"),
                LanguageManager.GetText("ui.mode_single_desc"));
            _cardTournament.UpdateText(
                LanguageManager.GetText("ui.mode_tournament"),
                LanguageManager.GetText("ui.mode_tournament_desc"));

            foreach (KeyValuePair<CharacterType, HeroCardControl> kvp in _heroCards)
            {
                Character c = _previewCharacters[kvp.Key];
                CharacterVisualInfo visual = CharacterVisualData.Get(kvp.Key);
                kvp.Value.UpdateInfo(
                    c.Name,
                    LanguageManager.GetText(visual.RoleKey),
                    LanguageManager.GetText("ui.mini_stat", c.MaxHealth, c.Armor, c.ResourceName, c.MaxResourceValue),
                    visual.Symbol,
                    visual.AccentColor);
            }

            UpdateSummaryCard(_selectedPlayerType);
            UpdateRivalSummary(_selectedRivalType);

            ResumeLayout(true);
            PerformLayout();
        }

        private void BuildLayout()
        {
            TableLayoutPanel root = new()
            {
                Dock = DockStyle.Fill,
                BackColor = MedievalTheme.ObsidianBg,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(S(22), S(10), S(22), S(12))
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));

            root.Controls.Add(BuildHeader(), 0, 0);
            root.Controls.Add(BuildThreeColumns(), 0, 1);
            root.Controls.Add(BuildFooter(), 0, 2);

            Controls.Add(root);
        }

        private Control BuildHeader()
        {
            TableLayoutPanel wrapper = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2
            };
            wrapper.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            wrapper.RowStyles.Add(new RowStyle(SizeType.Absolute, S(14)));

            TableLayoutPanel topRow = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1
            };
            topRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(130)));
            topRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            topRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(130)));

            TableLayoutPanel titleStack = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2
            };
            titleStack.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            titleStack.RowStyles.Add(new RowStyle(SizeType.Percent, 40));

            _lblTitle = new Label
            {
                Font = MedievalTheme.HeadingFont(20F, FontStyle.Bold),
                ForeColor = MedievalTheme.AntiqueGold,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomCenter,
                Margin = Padding.Empty
            };

            _lblSubtitle = new Label
            {
                Font = MedievalTheme.BodyFont(8.8F, FontStyle.Italic),
                ForeColor = MedievalTheme.StoneMuted,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopCenter,
                Margin = new Padding(0, 2, 0, 2)
            };

            titleStack.Controls.Add(_lblTitle, 0, 0);
            titleStack.Controls.Add(_lblSubtitle, 0, 1);

            Panel toggleWrap = new() { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            _btnLanguageToggle = new HeraldicButton
            {
                Size = new Size(S(116), S(34)),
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
                    Math.Max(0, (toggleWrap.ClientSize.Height - _btnLanguageToggle.Height) / 2));
            };

            topRow.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent }, 0, 0);
            topRow.Controls.Add(titleStack, 1, 0);
            topRow.Controls.Add(toggleWrap, 2, 0);

            MedievalTheme.TaperedDividerControl divider = new() { Dock = DockStyle.Fill };

            wrapper.Controls.Add(topRow, 0, 0);
            wrapper.Controls.Add(divider, 0, 1);
            return wrapper;
        }

        private Control BuildThreeColumns()
        {
            TableLayoutPanel grid = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, S(6), 0, S(6))
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));

            grid.Controls.Add(BuildLeftFighterList(), 0, 0);
            grid.Controls.Add(BuildCenterSummaryCard(), 1, 0);
            grid.Controls.Add(BuildRightModeAndRivalPanel(), 2, 0);
            return grid;
        }

        private Control BuildLeftFighterList()
        {
            TableLayoutPanel container = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 0, S(12), 0),
                Margin = Padding.Empty
            };
            container.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            container.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _lblChooseFighter = CreateSectionHeader();

            TableLayoutPanel list = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = _previewCharacters.Count,
                Padding = new Padding(0, S(2), 0, 0),
                Margin = Padding.Empty
            };

            int row = 0;
            foreach (CharacterType type in _previewCharacters.Keys)
            {
                list.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / _previewCharacters.Count));
                HeroCardControl card = new()
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, S(2), 0, S(2))
                };
                card.Click += (_, _) => SelectPlayer(type);
                _heroCards[type] = card;
                list.Controls.Add(card, 0, row++);
            }

            container.Controls.Add(_lblChooseFighter, 0, 0);
            container.Controls.Add(list, 0, 1);
            return container;
        }

        private Control BuildCenterSummaryCard()
        {
            TableLayoutPanel container = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(S(2), 0, S(12), 0),
                Margin = Padding.Empty
            };
            container.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            container.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _lblHeroSummary = CreateSectionHeader();

            DarkCardPanel card = new()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, S(2), 0, 0),
                Padding = new Padding(S(16), S(12), S(16), S(12)),
                NormalBackground = MedievalTheme.LeatherCard,
                HoverBackground = MedievalTheme.LeatherCard,
                ForceActiveFrame = true,
                DrawCornerDiamonds = true
            };

            TableLayoutPanel content = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 7,
                BackColor = Color.Transparent
            };
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 12));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 15.5F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 15.5F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 17F));

            TableLayoutPanel headerRow = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, S(112)));
            headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel portraitWrap = new() { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, S(2), S(10), S(2)) };
            _portraitFrame = new DarkCardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(S(7)),
                NormalBackground = MedievalTheme.ParchmentWell,
                HoverBackground = MedievalTheme.ParchmentWell,
                ForceActiveFrame = true,
                DrawCornerDiamonds = true
            };

            _picHeroPortrait = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = MedievalTheme.ParchmentWell,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false
            };

            _emblemPanel = new EmblemPanel { Dock = DockStyle.Fill, Visible = true };
            _portraitFrame.Controls.Add(_picHeroPortrait);
            _portraitFrame.Controls.Add(_emblemPanel);
            portraitWrap.Controls.Add(_portraitFrame);

            TableLayoutPanel nameStack = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
                Padding = new Padding(S(4), S(4), 0, S(4))
            };
            nameStack.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
            nameStack.RowStyles.Add(new RowStyle(SizeType.Percent, 42));

            _lblSummaryName = new Label
            {
                Font = MedievalTheme.HeadingFont(15.5F, FontStyle.Bold),
                ForeColor = MedievalTheme.IvoryText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Margin = Padding.Empty
            };

            _lblSummaryClassRole = new Label
            {
                Font = MedievalTheme.BodyFont(8.8F, FontStyle.Italic),
                ForeColor = MedievalTheme.AntiqueGold,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0, 2, 0, 0)
            };

            nameStack.Controls.Add(_lblSummaryName, 0, 0);
            nameStack.Controls.Add(_lblSummaryClassRole, 0, 1);

            headerRow.Controls.Add(portraitWrap, 0, 0);
            headerRow.Controls.Add(nameStack, 1, 0);

            MedievalTheme.TaperedDividerControl divider = new() { Dock = DockStyle.Fill };

            TableLayoutPanel bars = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent,
                Padding = new Padding(0, S(2), 0, S(2))
            };
            for (int i = 0; i < 4; i++)
            {
                bars.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            }

            _barHealth = new StatBarControl { BarColor = MedievalTheme.HpHigh, Dock = DockStyle.Fill, Margin = new Padding(0, S(1), 0, S(2)) };
            _barArmor = new StatBarControl { BarColor = ArmorBarColor, Dock = DockStyle.Fill, Margin = new Padding(0, S(1), 0, S(2)) };
            _barAttack = new StatBarControl { BarColor = AttackBarColor, Dock = DockStyle.Fill, Margin = new Padding(0, S(1), 0, S(2)) };
            _barResource = new StatBarControl { BarColor = MedievalTheme.ResourceMana, Dock = DockStyle.Fill, Margin = new Padding(0, S(1), 0, S(1)) };

            bars.Controls.Add(_barHealth, 0, 0);
            bars.Controls.Add(_barArmor, 0, 1);
            bars.Controls.Add(_barAttack, 0, 2);
            bars.Controls.Add(_barResource, 0, 3);

            _lblAbilitiesHeader = CreateSectionHeader();

            _abilityBox1 = new ChronicleTextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, S(2), 0, S(3)),
                ActiveBorder = false,
                TitleColor = MedievalTheme.IvoryText,
                BodyColor = MedievalTheme.StoneMuted
            };
            _abilityBox2 = new ChronicleTextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, S(2), 0, S(3)),
                ActiveBorder = false,
                TitleColor = MedievalTheme.IvoryText,
                BodyColor = MedievalTheme.StoneMuted
            };
            _passiveBox = new ChronicleTextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, S(4), 0, 0),
                ActiveBorder = true,
                DrawCornerDiamonds = true,
                TitleColor = MedievalTheme.AntiqueGold,
                BodyColor = MedievalTheme.IvoryText
            };

            content.Controls.Add(headerRow, 0, 0);
            content.Controls.Add(divider, 0, 1);
            content.Controls.Add(bars, 0, 2);
            content.Controls.Add(_lblAbilitiesHeader, 0, 3);
            content.Controls.Add(_abilityBox1, 0, 4);
            content.Controls.Add(_abilityBox2, 0, 5);
            content.Controls.Add(_passiveBox, 0, 6);

            card.Controls.Add(content);
            container.Controls.Add(_lblHeroSummary, 0, 0);
            container.Controls.Add(card, 0, 1);
            return container;
        }

        private Control BuildRightModeAndRivalPanel()
        {
            TableLayoutPanel right = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(S(2), 0, 0, 0),
                Margin = Padding.Empty
            };
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));

            _lblHeroNameHeader = CreateSectionHeader();
            right.Controls.Add(_lblHeroNameHeader, 0, 0);

            DarkCardPanel nameBox = new()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, S(2), 0, S(6)),
                Padding = new Padding(S(12), S(9), S(12), S(8)),
                NormalBackground = MedievalTheme.ParchmentWell,
                HoverBackground = MedievalTheme.ParchmentWell,
                DrawCornerDiamonds = false
            };
            _txtPlayerName = new TextBox
            {
                Dock = DockStyle.Fill,
                BackColor = MedievalTheme.ParchmentWell,
                ForeColor = MedievalTheme.IvoryText,
                BorderStyle = BorderStyle.None,
                Font = MedievalTheme.BodyFont(10F, FontStyle.Regular),
                MaxLength = 24
            };
            nameBox.Controls.Add(_txtPlayerName);
            right.Controls.Add(nameBox, 0, 1);

            _lblGameModeHeader = CreateSectionHeader();
            right.Controls.Add(_lblGameModeHeader, 0, 2);

            TableLayoutPanel modeGrid = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
                Margin = new Padding(0, S(2), 0, S(6))
            };
            modeGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
            modeGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 54));

            _cardSingleMatch = new ModeCard { Dock = DockStyle.Fill, Margin = new Padding(0, S(1), 0, S(4)) };
            _cardSingleMatch.Click += (_, _) => SelectMode(GameMode.SingleMatch);

            _cardTournament = new ModeCard { Dock = DockStyle.Fill, Margin = new Padding(0, S(2), 0, S(1)) };
            _cardTournament.Click += (_, _) => SelectMode(GameMode.Tournament);

            modeGrid.Controls.Add(_cardSingleMatch, 0, 0);
            modeGrid.Controls.Add(_cardTournament, 0, 1);
            right.Controls.Add(modeGrid, 0, 3);

            TableLayoutPanel rivalWrap = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty
            };
            rivalWrap.RowStyles.Add(new RowStyle(SizeType.Absolute, S(24)));
            rivalWrap.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _lblRivalHeader = CreateSectionHeader();

            _rivalPanel = new DarkCardPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, S(2), 0, 0),
                Padding = new Padding(S(12), S(10), S(12), S(10)),
                NormalBackground = MedievalTheme.LeatherCard,
                HoverBackground = MedievalTheme.LeatherCard,
                DrawCornerDiamonds = true
            };

            TableLayoutPanel rivalInner = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            rivalInner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            rivalInner.RowStyles.Add(new RowStyle(SizeType.Absolute, S(34)));

            _rivalGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                BackColor = Color.Transparent
            };
            _rivalGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            _rivalGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int r = 0; r < 4; r++)
            {
                _rivalGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            }

            int idx = 0;
            foreach (CharacterType type in _previewCharacters.Keys)
            {
                CharacterVisualInfo visual = CharacterVisualData.Get(type);
                RivalButton btn = new()
                {
                    Text = $"{visual.Symbol}  {type}",
                    Dock = DockStyle.Fill,
                    Margin = new Padding(S(3))
                };
                btn.Click += (_, _) => SelectRival(type);
                _rivalButtons[type] = btn;

                if (idx == 6)
                {
                    _rivalGrid.Controls.Add(btn, 0, 3);
                    _rivalGrid.SetColumnSpan(btn, 2);
                }
                else
                {
                    _rivalGrid.Controls.Add(btn, idx % 2, idx / 2);
                }
                idx++;
            }

            Panel rivalBottom = new() { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(S(2), S(4), S(2), 0) };

            _lblRivalSummary = new Label
            {
                Dock = DockStyle.Fill,
                Font = MedievalTheme.BodyFont(7.3F, FontStyle.Italic),
                ForeColor = MedievalTheme.StoneMuted,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _tournamentInfoBox = new DarkCardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(S(6), S(2), S(6), S(2)),
                NormalBackground = MedievalTheme.ParchmentWell,
                HoverBackground = MedievalTheme.ParchmentWell,
                ForceActiveFrame = true,
                DrawCornerDiamonds = false,
                Visible = false
            };

            _lblTournamentInfo = new Label
            {
                Font = MedievalTheme.HeadingFont(8.8F, FontStyle.Bold),
                ForeColor = MedievalTheme.AntiqueGold,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _tournamentInfoBox.Controls.Add(_lblTournamentInfo);

            rivalBottom.Controls.Add(_tournamentInfoBox);
            rivalBottom.Controls.Add(_lblRivalSummary);

            rivalInner.Controls.Add(_rivalGrid, 0, 0);
            rivalInner.Controls.Add(rivalBottom, 0, 1);
            _rivalPanel.Controls.Add(rivalInner);

            rivalWrap.Controls.Add(_lblRivalHeader, 0, 0);
            rivalWrap.Controls.Add(_rivalPanel, 0, 1);
            right.Controls.Add(rivalWrap, 0, 4);
            return right;
        }

        private Control BuildFooter()
        {
            Panel footer = new()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            _btnEnterArena = new SealButton
            {
                Size = new Size(S(360), S(54)),
                Font = MedievalTheme.HeadingFont(13.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnEnterArena.Click += BtnEnterArena_Click;

            void Center()
            {
                _btnEnterArena.Location = new Point(
                    Math.Max(0, (footer.Width - _btnEnterArena.Width) / 2),
                    Math.Max(0, (footer.Height - _btnEnterArena.Height) / 2));
            }

            footer.Resize += (_, _) => Center();
            footer.Controls.Add(_btnEnterArena);
            Center();
            return footer;
        }

        private Label CreateSectionHeader() => new()
        {
            Dock = DockStyle.Fill,
            Font = MedievalTheme.HeadingFont(9.0F, FontStyle.Bold),
            ForeColor = MedievalTheme.AntiqueGold,
            TextAlign = ContentAlignment.BottomLeft,
            Padding = new Padding(S(2), 0, 0, S(3)),
            Margin = Padding.Empty
        };

        private void SelectPlayer(CharacterType type)
        {
            _selectedPlayerType = type;
            foreach (KeyValuePair<CharacterType, HeroCardControl> kvp in _heroCards)
            {
                kvp.Value.IsSelected = kvp.Key == type;
            }

            UpdateSummaryCard(type);
        }

        private void UpdateSummaryCard(CharacterType type)
        {
            if (!_previewCharacters.TryGetValue(type, out Character? c))
            {
                return;
            }

            CharacterVisualInfo visual = CharacterVisualData.Get(type);
            string[] abilities = c.GetAbilityNames();

            Image? portrait = CharacterVisualData.LoadPortrait(type);
            if (portrait is not null)
            {
                _picHeroPortrait.Image = portrait;
                _picHeroPortrait.Visible = true;
                _emblemPanel.Visible = false;
            }
            else
            {
                _picHeroPortrait.Image = null;
                _picHeroPortrait.Visible = false;
                _emblemPanel.Symbol = visual.Symbol;
                _emblemPanel.AccentColor = visual.AccentColor;
                _emblemPanel.Visible = true;
                _emblemPanel.Invalidate();
            }
            _portraitFrame.Invalidate();

            _lblSummaryName.Text = c.Name;
            _lblSummaryClassRole.Text = $"{c.ClassName}  •  {LanguageManager.GetText(visual.RoleKey)}";
            _lblSummaryClassRole.ForeColor = visual.AccentColor;

            _barHealth.Title = LanguageManager.GetText("ui.stat_hp");
            _barHealth.SetValue(c.MaxHealth, 250, $"{c.MaxHealth} / {c.MaxHealth}");

            _barArmor.Title = LanguageManager.GetText("ui.stat_armor");
            _barArmor.SetValue(c.Armor, 15, c.Armor == 0 ? LanguageManager.GetText("ui.unarmored") : $"{c.Armor}");

            _barAttack.Title = LanguageManager.GetText("ui.stat_attack");
            _barAttack.SetValue(c.AttackPower, 25, $"{c.AttackPower}");

            _barResource.Title = c.ResourceName;
            _barResource.BarColor = visual.ResourceColor;
            _barResource.SetValue(c.MaxResourceValue, 160, $"{c.ResourceValue} / {c.MaxResourceValue}");

            _abilityBox1.UpdateText(
                abilities.Length > 0 ? $"1. {abilities[0]}" : "1.",
                LanguageManager.GetText(visual.Ability1SummaryKey));
            _abilityBox2.UpdateText(
                abilities.Length > 1 ? $"2. {abilities[1]}" : "2.",
                LanguageManager.GetText(visual.Ability2SummaryKey));
            _passiveBox.UpdateText(
                $"✦ {LanguageManager.GetText(visual.PassiveTitleKey)}",
                LanguageManager.GetText(visual.PassiveDescKey));
        }

        private void SelectRival(CharacterType type)
        {
            _selectedRivalType = type;
            foreach (KeyValuePair<CharacterType, RivalButton> kvp in _rivalButtons)
            {
                kvp.Value.IsSelected = kvp.Key == type;
            }

            UpdateRivalSummary(type);
        }

        private void UpdateRivalSummary(CharacterType type)
        {
            if (_previewCharacters.TryGetValue(type, out Character? rival))
            {
                _lblRivalSummary.Text = LanguageManager.GetText(
                    "ui.selected_enemy", rival.Name, rival.MaxHealth, rival.Armor, rival.ResourceName, rival.MaxResourceValue);
            }
        }

        private void SelectMode(GameMode mode)
        {
            _selectedMode = mode;
            bool isSingle = mode == GameMode.SingleMatch;

            _cardSingleMatch.IsSelected = isSingle;
            _cardTournament.IsSelected = !isSingle;

            _rivalGrid.Enabled = isSingle;
            _tournamentInfoBox.Visible = !isSingle;
            _lblRivalSummary.Visible = isSingle;
            _lblRivalHeader.ForeColor = isSingle ? MedievalTheme.AntiqueGold : MedievalTheme.DisabledText;
            _rivalPanel.NormalBackground = isSingle ? MedievalTheme.LeatherCard : MedievalTheme.LeatherInactive;
            _rivalPanel.HoverBackground = _rivalPanel.NormalBackground;
            _rivalPanel.Invalidate();

            foreach (RivalButton btn in _rivalButtons.Values)
            {
                btn.Enabled = isSingle;
                btn.Invalidate();
            }
        }

        private void BtnEnterArena_Click(object? sender, EventArgs e)
        {
            string? customName = string.IsNullOrWhiteSpace(_txtPlayerName.Text)
                ? null
                : _txtPlayerName.Text.Trim();

            if (_selectedMode == GameMode.Tournament)
            {
                TournamentManager tournament = new();
                BattleManager firstBattle = tournament.StartNewGame(_selectedPlayerType, GameMode.Tournament, customName);
                PreparedTournamentManager = tournament;
                PreparedBattleManager = firstBattle;
            }
            else
            {
                Character player = CharacterFactory.Create(_selectedPlayerType, customName);
                Character rival = CharacterFactory.Create(_selectedRivalType, LanguageManager.GetText("enemy.prefix", _selectedRivalType));
                PreparedTournamentManager = null;
                PreparedBattleManager = new BattleManager(player, rival);
            }

            using ArenaForm arena = new(
                PreparedBattleManager,
                PreparedTournamentManager,
                _selectedPlayerType,
                _selectedRivalType,
                customName);
            Hide();
            arena.ShowDialog(this);
            Show();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LanguageManager.LanguageChanged -= OnLanguageChanged;
            base.OnFormClosed(e);
        }

        private sealed class HeroCardControl : Control
        {
            private string _name = string.Empty;
            private string _role = string.Empty;
            private string _miniStat = string.Empty;
            private string _symbol = "⚔";
            private Color _accent = MedievalTheme.AntiqueGold;
            private bool _isSelected;
            private bool _isHovered;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool IsSelected
            {
                get => _isSelected;
                set { if (_isSelected == value) return; _isSelected = value; Invalidate(); }
            }

            public HeroCardControl()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
                DoubleBuffered = true;
                BackColor = Color.Transparent;
                Cursor = Cursors.Hand;

                MouseEnter += (_, _) => { _isHovered = true; Invalidate(); };
                MouseLeave += (_, _) => { _isHovered = false; Invalidate(); };
            }

            public void UpdateInfo(string name, string role, string miniStat, string symbol, Color accent)
            {
                _name = name;
                _role = role;
                _miniStat = miniStat;
                _symbol = symbol;
                _accent = accent;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color fill = _isSelected
                    ? MedievalTheme.SelectedLeather
                    : (_isHovered ? MedievalTheme.ParchmentHover : MedievalTheme.LeatherCard);

                MedievalTheme.DrawDoubleAntiqueFrame(
                    e.Graphics,
                    ClientRectangle,
                    fill,
                    active: _isSelected || _isHovered,
                    drawGlow: _isSelected,
                    drawCornerDiamonds: true,
                    diamondRadius: 3.2F);

                int emblemSize = Math.Clamp(Height - 24, 30, 44);
                int emblemX = 14;
                int emblemY = (Height - emblemSize) / 2;
                RectangleF circle = new(emblemX, emblemY, emblemSize, emblemSize);

                using (SolidBrush bg = new(Color.FromArgb(46, _accent)))
                {
                    e.Graphics.FillEllipse(bg, circle);
                }
                using (Pen outer = new(_isSelected ? MedievalTheme.GoldBright : MedievalTheme.AntiqueGold, 1.6F))
                {
                    e.Graphics.DrawEllipse(outer, circle);
                }
                using (Font symFont = MedievalTheme.SymbolFont(Math.Max(11F, emblemSize * 0.36F)))
                {
                    TextRenderer.DrawText(e.Graphics, _symbol, symFont, Rectangle.Round(circle), _accent,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }

                int textX = emblemX + emblemSize + 12;
                int textW = Math.Max(40, Width - textX - 14);

                using Font nameFont = MedievalTheme.HeadingFont(10F, FontStyle.Bold);
                using Font roleFont = MedievalTheme.BodyFont(7.6F, FontStyle.Italic);
                using Font statFont = MedievalTheme.BodyFont(7.2F, FontStyle.Regular);

                int topH = TextRenderer.MeasureText(e.Graphics, "Ay", nameFont).Height;
                int botH = TextRenderer.MeasureText(e.Graphics, "Ay", statFont).Height;
                int totalH = topH + 2 + botH;
                int startY = (Height - totalH) / 2;

                Rectangle topRect = new(textX, startY, textW, topH);
                TextRenderer.DrawText(e.Graphics, _name, nameFont, topRect,
                    _isSelected ? MedievalTheme.GoldBright : MedievalTheme.IvoryText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                TextRenderer.DrawText(e.Graphics, _role, roleFont, topRect, _accent,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                Rectangle botRect = new(textX, startY + topH + 2, textW, botH);
                TextRenderer.DrawText(e.Graphics, _miniStat, statFont, botRect, MedievalTheme.StoneMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }

        private sealed class ChronicleTextBox : Control
        {
            private string _title = string.Empty;
            private string _body = string.Empty;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool ActiveBorder { get; set; }
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool DrawCornerDiamonds { get; set; }
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color TitleColor { get; set; } = MedievalTheme.IvoryText;
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color BodyColor { get; set; } = MedievalTheme.StoneMuted;

            public ChronicleTextBox()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
                DoubleBuffered = true;
                BackColor = Color.Transparent;
            }

            public void UpdateText(string title, string body)
            {
                _title = title;
                _body = body;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                MedievalTheme.DrawDoubleAntiqueFrame(
                    e.Graphics,
                    ClientRectangle,
                    MedievalTheme.ParchmentWell,
                    active: ActiveBorder,
                    drawGlow: false,
                    drawCornerDiamonds: DrawCornerDiamonds,
                    diamondRadius: 3F);

                int padX = 12;
                int padY = 6;
                int textW = Math.Max(40, Width - padX * 2);

                using Font titleFont = MedievalTheme.HeadingFont(8.4F, FontStyle.Bold);
                using Font bodyFont = MedievalTheme.BodyFont(7.4F, FontStyle.Regular);

                int titleH = TextRenderer.MeasureText(e.Graphics, "Ay", titleFont).Height;
                Rectangle titleRect = new(padX, padY, textW, titleH);
                TextRenderer.DrawText(e.Graphics, _title, titleFont, titleRect, TitleColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

                int bodyY = padY + titleH + 2;
                int bodyH = Math.Max(14, Height - bodyY - 5);
                Rectangle bodyRect = new(padX, bodyY, textW, bodyH);
                TextRenderer.DrawText(e.Graphics, _body, bodyFont, bodyRect, BodyColor,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            }
        }

        private sealed class DarkCardPanel : Panel
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color NormalBackground { get; set; } = MedievalTheme.LeatherCard;
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color HoverBackground { get; set; } = MedievalTheme.ParchmentHover;
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool ForceActiveFrame { get; set; }
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool DrawCornerDiamonds { get; set; } = true;

            public DarkCardPanel()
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
                    NormalBackground,
                    active: ForceActiveFrame,
                    drawGlow: false,
                    drawCornerDiamonds: DrawCornerDiamonds);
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
                int size = Math.Min(Width, Height) - 8;
                RectangleF circle = new((Width - size) / 2F, (Height - size) / 2F, size, size);

                using SolidBrush bg = new(Color.FromArgb(46, AccentColor));
                e.Graphics.FillEllipse(bg, circle);
                using Pen outer = new(MedievalTheme.AntiqueGold, 1.8F);
                e.Graphics.DrawEllipse(outer, circle);

                using Font font = MedievalTheme.SymbolFont(Math.Max(14F, size * 0.36F));
                TextRenderer.DrawText(e.Graphics, Symbol, font, ClientRectangle, AccentColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private sealed class StatBarControl : Control
        {
            private static readonly Font LabelFont = MedievalTheme.BodyFont(7.6F, FontStyle.Regular);
            private static readonly Font ValueFont = MedievalTheme.BodyFont(7.6F, FontStyle.Bold);

            private int _value;
            private int _max = 100;
            private string _valueText = string.Empty;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Title { get; set; } = string.Empty;
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color BarColor { get; set; } = MedievalTheme.AntiqueGold;

            public StatBarControl()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
                DoubleBuffered = true;
                BackColor = Color.Transparent;
            }

            public void SetValue(int value, int max, string valueText)
            {
                _value = value;
                _max = Math.Max(1, max);
                _valueText = valueText;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int textH = TextRenderer.MeasureText(e.Graphics, "Ay", LabelFont).Height;
                int barH = Math.Clamp(Height - textH - 5, 9, 14);
                int totalH = textH + 4 + barH;
                int startY = Math.Max(0, (Height - totalH) / 2);

                Rectangle topRect = new(0, startY, Width, textH);
                TextRenderer.DrawText(e.Graphics, Title, LabelFont, topRect, MedievalTheme.StoneMuted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(e.Graphics, _valueText, ValueFont, topRect, MedievalTheme.IvoryText,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                Rectangle barRect = new(0, startY + textH + 4, Math.Max(4, Width - 1), barH);
                using (SolidBrush bgBrush = new(MedievalTheme.ObsidianBg))
                {
                    e.Graphics.FillRectangle(bgBrush, barRect);
                }

                float ratio = Math.Clamp((float)_value / _max, 0F, 1F);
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

                using Pen border = new(MedievalTheme.BronzeDark, 1.2F);
                e.Graphics.DrawRectangle(border, barRect);
            }
        }

        private sealed class ModeCard : Control
        {
            private static readonly Font TitleFont = MedievalTheme.HeadingFont(9.2F, FontStyle.Bold);
            private static readonly Font DescFont = MedievalTheme.BodyFont(7.4F, FontStyle.Regular);

            private string _title = string.Empty;
            private string _description = string.Empty;
            private bool _isSelected;
            private bool _isHovered;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool IsSelected
            {
                get => _isSelected;
                set { _isSelected = value; Invalidate(); }
            }

            public ModeCard()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
                DoubleBuffered = true;
                BackColor = Color.Transparent;
                Cursor = Cursors.Hand;

                MouseEnter += (_, _) => { _isHovered = true; Invalidate(); };
                MouseLeave += (_, _) => { _isHovered = false; Invalidate(); };
            }

            public void UpdateText(string title, string description)
            {
                _title = title;
                _description = description;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Color fill = _isSelected
                    ? MedievalTheme.SelectedLeather
                    : (_isHovered ? MedievalTheme.ParchmentHover : MedievalTheme.LeatherCard);

                MedievalTheme.DrawDoubleAntiqueFrame(
                    e.Graphics,
                    ClientRectangle,
                    fill,
                    active: _isSelected || _isHovered,
                    drawGlow: _isSelected,
                    drawCornerDiamonds: true,
                    diamondRadius: 3F);

                int padTop = 8;
                int textLeft = 36;
                int textW = Math.Max(40, Width - textLeft - 12);
                int titleH = TextRenderer.MeasureText(e.Graphics, "Ay", TitleFont).Height;

                MedievalTheme.DrawDiamond(
                    e.Graphics,
                    19,
                    padTop + titleH / 2,
                    6F,
                    _isSelected ? MedievalTheme.GoldBright : MedievalTheme.ParchmentWell,
                    _isSelected ? MedievalTheme.AntiqueGold : MedievalTheme.BronzeDark);

                Rectangle titleRect = new(textLeft, padTop, textW, titleH);
                TextRenderer.DrawText(e.Graphics, _title, TitleFont, titleRect,
                    _isSelected ? MedievalTheme.GoldBright : MedievalTheme.IvoryText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                int descTop = padTop + titleH + 2;
                int descH = Math.Max(14, Height - descTop - 6);
                Rectangle descRect = new(textLeft, descTop, textW, descH);
                TextRenderer.DrawText(e.Graphics, _description, DescFont, descRect, MedievalTheme.StoneMuted,
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            }
        }

        private sealed class RivalButton : Button
        {
            private bool _isSelected;
            private bool _isHovered;

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool IsSelected
            {
                get => _isSelected;
                set { _isSelected = value; Invalidate(); }
            }

            public RivalButton()
            {
                FlatStyle = FlatStyle.Flat;
                FlatAppearance.BorderSize = 0;
                Cursor = Cursors.Hand;
                Font = MedievalTheme.BodyFont(7.8F, FontStyle.Bold);
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

                MouseEnter += (_, _) => { _isHovered = true; Invalidate(); };
                MouseLeave += (_, _) => { _isHovered = false; Invalidate(); };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(Parent?.BackColor ?? MedievalTheme.LeatherCard);

                Color baseFill = _isSelected ? MedievalTheme.CrimsonWax : MedievalTheme.ParchmentWell;
                Color hoverFill = _isSelected ? MedievalTheme.CrimsonHover : MedievalTheme.ParchmentHover;
                Color borderColor = _isSelected ? MedievalTheme.GoldBright : MedievalTheme.BronzeDark;

                MedievalTheme.DrawHeraldicButton(
                    e.Graphics, ClientRectangle, baseFill, hoverFill, MedievalTheme.CrimsonPressed,
                    borderColor, _isHovered, false, Enabled);

                Color textColor = !Enabled
                    ? MedievalTheme.DisabledText
                    : (_isSelected ? MedievalTheme.GoldBright : MedievalTheme.IvoryText);

                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private sealed class HeraldicButton : Button
        {
            private bool _hovered;
            private bool _pressed;

            public HeraldicButton()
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
                    e.Graphics, ClientRectangle, MedievalTheme.LeatherCard, MedievalTheme.ParchmentHover,
                    MedievalTheme.SelectedLeather, MedievalTheme.AntiqueGold, _hovered, _pressed, Enabled);

                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle,
                    _hovered ? MedievalTheme.GoldBright : MedievalTheme.AntiqueGold,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private sealed class SealButton : Button
        {
            private bool _isHovered;
            private bool _isPressed;

            public SealButton()
            {
                FlatStyle = FlatStyle.Flat;
                FlatAppearance.BorderSize = 0;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

                MouseEnter += (_, _) => { _isHovered = true; Invalidate(); };
                MouseLeave += (_, _) => { _isHovered = false; _isPressed = false; Invalidate(); };
                MouseDown += (_, _) => { _isPressed = true; Invalidate(); };
                MouseUp += (_, _) => { _isPressed = false; Invalidate(); };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(Parent?.BackColor ?? MedievalTheme.ObsidianBg);
                MedievalTheme.DrawHeraldicButton(
                    e.Graphics, ClientRectangle, MedievalTheme.CrimsonWax, MedievalTheme.CrimsonHover,
                    MedievalTheme.CrimsonPressed, MedievalTheme.AntiqueGold, _isHovered, _isPressed, Enabled);

                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle,
                    _isHovered ? MedievalTheme.GoldBright : MedievalTheme.IvoryText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
