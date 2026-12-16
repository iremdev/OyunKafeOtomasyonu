using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OyunKafeOtomasyon.Helpers
{
    /// <summary>
    /// Harici gorsel veya kutuphane kullanmadan System.Drawing (GDI+) ile
    /// koyu temaya uyumlu vektorel ikonlar, yuvarlatilmis kartlar ve cubuk grafikler cizer.
    /// </summary>
    public static class VisualDrawingHelper
    {
        public class BarChartItem
        {
            public string Label { get; set; }
            public double Value { get; set; }
            public string ValueText { get; set; }
        }

        public static GraphicsPath CreateRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            if (d <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawRoundedCardBackground(
            Graphics g,
            Rectangle bounds,
            Color fillColor,
            Color borderColor,
            Color topAccentColor,
            int borderWidth,
            int radius)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle cardRect = new Rectangle(bounds.X + 1, bounds.Y + 1, bounds.Width - 3, bounds.Height - 3);

            using (GraphicsPath path = CreateRoundedRectPath(cardRect, radius))
            using (SolidBrush fillBrush = new SolidBrush(fillColor))
            using (Pen borderPen = new Pen(borderColor, borderWidth))
            {
                g.FillPath(fillBrush, path);

                // Ust vurgu seridi
                g.SetClip(path);
                using (SolidBrush accentBrush = new SolidBrush(topAccentColor))
                {
                    g.FillRectangle(accentBrush, cardRect.X, cardRect.Y, cardRect.Width, 4);
                }
                g.ResetClip();

                g.DrawPath(borderPen, path);
            }
        }

        public static void DrawPillBadge(
            Graphics g,
            string text,
            Rectangle rect,
            Color backColor,
            Color foreColor,
            Font font)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = CreateRoundedRectPath(rect, rect.Height / 2))
            using (SolidBrush backBrush = new SolidBrush(backColor))
            using (SolidBrush textBrush = new SolidBrush(foreColor))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillPath(backBrush, path);
                g.DrawString(text, font, textBrush, rect, sf);
            }
        }

        /// <summary>
        /// Oyun turune gore GDI+ vektorel ikon cizer:
        /// PC -> Monitor, PS5 -> Gamepad, VR -> VR Gozluk, Simulator -> Direksiyon.
        /// </summary>
        public static void DrawGameTypeIcon(Graphics g, string turAdi, Rectangle area, Color accentColor)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            string tur = (turAdi ?? string.Empty).ToUpperInvariant();

            // Arka plan yumusak daire rozeti
            using (SolidBrush circleBg = new SolidBrush(Color.FromArgb(32, accentColor)))
            using (Pen circlePen = new Pen(Color.FromArgb(85, accentColor), 1.2f))
            {
                g.FillEllipse(circleBg, area);
                g.DrawEllipse(circlePen, area);
            }

            float cx = area.X + area.Width / 2f;
            float cy = area.Y + area.Height / 2f;

            using (Pen pen = new Pen(accentColor, 2f))
            using (SolidBrush brush = new SolidBrush(accentColor))
            {
                pen.LineJoin = LineJoin.Round;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                if (tur.Contains("VR") || tur.Contains("SANAL"))
                {
                    // VR Gozlugu
                    Rectangle visor = new Rectangle((int)(cx - 13), (int)(cy - 7), 26, 14);
                    using (GraphicsPath vp = CreateRoundedRectPath(visor, 4))
                    {
                        g.DrawPath(pen, vp);
                    }
                    // Burun boslugu ve lensler
                    g.DrawArc(pen, cx - 3.5f, cy + 3f, 7f, 6f, 180, 180);
                    g.FillEllipse(brush, cx - 9f, cy - 2.5f, 4.5f, 4.5f);
                    g.FillEllipse(brush, cx + 4.5f, cy - 2.5f, 4.5f, 4.5f);
                    // Kafa bandi cizgileri
                    g.DrawLine(pen, cx - 15f, cy, cx - 13f, cy);
                    g.DrawLine(pen, cx + 13f, cy, cx + 15f, cy);
                }
                else if (tur.Contains("PS") || tur.Contains("PLAYSTATION") || tur.Contains("KONSOL"))
                {
                    // Gamepad
                    Rectangle body = new Rectangle((int)(cx - 12), (int)(cy - 6), 24, 12);
                    using (GraphicsPath gp = CreateRoundedRectPath(body, 6))
                    {
                        g.DrawPath(pen, gp);
                    }
                    // Sol ve sag tutma kolu
                    g.DrawLine(pen, cx - 10f, cy + 4f, cx - 12.5f, cy + 10f);
                    g.DrawLine(pen, cx + 10f, cy + 4f, cx + 12.5f, cy + 10f);
                    // D-Pad (sol +)
                    g.DrawLine(pen, cx - 8f, cy, cx - 4f, cy);
                    g.DrawLine(pen, cx - 6f, cy - 2f, cx - 6f, cy + 2f);
                    // Sag aksiyon tuslari
                    g.FillEllipse(brush, cx + 4f, cy - 3f, 2.8f, 2.8f);
                    g.FillEllipse(brush, cx + 7.5f, cy - 0.5f, 2.8f, 2.8f);
                    g.FillEllipse(brush, cx + 4f, cy + 1.8f, 2.8f, 2.8f);
                }
                else if (tur.Contains("SİM") || tur.Contains("SIM") || tur.Contains("YARIŞ") || tur.Contains("YARIS"))
                {
                    // Yaris Direksiyonu
                    float r = 11.5f;
                    g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
                    // Ic gobek
                    g.DrawEllipse(pen, cx - 3.2f, cy - 3.2f, 6.4f, 6.4f);
                    // 3 kol
                    g.DrawLine(pen, cx - 10.5f, cy - 1f, cx - 3.2f, cy);
                    g.DrawLine(pen, cx + 10.5f, cy - 1f, cx + 3.2f, cy);
                    g.DrawLine(pen, cx, cy + 3.2f, cx, cy + 11f);
                    // Ust merkez yaris isareti
                    using (Pen markerPen = new Pen(ThemeHelper.AccentAmberHover, 2.4f))
                    {
                        g.DrawLine(markerPen, cx, cy - r - 1f, cx, cy - r + 2.5f);
                    }
                }
                else if (tur.Contains("PC") || tur.Contains("ESPOR") || tur.Contains("BİLGİSAYAR") || tur.Contains("BILGISAYAR"))
                {
                    // PC / Espor Monitor
                    Rectangle screen = new Rectangle((int)(cx - 12), (int)(cy - 10), 24, 16);
                    using (GraphicsPath mp = CreateRoundedRectPath(screen, 2))
                    {
                        g.DrawPath(pen, mp);
                    }
                    // Ekran ic seridi
                    using (Pen softPen = new Pen(Color.FromArgb(140, accentColor), 1.4f))
                    {
                        g.DrawLine(softPen, cx - 8f, cy - 5f, cx + 5f, cy - 5f);
                        g.DrawLine(softPen, cx - 8f, cy - 1f, cx + 2f, cy - 1f);
                    }
                    // Stand ve ayak
                    g.DrawLine(pen, cx, cy + 6f, cx, cy + 11f);
                    g.DrawLine(pen, cx - 7f, cy + 11f, cx + 7f, cy + 11f);
                }
                else
                {
                    // Eslesmeyen genel oyun turleri icin sade 5 koseli yildiz ikonu
                    PointF[] star = new PointF[10];
                    double outerR = 11.5;
                    double innerR = 5.0;
                    for (int i = 0; i < 10; i++)
                    {
                        double angle = -Math.PI / 2.0 + i * (Math.PI / 5.0);
                        double r = (i % 2 == 0) ? outerR : innerR;
                        star[i] = new PointF(
                            cx + (float)(Math.Cos(angle) * r),
                            cy + (float)(Math.Sin(angle) * r));
                    }
                    using (SolidBrush starFill = new SolidBrush(Color.FromArgb(65, accentColor)))
                    {
                        g.FillPolygon(starFill, star);
                    }
                    g.DrawPolygon(pen, star);
                }
            }
        }

        /// <summary>
        /// Kafe urun kategorisine gore GDI+ vektorel ikon cizer:
        /// Icecek -> Bardak/Pipet, Sicak Yemek -> Buharli Tabak, Atistirmalik -> Patates Kutusu, Tatli -> Pasta.
        /// </summary>
        public static void DrawProductCategoryIcon(Graphics g, string kategori, Rectangle area, Color accentColor)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            string kat = (kategori ?? string.Empty).ToUpperInvariant();

            using (SolidBrush circleBg = new SolidBrush(Color.FromArgb(32, accentColor)))
            using (Pen circlePen = new Pen(Color.FromArgb(85, accentColor), 1.2f))
            {
                g.FillEllipse(circleBg, area);
                g.DrawEllipse(circlePen, area);
            }

            float cx = area.X + area.Width / 2f;
            float cy = area.Y + area.Height / 2f;

            using (Pen pen = new Pen(accentColor, 2f))
            using (SolidBrush brush = new SolidBrush(accentColor))
            {
                pen.LineJoin = LineJoin.Round;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                if (kat.Contains("İÇECEK") || kat.Contains("ICECEK") || kat.Contains("KAHVE"))
                {
                    // Soguk / Enerji Icecek Bardagi + Pipet
                    PointF[] cup = new PointF[]
                    {
                        new PointF(cx - 8f, cy - 4f),
                        new PointF(cx + 8f, cy - 4f),
                        new PointF(cx + 5.5f, cy + 11f),
                        new PointF(cx - 5.5f, cy + 11f)
                    };
                    g.DrawPolygon(pen, cup);
                    // Kapak cizgisi
                    g.DrawLine(pen, cx - 9.5f, cy - 4f, cx + 9.5f, cy - 4f);
                    // Pipet
                    g.DrawLine(pen, cx + 1f, cy - 4f, cx + 3.5f, cy - 11f);
                    g.DrawLine(pen, cx + 3.5f, cy - 11f, cx + 8f, cy - 12f);
                    // Sivi seviyesi
                    using (Pen softPen = new Pen(Color.FromArgb(140, accentColor), 1.4f))
                    {
                        g.DrawLine(softPen, cx - 5.5f, cy + 2f, cx + 5.5f, cy + 2f);
                    }
                }
                else if (kat.Contains("YEMEK") || kat.Contains("SICAK") || kat.Contains("TOST"))
                {
                    // Sicak Yemek / Servis Kubbesi + Buhar
                    g.DrawArc(pen, cx - 11f, cy - 4f, 22f, 20f, 180, 180);
                    g.DrawLine(pen, cx - 13f, cy + 6f, cx + 13f, cy + 6f);
                    g.FillEllipse(brush, cx - 2f, cy - 7f, 4f, 4f);
                    // Buhar cizgileri
                    using (Pen steamPen = new Pen(Color.FromArgb(170, accentColor), 1.5f))
                    {
                        g.DrawLine(steamPen, cx - 5f, cy - 9f, cx - 4f, cy - 13f);
                        g.DrawLine(steamPen, cx + 5f, cy - 9f, cx + 4f, cy - 13f);
                    }
                }
                else if (kat.Contains("ATIŞTIR") || kat.Contains("ATISTIR"))
                {
                    // Atistirmalik / Patates Kutusu
                    PointF[] box = new PointF[]
                    {
                        new PointF(cx - 8f, cy - 2f),
                        new PointF(cx + 8f, cy - 2f),
                        new PointF(cx + 6f, cy + 11f),
                        new PointF(cx - 6f, cy + 11f)
                    };
                    g.DrawPolygon(pen, box);
                    // Cubuk atistirmaliklar
                    g.DrawLine(pen, cx - 5f, cy - 2f, cx - 6f, cy - 9f);
                    g.DrawLine(pen, cx - 1.5f, cy - 2f, cx - 1.5f, cy - 11f);
                    g.DrawLine(pen, cx + 2f, cy - 2f, cx + 2.5f, cy - 10f);
                    g.DrawLine(pen, cx + 5.5f, cy - 2f, cx + 6.5f, cy - 8f);
                }
                else if (kat.Contains("TATLI"))
                {
                    // Pasta Dilimi
                    PointF[] slice = new PointF[]
                    {
                        new PointF(cx - 10f, cy + 9f),
                        new PointF(cx + 10f, cy + 9f),
                        new PointF(cx + 10f, cy - 2f),
                        new PointF(cx - 10f, cy + 2f)
                    };
                    g.DrawPolygon(pen, slice);
                    g.DrawLine(pen, cx - 10f, cy + 2f, cx + 2f, cy - 9f);
                    g.DrawLine(pen, cx + 2f, cy - 9f, cx + 10f, cy - 2f);
                    g.FillEllipse(brush, cx + 0.5f, cy - 12f, 4f, 4f);
                }
                else
                {
                    // Genel Urun Kutusu
                    Rectangle box = new Rectangle((int)(cx - 9), (int)(cy - 8), 18, 16);
                    using (GraphicsPath bp = CreateRoundedRectPath(box, 3))
                    {
                        g.DrawPath(pen, bp);
                    }
                    g.DrawLine(pen, cx - 9f, cy - 2f, cx + 9f, cy - 2f);
                    g.DrawLine(pen, cx, cy - 8f, cx, cy + 8f);
                }
            }
        }

        /// <summary>
        /// Koyu temaya uyumlu sade ve okunakli GDI+ dikey cubuk grafik (bar chart) cizer.
        /// </summary>
        public static void DrawDarkBarChart(
            Graphics g,
            Rectangle bounds,
            string title,
            string subtitle,
            IList<BarChartItem> items,
            Color[] barPalette)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Kart arka plani
            DrawRoundedCardBackground(
                g,
                bounds,
                ThemeHelper.BgCardAlt,
                ThemeHelper.BorderColor,
                barPalette != null && barPalette.Length > 0 ? barPalette[0] : ThemeHelper.AccentMint,
                1,
                8);

            // Baslik ve alt baslik
            using (Font titleFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font subFont = new Font("Segoe UI", 8F, FontStyle.Regular))
            using (SolidBrush titleBrush = new SolidBrush(ThemeHelper.TextPrimary))
            using (SolidBrush subBrush = new SolidBrush(ThemeHelper.TextSecondary))
            {
                g.DrawString(title, titleFont, titleBrush, bounds.X + 14, bounds.Y + 12);
                g.DrawString(subtitle, subFont, subBrush, bounds.X + 15, bounds.Y + 31);
            }

            Rectangle plotArea = new Rectangle(
                bounds.X + 20,
                bounds.Y + 56,
                Math.Max(60, bounds.Width - 40),
                Math.Max(60, bounds.Height - 96));

            if (items == null || items.Count == 0)
            {
                using (Font emptyFont = new Font("Segoe UI", 9F, FontStyle.Italic))
                using (SolidBrush emptyBrush = new SolidBrush(ThemeHelper.TextSecondary))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("Grafik için henüz veri bulunmuyor.", emptyFont, emptyBrush, plotArea, sf);
                }
                return;
            }

            double maxVal = 0;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Value > maxVal) maxVal = items[i].Value;
            }
            if (maxVal <= 0) maxVal = 1;

            // Yatay klavuz cizgileri (3 adet)
            using (Pen gridPen = new Pen(Color.FromArgb(65, ThemeHelper.BorderColor), 1f))
            {
                gridPen.DashStyle = DashStyle.Dash;
                for (int step = 0; step <= 3; step++)
                {
                    int y = plotArea.Bottom - (int)(plotArea.Height * (step / 3.0));
                    g.DrawLine(gridPen, plotArea.Left, y, plotArea.Right, y);
                }
            }

            // Taban eksen cizgisi
            using (Pen axisPen = new Pen(ThemeHelper.BorderColor, 1.5f))
            {
                g.DrawLine(axisPen, plotArea.Left, plotArea.Bottom, plotArea.Right, plotArea.Bottom);
            }

            int count = items.Count;
            float slotWidth = (float)plotArea.Width / count;
            int barWidth = Math.Max(18, Math.Min(48, (int)(slotWidth * 0.56f)));

            using (Font valFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (Font lblFont = new Font("Segoe UI", 8F, FontStyle.Regular))
            using (SolidBrush valBrush = new SolidBrush(ThemeHelper.TextPrimary))
            using (SolidBrush lblBrush = new SolidBrush(ThemeHelper.TextSecondary))
            using (StringFormat centerFmt = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                for (int i = 0; i < count; i++)
                {
                    BarChartItem item = items[i];
                    Color barColor = (barPalette != null && barPalette.Length > 0)
                        ? barPalette[i % barPalette.Length]
                        : ThemeHelper.AccentMint;

                    int barHeight = (int)Math.Round((item.Value / maxVal) * (plotArea.Height - 18));
                    if (item.Value > 0 && barHeight < 6) barHeight = 6;

                    int barX = plotArea.Left + (int)(i * slotWidth + (slotWidth - barWidth) / 2f);
                    int barY = plotArea.Bottom - barHeight;

                    if (barHeight > 0)
                    {
                        Rectangle barRect = new Rectangle(barX, barY, barWidth, barHeight);
                        using (GraphicsPath barPath = CreateRoundedRectPath(barRect, 5))
                        using (LinearGradientBrush grad = new LinearGradientBrush(
                            barRect,
                            barColor,
                            Color.FromArgb(180, barColor),
                            LinearGradientMode.Vertical))
                        {
                            g.FillPath(grad, barPath);
                        }
                    }

                    // Cubuk ustu deger yazisi
                    RectangleF valRect = new RectangleF(
                        plotArea.Left + i * slotWidth,
                        Math.Max(plotArea.Top - 16, barY - 20),
                        slotWidth,
                        18);
                    string valText = string.IsNullOrEmpty(item.ValueText)
                        ? item.Value.ToString("0.##")
                        : item.ValueText;
                    g.DrawString(valText, valFont, valBrush, valRect, centerFmt);

                    // X ekseni kategori etiketi
                    RectangleF lblRect = new RectangleF(
                        plotArea.Left + i * slotWidth + 2,
                        plotArea.Bottom + 5,
                        slotWidth - 4,
                        24);
                    g.DrawString(item.Label ?? string.Empty, lblFont, lblBrush, lblRect, centerFmt);
                }
            }
        }
    }
}
