using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace OyunKafeOtomasyon.Helpers
{
    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Info,
        Warning,
        Danger
    }

    /// <summary>
    /// Oyun Kafe Otomasyonu koyu espor temasi renk paleti ve WinForms stil yardimcilari.
    /// </summary>
    public static class ThemeHelper
    {
        public static readonly Color BgDark = Color.FromArgb(18, 22, 33);          // #121621
        public static readonly Color BgSidebar = Color.FromArgb(14, 17, 26);       // #0E111A
        public static readonly Color BgHeader = Color.FromArgb(22, 27, 41);        // #161B29
        public static readonly Color BgCard = Color.FromArgb(27, 34, 50);          // #1B2232
        public static readonly Color BgCardAlt = Color.FromArgb(32, 40, 59);       // #20283B
        public static readonly Color BgInput = Color.FromArgb(37, 46, 66);         // #252E42
        public static readonly Color BorderColor = Color.FromArgb(49, 60, 84);     // #313C54

        public static readonly Color AccentMint = Color.FromArgb(0, 184, 148);     // #00B894
        public static readonly Color AccentMintHover = Color.FromArgb(0, 210, 167);// #00D2A7
        public static readonly Color AccentPurple = Color.FromArgb(108, 92, 231);  // #6C5CE7
        public static readonly Color AccentPurpleHover = Color.FromArgb(128, 114, 240);
        public static readonly Color AccentAmber = Color.FromArgb(217, 119, 6);    // #D97706
        public static readonly Color AccentAmberHover = Color.FromArgb(234, 138, 20);
        public static readonly Color AccentDanger = Color.FromArgb(214, 48, 49);   // #D63031
        public static readonly Color AccentDangerHover = Color.FromArgb(231, 76, 60);
        public static readonly Color SecondaryBtn = Color.FromArgb(45, 55, 78);    // #2D374E
        public static readonly Color SecondaryBtnHover = Color.FromArgb(60, 73, 102);

        public static readonly Color SelectionBg = Color.FromArgb(24, 78, 73);     // #184E49
        public static readonly Color TextPrimary = Color.FromArgb(245, 246, 250);  // #F5F6FA
        public static readonly Color TextSecondary = Color.FromArgb(164, 176, 190);// #A4B0BE
        public static readonly Color TextDark = Color.FromArgb(18, 22, 33);        // #121621

        private enum ModernButtonMode
        {
            Standard,
            Sidebar,
            TogglePill
        }

        private sealed class ModernButtonState
        {
            public ModernButtonMode Mode;
            public Color BaseBack;
            public Color HoverBack;
            public Color PressBack;
            public Color BaseBorder;
            public Color HoverBorder;
            public Color BaseFore;
            public Color HoverFore;
            public Color AccentColor;
            public bool IsActive;
            public int CornerRadius;
            public bool IsHovered;
            public bool IsPressed;
            public float HoverProgress;
            public float PressProgress;
            public Timer AnimTimer;
        }

        private static readonly ConditionalWeakTable<Button, ModernButtonState> ButtonStates =
            new ConditionalWeakTable<Button, ModernButtonState>();

        public static void StyleButton(Button btn, ButtonVariant variant)
        {
            Color baseBack;
            Color hoverBack;
            Color pressBack;
            Color baseBorder;
            Color hoverBorder;
            Color foreColor = Color.White;

            switch (variant)
            {
                case ButtonVariant.Primary:
                    // Ekle / Kaydet / Baglan: Dengeli koyu zumrut yesili + beyaz kalin metin
                    baseBack = Color.FromArgb(0, 150, 120);
                    hoverBack = Color.FromArgb(0, 180, 144);
                    pressBack = Color.FromArgb(0, 126, 100);
                    baseBorder = Color.FromArgb(0, 178, 142);
                    hoverBorder = Color.FromArgb(56, 224, 190);
                    break;
                case ButtonVariant.Warning:
                    // Guncelle: Kontrasti yuksek modern safir mavi + beyaz kalin metin
                    baseBack = Color.FromArgb(37, 99, 214);
                    hoverBack = Color.FromArgb(59, 125, 242);
                    pressBack = Color.FromArgb(29, 78, 182);
                    baseBorder = Color.FromArgb(62, 122, 232);
                    hoverBorder = Color.FromArgb(115, 166, 255);
                    break;
                case ButtonVariant.Info:
                    // Yenile / Bilgi: Modern koyu indigo-mor + beyaz kalin metin
                    baseBack = Color.FromArgb(90, 77, 206);
                    hoverBack = Color.FromArgb(110, 96, 232);
                    pressBack = Color.FromArgb(74, 62, 178);
                    baseBorder = Color.FromArgb(112, 98, 232);
                    hoverBorder = Color.FromArgb(152, 142, 248);
                    break;
                case ButtonVariant.Danger:
                    // Sil: Goz yormayan mat kirmizi + beyaz kalin metin
                    baseBack = Color.FromArgb(192, 57, 43);
                    hoverBack = Color.FromArgb(220, 74, 58);
                    pressBack = Color.FromArgb(158, 43, 32);
                    baseBorder = Color.FromArgb(214, 72, 58);
                    hoverBorder = Color.FromArgb(245, 118, 105);
                    break;
                default:
                    // Temizle / Iptal / Pasif Secim: Mat koyu arduvaz + ince cerceve
                    baseBack = Color.FromArgb(42, 52, 74);
                    hoverBack = Color.FromArgb(56, 69, 98);
                    pressBack = Color.FromArgb(34, 42, 60);
                    baseBorder = Color.FromArgb(66, 80, 112);
                    hoverBorder = Color.FromArgb(100, 120, 160);
                    foreColor = TextPrimary;
                    break;
            }

            ModernButtonState state = EnsureModernButton(btn);
            state.Mode = ModernButtonMode.Standard;
            state.BaseBack = baseBack;
            state.HoverBack = hoverBack;
            state.PressBack = pressBack;
            state.BaseBorder = baseBorder;
            state.HoverBorder = hoverBorder;
            state.BaseFore = foreColor;
            state.HoverFore = Color.White;
            state.AccentColor = hoverBorder;
            state.IsActive = false;
            state.CornerRadius = 9;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = baseBack;
            btn.ForeColor = foreColor;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Invalidate();
        }

        public static void StyleToggleButton(Button btn, bool isPrimaryActive)
        {
            Color accent = isPrimaryActive ? AccentMint : AccentPurpleHover;
            Color baseBack = Color.FromArgb(31, 41, 61);
            Color hoverBack = Color.FromArgb(42, 55, 82);
            Color pressBack = Color.FromArgb(24, 32, 48);

            ModernButtonState state = EnsureModernButton(btn);
            state.Mode = ModernButtonMode.TogglePill;
            state.BaseBack = baseBack;
            state.HoverBack = hoverBack;
            state.PressBack = pressBack;
            state.BaseBorder = Color.FromArgb(145, accent);
            state.HoverBorder = accent;
            state.BaseFore = TextPrimary;
            state.HoverFore = Color.White;
            state.AccentColor = accent;
            state.IsActive = isPrimaryActive;
            state.CornerRadius = 16;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = baseBack;
            btn.ForeColor = TextPrimary;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Font = new Font("Segoe UI", 8.6F, FontStyle.Bold);
            btn.Invalidate();
        }

        public static void StyleSidebarButton(Button btn, bool isActive)
        {
            ModernButtonState state = EnsureModernButton(btn);
            state.Mode = ModernButtonMode.Sidebar;
            state.BaseBack = isActive ? Color.FromArgb(22, 46, 54) : BgSidebar;
            state.HoverBack = isActive ? Color.FromArgb(28, 58, 68) : Color.FromArgb(24, 31, 46);
            state.PressBack = Color.FromArgb(20, 38, 48);
            state.BaseBorder = isActive ? Color.FromArgb(55, 0, 184, 148) : Color.Transparent;
            state.HoverBorder = isActive ? Color.FromArgb(110, 0, 210, 167) : Color.FromArgb(45, 56, 78);
            state.BaseFore = isActive ? AccentMintHover : TextSecondary;
            state.HoverFore = isActive ? Color.White : TextPrimary;
            state.AccentColor = AccentMintHover;
            state.IsActive = isActive;
            state.CornerRadius = 8;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = state.BaseBack;
            btn.ForeColor = state.BaseFore;
            btn.Font = new Font("Segoe UI", 9.8F, isActive ? FontStyle.Bold : FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(18, 0, 10, 0);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Invalidate();
        }

        public static void StyleSidebarExitButton(Button btn)
        {
            ModernButtonState state = EnsureModernButton(btn);
            state.Mode = ModernButtonMode.Sidebar;
            state.BaseBack = BgSidebar;
            state.HoverBack = Color.FromArgb(52, 24, 32);
            state.PressBack = Color.FromArgb(68, 28, 36);
            state.BaseBorder = Color.Transparent;
            state.HoverBorder = Color.FromArgb(130, 231, 76, 60);
            state.BaseFore = Color.FromArgb(238, 106, 94);
            state.HoverFore = Color.White;
            state.AccentColor = AccentDangerHover;
            state.IsActive = false;
            state.CornerRadius = 8;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = BgSidebar;
            btn.ForeColor = state.BaseFore;
            btn.Font = new Font("Segoe UI", 9.8F, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(18, 0, 10, 0);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Invalidate();
        }

        private static ModernButtonState EnsureModernButton(Button btn)
        {
            ModernButtonState existing;
            if (ButtonStates.TryGetValue(btn, out existing))
            {
                return existing;
            }

            ModernButtonState state = new ModernButtonState
            {
                CornerRadius = 9,
                AnimTimer = new Timer { Interval = 15 }
            };

            state.AnimTimer.Tick += (s, e) =>
            {
                float targetHover = state.IsHovered ? 1f : 0f;
                float targetPress = state.IsPressed ? 1f : 0f;
                bool changed = false;

                if (Math.Abs(state.HoverProgress - targetHover) > 0.01f)
                {
                    state.HoverProgress = MoveTowards(state.HoverProgress, targetHover, 0.22f);
                    changed = true;
                }
                else
                {
                    state.HoverProgress = targetHover;
                }

                if (Math.Abs(state.PressProgress - targetPress) > 0.01f)
                {
                    state.PressProgress = MoveTowards(state.PressProgress, targetPress, 0.35f);
                    changed = true;
                }
                else
                {
                    state.PressProgress = targetPress;
                }

                if (changed && !btn.IsDisposed)
                {
                    btn.Invalidate();
                }

                if (Math.Abs(state.HoverProgress - targetHover) <= 0.01f &&
                    Math.Abs(state.PressProgress - targetPress) <= 0.01f)
                {
                    state.AnimTimer.Stop();
                }
            };

            ButtonStates.Add(btn, state);
            EnableDoubleBuffering(btn);

            btn.MouseEnter += (s, e) =>
            {
                state.IsHovered = true;
                if (!state.AnimTimer.Enabled) state.AnimTimer.Start();
            };
            btn.MouseLeave += (s, e) =>
            {
                state.IsHovered = false;
                state.IsPressed = false;
                if (!state.AnimTimer.Enabled) state.AnimTimer.Start();
            };
            btn.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    state.IsPressed = true;
                    if (!state.AnimTimer.Enabled) state.AnimTimer.Start();
                }
            };
            btn.MouseUp += (s, e) =>
            {
                state.IsPressed = false;
                if (!state.AnimTimer.Enabled) state.AnimTimer.Start();
            };
            btn.EnabledChanged += (s, e) => btn.Invalidate();
            btn.TextChanged += (s, e) => btn.Invalidate();
            btn.Disposed += (s, e) =>
            {
                if (state.AnimTimer != null)
                {
                    state.AnimTimer.Stop();
                    state.AnimTimer.Dispose();
                    state.AnimTimer = null;
                }
            };
            btn.Paint += ModernButton_Paint;

            return state;
        }

        private static void ModernButton_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            ModernButtonState state;
            if (btn == null || !ButtonStates.TryGetValue(btn, out state))
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color parentBg = GetEffectiveParentBackColor(btn);
            g.Clear(parentBg);

            Color fillColor;
            Color borderColor;
            Color textColor;

            if (!btn.Enabled)
            {
                fillColor = Color.FromArgb(40, 48, 66);
                borderColor = Color.FromArgb(55, 65, 88);
                textColor = TextSecondary;
            }
            else
            {
                fillColor = LerpColor(state.BaseBack, state.HoverBack, state.HoverProgress);
                fillColor = LerpColor(fillColor, state.PressBack, state.PressProgress);

                borderColor = LerpColor(state.BaseBorder, state.HoverBorder, state.HoverProgress);
                textColor = LerpColor(state.BaseFore, state.HoverFore, state.HoverProgress);
            }

            if (state.Mode == ModernButtonMode.Sidebar)
            {
                DrawSidebarButton(g, btn, state, fillColor, borderColor, textColor);
                return;
            }

            if (state.Mode == ModernButtonMode.TogglePill)
            {
                DrawTogglePillButton(g, btn, state, fillColor, borderColor, textColor);
                return;
            }

            DrawStandardRoundedButton(g, btn, state, fillColor, borderColor, textColor);
        }

        private static void DrawStandardRoundedButton(
            Graphics g,
            Button btn,
            ModernButtonState state,
            Color fillColor,
            Color borderColor,
            Color textColor)
        {
            Rectangle rect = new Rectangle(1, 1, Math.Max(4, btn.Width - 3), Math.Max(4, btn.Height - 3));
            int radius = Math.Min(state.CornerRadius, Math.Min(rect.Width, rect.Height) / 2);

            using (GraphicsPath path = VisualDrawingHelper.CreateRoundedRectPath(rect, radius))
            {
                Color topGrad = AdjustBrightness(fillColor, 1.08f);
                Color botGrad = AdjustBrightness(fillColor, 0.94f);
                using (LinearGradientBrush grad = new LinearGradientBrush(rect, topGrad, botGrad, LinearGradientMode.Vertical))
                {
                    g.FillPath(grad, path);
                }

                // Hover sirasinda yumusak parlama ust cizgisi
                if (btn.Enabled && state.HoverProgress > 0.05f)
                {
                    int alpha = (int)(55 * state.HoverProgress);
                    using (Pen glowPen = new Pen(Color.FromArgb(alpha, Color.White), 1f))
                    {
                        g.DrawLine(glowPen, rect.X + radius, rect.Y + 1, rect.Right - radius, rect.Y + 1);
                    }
                }

                using (Pen borderPen = new Pen(borderColor, state.HoverProgress > 0.2f ? 1.4f : 1f))
                {
                    g.DrawPath(borderPen, path);
                }
            }

            bool isLeftAligned =
                btn.TextAlign == ContentAlignment.MiddleLeft ||
                btn.TextAlign == ContentAlignment.TopLeft ||
                btn.TextAlign == ContentAlignment.BottomLeft;

            Rectangle textRect = isLeftAligned
                ? new Rectangle(rect.X + 12, rect.Y, Math.Max(4, rect.Width - 18), rect.Height)
                : new Rectangle(rect.X + 6, rect.Y, Math.Max(4, rect.Width - 12), rect.Height);

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            flags |= isLeftAligned ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;

            TextRenderer.DrawText(g, btn.Text, btn.Font, textRect, textColor, flags);
        }

        private static void DrawTogglePillButton(
            Graphics g,
            Button btn,
            ModernButtonState state,
            Color fillColor,
            Color borderColor,
            Color textColor)
        {
            Rectangle rect = new Rectangle(1, 1, Math.Max(4, btn.Width - 3), Math.Max(4, btn.Height - 3));
            int radius = rect.Height / 2;

            using (GraphicsPath path = VisualDrawingHelper.CreateRoundedRectPath(rect, radius))
            using (SolidBrush fillBrush = new SolidBrush(fillColor))
            using (Pen borderPen = new Pen(borderColor, 1.4f))
            {
                g.FillPath(fillBrush, path);
                g.DrawPath(borderPen, path);
            }

            // Sol ic kisimda kucuk modern toggle gostergesi (mini hap + nokta)
            int indW = 16;
            int indH = 10;
            int indX = rect.X + 11;
            int indY = rect.Y + (rect.Height - indH) / 2;
            Rectangle trackRect = new Rectangle(indX, indY, indW, indH);
            using (GraphicsPath trackPath = VisualDrawingHelper.CreateRoundedRectPath(trackRect, indH / 2))
            using (SolidBrush trackBrush = new SolidBrush(Color.FromArgb(75, state.AccentColor)))
            using (SolidBrush knobBrush = new SolidBrush(state.AccentColor))
            {
                g.FillPath(trackBrush, trackPath);
                int knobX = state.IsActive ? (indX + indW - 8) : (indX + 2);
                g.FillEllipse(knobBrush, knobX, indY + 2, 6, 6);
            }

            Rectangle textRect = new Rectangle(indX + indW + 4, rect.Y, Math.Max(4, rect.Width - (indX + indW + 12)), rect.Height);
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(g, btn.Text, btn.Font, textRect, textColor, flags);
        }

        private static void DrawSidebarButton(
            Graphics g,
            Button btn,
            ModernButtonState state,
            Color fillColor,
            Color borderColor,
            Color textColor)
        {
            Rectangle rect = new Rectangle(10, 3, Math.Max(4, btn.Width - 20), Math.Max(4, btn.Height - 6));

            if (state.IsActive || state.HoverProgress > 0.02f || state.PressProgress > 0.02f)
            {
                using (GraphicsPath path = VisualDrawingHelper.CreateRoundedRectPath(rect, state.CornerRadius))
                using (SolidBrush fillBrush = new SolidBrush(fillColor))
                {
                    g.FillPath(fillBrush, path);
                    if (borderColor.A > 0)
                    {
                        using (Pen borderPen = new Pen(borderColor, 1f))
                        {
                            g.DrawPath(borderPen, path);
                        }
                    }
                }
            }

            // Aktif secili sekmenin solunda ince neon vurgu cizgisi
            if (state.IsActive)
            {
                Rectangle indicator = new Rectangle(3, 9, 4, Math.Max(8, btn.Height - 18));
                using (GraphicsPath indPath = VisualDrawingHelper.CreateRoundedRectPath(indicator, 2))
                using (SolidBrush indBrush = new SolidBrush(state.AccentColor))
                {
                    g.FillPath(indBrush, indPath);
                }
            }

            Rectangle textRect = new Rectangle(24, 0, Math.Max(4, btn.Width - 34), btn.Height);
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(g, btn.Text, btn.Font, textRect, textColor, flags);
        }

        private static Color GetEffectiveParentBackColor(Control ctrl)
        {
            Control current = ctrl.Parent;
            while (current != null)
            {
                if (current.BackColor != Color.Transparent && current.BackColor.A > 0)
                {
                    return current.BackColor;
                }
                current = current.Parent;
            }
            return BgDark;
        }

        private static float MoveTowards(float current, float target, float maxDelta)
        {
            if (Math.Abs(target - current) <= maxDelta) return target;
            return current + Math.Sign(target - current) * maxDelta;
        }

        private static Color LerpColor(Color from, Color to, float t)
        {
            if (t <= 0f) return from;
            if (t >= 1f) return to;
            int a = (int)Math.Round(from.A + (to.A - from.A) * t);
            int r = (int)Math.Round(from.R + (to.R - from.R) * t);
            int gr = (int)Math.Round(from.G + (to.G - from.G) * t);
            int b = (int)Math.Round(from.B + (to.B - from.B) * t);
            return Color.FromArgb(a, r, gr, b);
        }

        private static Color AdjustBrightness(Color color, float factor)
        {
            int r = Math.Max(0, Math.Min(255, (int)Math.Round(color.R * factor)));
            int g = Math.Max(0, Math.Min(255, (int)Math.Round(color.G * factor)));
            int b = Math.Max(0, Math.Min(255, (int)Math.Round(color.B * factor)));
            return Color.FromArgb(color.A, r, g, b);
        }

        public static void StyleInput(Control ctrl)
        {
            ctrl.BackColor = BgInput;
            ctrl.ForeColor = TextPrimary;
            ctrl.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            TextBoxBase txt = ctrl as TextBoxBase;
            if (txt != null)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
            }

            ComboBox cmb = ctrl as ComboBox;
            if (cmb != null)
            {
                cmb.FlatStyle = FlatStyle.Flat;
            }
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = BgCard;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BorderColor;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = BgHeader,
                ForeColor = AccentMint,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 8, 0),
                SelectionBackColor = BgHeader,
                SelectionForeColor = AccentMint
            };

            dgv.RowTemplate.Height = 36;
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = BgCard,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                SelectionBackColor = SelectionBg,
                SelectionForeColor = Color.White,
                Padding = new Padding(10, 0, 8, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = BgCardAlt,
                ForeColor = TextPrimary,
                SelectionBackColor = SelectionBg,
                SelectionForeColor = Color.White,
                Padding = new Padding(10, 0, 8, 0)
            };

            EnableDoubleBuffering(dgv);
        }

        public static void EnableDoubleBuffering(Control control)
        {
            try
            {
                PropertyInfo prop = typeof(Control).GetProperty(
                    "DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                if (prop != null)
                {
                    prop.SetValue(control, true, null);
                }
            }
            catch
            {
                // Reflection desteklenmeyen ortamlarda sessizce devam et
            }
        }

        public static Panel CreatePlaceholderView(string moduleTitle, string description, string phaseInfo)
        {
            Panel container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BgDark,
                Padding = new Padding(32)
            };

            Panel card = new Panel
            {
                Size = new Size(560, 230),
                BackColor = BgCard,
                Padding = new Padding(28)
            };

            Panel accentBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = AccentPurple
            };

            Label lblBadge = new Label
            {
                Text = phaseInfo.ToUpperInvariant(),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = AccentMint,
                Location = new Point(28, 28)
            };

            Label lblTitle = new Label
            {
                Text = moduleTitle,
                AutoSize = true,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = TextPrimary,
                Location = new Point(26, 56)
            };

            Label lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = TextSecondary,
                Location = new Point(28, 102),
                Size = new Size(500, 95)
            };

            card.Controls.Add(lblDesc);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblBadge);
            card.Controls.Add(accentBar);

            container.Controls.Add(card);
            container.Resize += (s, e) =>
            {
                card.Location = new Point(
                    Math.Max(20, (container.ClientSize.Width - card.Width) / 2),
                    Math.Max(20, (container.ClientSize.Height - card.Height) / 2));
            };

            return container;
        }
    }
}
