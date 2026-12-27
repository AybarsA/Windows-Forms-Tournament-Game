using System.Drawing.Drawing2D;

namespace ProjeOyun
{
    internal static class MedievalTheme
    {

        public static readonly Color ObsidianBg = Color.FromArgb(22, 19, 16);

        public static readonly Color LeatherCard = Color.FromArgb(35, 30, 24);

        public static readonly Color LeatherInactive = Color.FromArgb(28, 24, 19);

        public static readonly Color ParchmentWell = Color.FromArgb(44, 36, 27);

        public static readonly Color ParchmentHover = Color.FromArgb(54, 43, 32);

        public static readonly Color SelectedLeather = Color.FromArgb(46, 37, 26);

        public static readonly Color AntiqueGold = Color.FromArgb(200, 155, 60);

        public static readonly Color GoldBright = Color.FromArgb(228, 186, 94);

        public static readonly Color BronzeDark = Color.FromArgb(107, 83, 44);

        public static readonly Color CrimsonWax = Color.FromArgb(110, 29, 27);

        public static readonly Color CrimsonHover = Color.FromArgb(139, 38, 34);

        public static readonly Color CrimsonPressed = Color.FromArgb(84, 21, 19);

        public static readonly Color IvoryText = Color.FromArgb(239, 229, 206);

        public static readonly Color StoneMuted = Color.FromArgb(181, 168, 143);

        public static readonly Color DisabledText = Color.FromArgb(120, 110, 92);

        public static readonly Color HpHigh = Color.FromArgb(46, 111, 64);
        public static readonly Color HpMid = Color.FromArgb(183, 121, 31);
        public static readonly Color HpLow = Color.FromArgb(192, 57, 43);
        public static readonly Color HpRubyDark = Color.FromArgb(142, 27, 27);

        public static readonly Color ResourceMana = Color.FromArgb(43, 95, 140);
        public static readonly Color ResourceRage = Color.FromArgb(192, 86, 33);
        public static readonly Color ResourceNature = Color.FromArgb(47, 122, 77);

        public static readonly Color LogDamage = Color.FromArgb(228, 110, 102);
        public static readonly Color LogHeal = Color.FromArgb(124, 204, 140);
        public static readonly Color LogRageCrit = Color.FromArgb(242, 186, 86);
        public static readonly Color LogSpellShield = Color.FromArgb(132, 184, 226);
        public static readonly Color LogDodgeMiss = Color.FromArgb(181, 168, 143);
        public static readonly Color LogSystem = Color.FromArgb(224, 180, 84);
        public static readonly Color LogDefault = Color.FromArgb(239, 229, 206);

        public static Font HeadingFont(float size, FontStyle style = FontStyle.Bold) =>
            new("Palatino Linotype", size, style, GraphicsUnit.Point);

        public static Font BodyFont(float size, FontStyle style = FontStyle.Regular) =>
            new("Georgia", size, style, GraphicsUnit.Point);

        public static Font SymbolFont(float size) =>
            new("Segoe UI Symbol", size, FontStyle.Bold, GraphicsUnit.Point);

        public static void DrawDoubleAntiqueFrame(
            Graphics g,
            Rectangle bounds,
            Color fillColor,
            bool active,
            bool drawGlow,
            bool drawCornerDiamonds = true,
            float diamondRadius = 3.5F)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle outerRect = new(2, 2, Math.Max(4, bounds.Width - 5), Math.Max(4, bounds.Height - 5));
            Rectangle innerRect = new(6, 6, Math.Max(2, bounds.Width - 13), Math.Max(2, bounds.Height - 13));

            if (active && drawGlow)
            {
                Rectangle glowRect = new(1, 1, Math.Max(4, bounds.Width - 3), Math.Max(4, bounds.Height - 3));
                using Pen glowPen = new(Color.FromArgb(80, GoldBright), 4F);
                g.DrawRectangle(glowPen, glowRect);
            }

            using (SolidBrush fill = new(fillColor))
            {
                g.FillRectangle(fill, outerRect);
            }

            Color outerColor = active ? AntiqueGold : BronzeDark;
            Color innerColor = active ? Color.FromArgb(205, GoldBright) : Color.FromArgb(135, AntiqueGold);

            using (Pen outerPen = new(outerColor, active ? 1.9F : 1.4F))
            {
                g.DrawRectangle(outerPen, outerRect);
            }

            if (innerRect.Width > 8 && innerRect.Height > 8)
            {
                using Pen innerPen = new(innerColor, 1F);
                g.DrawRectangle(innerPen, innerRect);
            }

            if (drawCornerDiamonds && bounds.Width > 26 && bounds.Height > 26)
            {
                Color diamondColor = active ? GoldBright : AntiqueGold;
                DrawDiamond(g, outerRect.Left, outerRect.Top, diamondRadius, diamondColor, fillColor);
                DrawDiamond(g, outerRect.Right, outerRect.Top, diamondRadius, diamondColor, fillColor);
                DrawDiamond(g, outerRect.Left, outerRect.Bottom, diamondRadius, diamondColor, fillColor);
                DrawDiamond(g, outerRect.Right, outerRect.Bottom, diamondRadius, diamondColor, fillColor);
            }
        }

        public static void DrawDiamond(Graphics g, float cx, float cy, float radius, Color fillColor, Color outlineColor)
        {
            PointF[] pts =
            [
                new(cx, cy - radius),
                new(cx + radius, cy),
                new(cx, cy + radius),
                new(cx - radius, cy)
            ];

            using (SolidBrush brush = new(fillColor))
            {
                g.FillPolygon(brush, pts);
            }

            using Pen pen = new(outlineColor, 0.9F);
            g.DrawPolygon(pen, pts);
        }

        public static void DrawTaperedDivider(Graphics g, Rectangle bounds, Color centerColor)
        {
            if (bounds.Width < 16 || bounds.Height < 4)
            {
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            int midY = bounds.Top + bounds.Height / 2;
            int midX = bounds.Left + bounds.Width / 2;
            float lineThickness = 1.6F;

            Rectangle leftRect = new(bounds.Left, midY - 1, Math.Max(1, midX - bounds.Left - 5), 2);
            if (leftRect.Width > 2)
            {
                using LinearGradientBrush leftBrush = new(leftRect, Color.FromArgb(0, centerColor), centerColor, LinearGradientMode.Horizontal);
                using Pen leftPen = new(leftBrush, lineThickness);
                g.DrawLine(leftPen, leftRect.Left, midY, leftRect.Right, midY);
            }

            Rectangle rightRect = new(midX + 5, midY - 1, Math.Max(1, bounds.Right - midX - 5), 2);
            if (rightRect.Width > 2)
            {
                using LinearGradientBrush rightBrush = new(rightRect, centerColor, Color.FromArgb(0, centerColor), LinearGradientMode.Horizontal);
                using Pen rightPen = new(rightBrush, lineThickness);
                g.DrawLine(rightPen, rightRect.Left, midY, rightRect.Right, midY);
            }

            DrawDiamond(g, midX, midY, 4F, GoldBright, ObsidianBg);
        }

        public static void DrawHeraldicButton(
            Graphics g,
            Rectangle bounds,
            Color baseFill,
            Color hoverFill,
            Color pressedFill,
            Color borderColor,
            bool hovered,
            bool pressed,
            bool enabled)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color fill;
            Color outer;
            Color inner;

            if (!enabled)
            {
                fill = LeatherInactive;
                outer = Color.FromArgb(62, 52, 38);
                inner = Color.FromArgb(48, 42, 32);
            }
            else if (pressed)
            {
                fill = pressedFill;
                outer = GoldBright;
                inner = AntiqueGold;
            }
            else if (hovered)
            {
                fill = hoverFill;
                outer = GoldBright;
                inner = GoldBright;
            }
            else
            {
                fill = baseFill;
                outer = borderColor;
                inner = Color.FromArgb(145, AntiqueGold);
            }

            if (hovered && enabled)
            {
                Rectangle glowRect = new(bounds.Left + 1, bounds.Top + 1, Math.Max(4, bounds.Width - 3), Math.Max(4, bounds.Height - 3));
                using Pen glowPen = new(Color.FromArgb(85, GoldBright), 3.6F);
                g.DrawRectangle(glowPen, glowRect);
            }

            Rectangle outerRect = new(bounds.Left + 2, bounds.Top + 2, Math.Max(4, bounds.Width - 5), Math.Max(4, bounds.Height - 5));
            using (SolidBrush brush = new(fill))
            {
                g.FillRectangle(brush, outerRect);
            }

            if (enabled)
            {
                using LinearGradientBrush sheen = new(
                    outerRect,
                    Color.FromArgb(hovered ? 38 : 22, GoldBright),
                    Color.FromArgb(35, Color.Black),
                    LinearGradientMode.Vertical);
                g.FillRectangle(sheen, outerRect);
            }

            using (Pen outerPen = new(outer, hovered && enabled ? 2F : 1.5F))
            {
                g.DrawRectangle(outerPen, outerRect);
            }

            Rectangle innerRect = new(bounds.Left + 5, bounds.Top + 5, Math.Max(2, bounds.Width - 11), Math.Max(2, bounds.Height - 11));
            if (innerRect.Width > 8 && innerRect.Height > 8)
            {
                using Pen innerPen = new(inner, 0.9F);
                g.DrawRectangle(innerPen, innerRect);
            }

            if (enabled && bounds.Width > 32 && bounds.Height > 24)
            {
                Color diamond = hovered ? GoldBright : AntiqueGold;
                DrawDiamond(g, outerRect.Left, outerRect.Top, 3F, diamond, ObsidianBg);
                DrawDiamond(g, outerRect.Right, outerRect.Top, 3F, diamond, ObsidianBg);
                DrawDiamond(g, outerRect.Left, outerRect.Bottom, 3F, diamond, ObsidianBg);
                DrawDiamond(g, outerRect.Right, outerRect.Bottom, 3F, diamond, ObsidianBg);
            }
        }

        public static void DrawVsCrest(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int cx = bounds.Left + bounds.Width / 2;
            int cy = bounds.Top + bounds.Height / 2;
            int halfW = Math.Min(bounds.Width / 2 - 4, 44);
            int halfH = Math.Min(bounds.Height / 2 - 4, 54);

            if (halfW < 14 || halfH < 18)
            {
                return;
            }

            PointF[] shieldOuter =
            [
                new(cx, cy - halfH),
                new(cx + halfW, cy - halfH * 0.62F),
                new(cx + halfW * 0.92F, cy + halfH * 0.24F),
                new(cx, cy + halfH),
                new(cx - halfW * 0.92F, cy + halfH * 0.24F),
                new(cx - halfW, cy - halfH * 0.62F)
            ];

            PointF[] shieldInner =
            [
                new(cx, cy - halfH + 5),
                new(cx + halfW - 5, cy - halfH * 0.62F + 4),
                new(cx + halfW * 0.92F - 5, cy + halfH * 0.24F - 2),
                new(cx, cy + halfH - 6),
                new(cx - halfW * 0.92F + 5, cy + halfH * 0.24F - 2),
                new(cx - halfW + 5, cy - halfH * 0.62F + 4)
            ];

            using (GraphicsPath path = new())
            {
                path.AddPolygon(shieldOuter);
                using PathGradientBrush pgb = new(path)
                {
                    CenterColor = CrimsonWax,
                    SurroundColors = [LeatherCard, LeatherInactive, ObsidianBg, LeatherInactive, LeatherCard, LeatherCard]
                };
                g.FillPath(pgb, path);
            }

            using (Pen outerPen = new(AntiqueGold, 2.2F))
            {
                g.DrawPolygon(outerPen, shieldOuter);
            }

            using (Pen innerPen = new(Color.FromArgb(165, GoldBright), 1F))
            {
                g.DrawPolygon(innerPen, shieldInner);
            }

            DrawDiamond(g, cx, cy - halfH, 3.5F, GoldBright, ObsidianBg);
            DrawDiamond(g, cx, cy + halfH, 3.5F, GoldBright, ObsidianBg);

            Rectangle textRect = new(cx - halfW, cy - halfH / 2 - 2, halfW * 2, halfH);
            using Font vsFont = HeadingFont(17F, FontStyle.Bold);
            TextRenderer.DrawText(
                g,
                "VS",
                vsFont,
                textRect,
                IvoryText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        public sealed class TaperedDividerControl : Control
        {
            public TaperedDividerControl()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
                DoubleBuffered = true;
                BackColor = Color.Transparent;
                Height = 12;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                DrawTaperedDivider(e.Graphics, ClientRectangle, AntiqueGold);
            }
        }

        public sealed class VsCrestControl : Control
        {
            public VsCrestControl()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
                DoubleBuffered = true;
                BackColor = Color.Transparent;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                DrawVsCrest(e.Graphics, ClientRectangle);
            }
        }
    }
}
