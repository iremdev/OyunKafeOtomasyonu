using System;
using System.Drawing;
using System.Reflection;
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

        public static void StyleButton(Button btn, ButtonVariant variant)
        {
            Color backColor;
            Color hoverColor;
            Color foreColor = TextPrimary;

            switch (variant)
            {
                case ButtonVariant.Primary:
                    backColor = AccentMint;
                    hoverColor = AccentMintHover;
                    foreColor = TextDark;
                    break;
                case ButtonVariant.Info:
                    backColor = AccentPurple;
                    hoverColor = AccentPurpleHover;
                    break;
                case ButtonVariant.Warning:
                    backColor = AccentAmber;
                    hoverColor = AccentAmberHover;
                    break;
                case ButtonVariant.Danger:
                    backColor = AccentDanger;
                    hoverColor = AccentDangerHover;
                    break;
                default:
                    backColor = SecondaryBtn;
                    hoverColor = SecondaryBtnHover;
                    break;
            }

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.FlatAppearance.MouseDownBackColor = backColor;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        public static void StyleSidebarButton(Button btn, bool isActive)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = isActive ? Color.FromArgb(30, 56, 62) : BgCard;
            btn.FlatAppearance.MouseDownBackColor = BgCardAlt;
            btn.BackColor = isActive ? Color.FromArgb(24, 48, 56) : Color.Transparent;
            btn.ForeColor = isActive ? AccentMint : TextSecondary;
            btn.Font = new Font("Segoe UI", 10F, isActive ? FontStyle.Bold : FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(18, 0, 10, 0);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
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
