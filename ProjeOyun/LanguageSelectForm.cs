using ProjeOyun.Business.Services;

namespace ProjeOyun
{
    public partial class LanguageSelectForm : Form
    {
        public LanguageSelectForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            BuildLayout();
        }

        private void BuildLayout()
        {
            TableLayoutPanel root = new()
            {
                Dock = DockStyle.Fill,
                BackColor = MedievalTheme.ObsidianBg,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(44, 30, 44, 28)
            };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel header = new()
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                ColumnCount = 1,
                RowCount = 3
            };
            header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            header.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));

            Label lblTitle = new()
            {
                Text = "RPG ARENA",
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = MedievalTheme.HeadingFont(26F, FontStyle.Bold),
                ForeColor = MedievalTheme.AntiqueGold,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 4)
            };
            Label lblSubtitle = new()
            {
                Text = "Dil Seçin  •  Select Language",
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = MedievalTheme.BodyFont(11F, FontStyle.Italic),
                ForeColor = MedievalTheme.StoneMuted,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 2, 0, 6)
            };
            MedievalTheme.TaperedDividerControl divider = new()
            {
                Dock = DockStyle.Fill
            };

            header.Controls.Add(lblTitle, 0, 0);
            header.Controls.Add(lblSubtitle, 0, 1);
            header.Controls.Add(divider, 0, 2);

            TableLayoutPanel cards = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 20, 0, 14)
            };
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            LanguageCard trCard = new("TR", "TÜRKÇE", "Oyunu Türkçe olarak başlat")
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 8, 14, 8)
            };
            trCard.Click += (_, _) => OpenHeroSelect(LanguageManager.Turkish);

            LanguageCard enCard = new("EN", "ENGLISH", "Start the game in English")
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(14, 8, 0, 8)
            };
            enCard.Click += (_, _) => OpenHeroSelect(LanguageManager.English);

            cards.Controls.Add(trCard, 0, 0);
            cards.Controls.Add(enCard, 1, 0);

            Label lblHint = new()
            {
                Text = "Dili oyun içinde sağ üstteki TR | EN mühründen istediğiniz zaman değiştirebilirsiniz.\nYou can switch the language anytime using the TR | EN button.",
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = MedievalTheme.BodyFont(8.8F, FontStyle.Italic),
                ForeColor = MedievalTheme.StoneMuted,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(0, 6, 0, 0)
            };

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(cards, 0, 1);
            root.Controls.Add(lblHint, 0, 2);
            Controls.Add(root);
        }

        private void OpenHeroSelect(string language)
        {
            LanguageManager.SetLanguage(language);

            Hide();
            using CharacterSelectForm selectForm = new();
            selectForm.ShowDialog(this);
            Close();
        }

        private sealed class LanguageCard : Panel
        {
            private readonly string _code;
            private readonly string _title;
            private readonly string _subtitle;
            private bool _hovered;

            public LanguageCard(string code, string title, string subtitle)
            {
                _code = code;
                _title = title;
                _subtitle = subtitle;
                DoubleBuffered = true;
                BackColor = Color.Transparent;
                Cursor = Cursors.Hand;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

                MouseEnter += (_, _) => { _hovered = true; Invalidate(); };
                MouseLeave += (_, _) => { _hovered = false; Invalidate(); };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Color fill = _hovered ? MedievalTheme.ParchmentHover : MedievalTheme.LeatherCard;
                MedievalTheme.DrawDoubleAntiqueFrame(e.Graphics, ClientRectangle, fill, active: _hovered, drawGlow: _hovered, diamondRadius: 4F);

                Rectangle badge = new((Width - 84) / 2, 30, 84, 46);
                MedievalTheme.DrawHeraldicButton(
                    e.Graphics,
                    badge,
                    MedievalTheme.CrimsonWax,
                    MedievalTheme.CrimsonHover,
                    MedievalTheme.CrimsonPressed,
                    MedievalTheme.AntiqueGold,
                    _hovered,
                    false,
                    true);

                using Font codeFont = MedievalTheme.HeadingFont(15.5F, FontStyle.Bold);
                TextRenderer.DrawText(e.Graphics, _code, codeFont, badge, MedievalTheme.IvoryText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                Rectangle titleRect = new(14, 92, Width - 28, 34);
                using Font titleFont = MedievalTheme.HeadingFont(14.5F, FontStyle.Bold);
                TextRenderer.DrawText(e.Graphics, _title, titleFont, titleRect,
                    _hovered ? MedievalTheme.GoldBright : MedievalTheme.IvoryText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                Rectangle subRect = new(18, 128, Width - 36, 42);
                using Font subFont = MedievalTheme.BodyFont(9.4F, FontStyle.Italic);
                TextRenderer.DrawText(e.Graphics, _subtitle, subFont, subRect, MedievalTheme.StoneMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak);
            }
        }
    }
}
