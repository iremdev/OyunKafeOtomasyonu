using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon.Controls
{
    public partial class UcDashboard : UserControl
    {
        public event EventHandler TumLoglariGorIstendi;
        public event EventHandler MasaYonetimiIstendi;

        private sealed class AktiviteKaydi
        {
            public string UrunAdi;
            public string IslemTipi;
            public string Aciklama;
            public DateTime Tarih;
        }

        private sealed class GelirNoktasi
        {
            public string Etiket;
            public decimal Tutar;
        }

        private sealed class OyunTuruSiralama
        {
            public string TurAdi;
            public int ToplamSaat;
            public int OturumSayisi;
            public decimal ToplamGelir;
        }

        // Koyu mor / lacivert neon tema paleti (UcDashboard ozel)
        private static readonly Color NeonPurple = Color.FromArgb(148, 108, 255);
        private static readonly Color NeonPurpleSoft = Color.FromArgb(108, 92, 231);
        private static readonly Color NeonMint = Color.FromArgb(0, 210, 167);
        private static readonly Color NeonBlue = Color.FromArgb(72, 149, 255);
        private static readonly Color NeonAmber = Color.FromArgb(245, 158, 11);
        private static readonly Color NeonCoral = Color.FromArgb(244, 63, 94);
        private static readonly Color CardGradTop = Color.FromArgb(30, 34, 62);
        private static readonly Color CardGradBot = Color.FromArgb(20, 23, 44);
        private static readonly Color CardBorderNeon = Color.FromArgb(78, 118, 96, 238);

        // Gercek veritabani KPI verileri
        private decimal _toplamGelir = 0m;
        private int _toplamMusteri = 0;
        private int _vipMusteri = 0;
        private int _toplamMasa = 0;
        private int _aktifMasa = 0;
        private int _musaitMasa = 0;
        private int _toplamOturum = 0;
        private int _kritikStok = 0;
        private int _toplamLog = 0;

        private readonly List<AktiviteKaydi> _sonAktiviteler = new List<AktiviteKaydi>();
        private readonly List<GelirNoktasi> _gelirNoktalari = new List<GelirNoktasi>();
        private readonly List<OyunTuruSiralama> _oyunTurleri = new List<OyunTuruSiralama>();
        private string _gelirGrafikAltBaslik = "Table_Oturumlar • Gerçek Gelir Akışı";

        public UcDashboard()
        {
            InitializeComponent();
            StilVeBufferAyarla();
        }

        private void StilVeBufferAyarla()
        {
            ThemeHelper.StyleButton(btn_yenile, ButtonVariant.Info);

            // Tum ozel cizimli panellerde titreme onleme (DoubleBuffered = true)
            Control[] cizimliPaneller = new Control[]
            {
                this,
                pnl_root,
                pnl_saat_rozet,
                pnl_kpi_gelir,
                pnl_kpi_musteri,
                pnl_kpi_masa,
                pnl_kpi_oturum,
                pnl_masalar_card,
                flp_masalar,
                pnl_aktivite_card,
                pnl_aktivite_liste,
                pnl_gelir_grafik,
                pnl_oyun_turleri
            };

            for (int i = 0; i < cizimliPaneller.Length; i++)
            {
                ThemeHelper.EnableDoubleBuffering(cizimliPaneller[i]);
            }

            pnl_welcome.Resize += (s, e) => UstSatirHizala();
            pnl_masalar_header.Resize += (s, e) => HeaderLinkleriHizala();
            pnl_aktivite_header.Resize += (s, e) => HeaderLinkleriHizala();

            pnl_kpi_gelir.Resize += (s, e) => pnl_kpi_gelir.Invalidate();
            pnl_kpi_musteri.Resize += (s, e) => pnl_kpi_musteri.Invalidate();
            pnl_kpi_masa.Resize += (s, e) => pnl_kpi_masa.Invalidate();
            pnl_kpi_oturum.Resize += (s, e) => pnl_kpi_oturum.Invalidate();
            pnl_masalar_card.Resize += (s, e) => pnl_masalar_card.Invalidate();
            pnl_aktivite_card.Resize += (s, e) => pnl_aktivite_card.Invalidate();
            pnl_aktivite_liste.Resize += (s, e) => pnl_aktivite_liste.Invalidate();
            pnl_gelir_grafik.Resize += (s, e) => pnl_gelir_grafik.Invalidate();
            pnl_oyun_turleri.Resize += (s, e) => pnl_oyun_turleri.Invalidate();
        }

        private void UstSatirHizala()
        {
            if (pnl_welcome == null || btn_yenile == null || pnl_saat_rozet == null) return;

            int sag = pnl_welcome.ClientSize.Width - 6;
            btn_yenile.Location = new Point(Math.Max(520, sag - btn_yenile.Width), 14);
            pnl_saat_rozet.Location = new Point(Math.Max(260, btn_yenile.Left - pnl_saat_rozet.Width - 10), 13);
        }

        private void HeaderLinkleriHizala()
        {
            if (pnl_masalar_header != null && lbl_masalar_yonet != null)
            {
                lbl_masalar_yonet.Location = new Point(
                    Math.Max(180, pnl_masalar_header.ClientSize.Width - lbl_masalar_yonet.Width - 2),
                    7);
            }

            if (pnl_aktivite_header != null && lbl_tumunu_gor != null)
            {
                lbl_tumunu_gor.Location = new Point(
                    Math.Max(150, pnl_aktivite_header.ClientSize.Width - lbl_tumunu_gor.Width - 2),
                    7);
            }
        }

        private void UcDashboard_Load(object sender, EventArgs e)
        {
            UstSatirHizala();
            HeaderLinkleriHizala();

            if (this.DesignMode) return;

            tmr_canli_saat.Start();
            VerileriYenile();
        }

        private void tmr_canli_saat_Tick(object sender, EventArgs e)
        {
            pnl_saat_rozet.Invalidate();
        }

        public void VerileriYenile()
        {
            GenelOzetiYukle();
            MasalariYukle();
            SonAktiviteleriYukle();
            GelirGrafiginiYukle();
            OyunTurleriniYukle();

            pnl_kpi_gelir.Invalidate();
            pnl_kpi_musteri.Invalidate();
            pnl_kpi_masa.Invalidate();
            pnl_kpi_oturum.Invalidate();
            pnl_aktivite_liste.Invalidate();
            pnl_gelir_grafik.Invalidate();
            pnl_oyun_turleri.Invalidate();
            pnl_saat_rozet.Invalidate();
        }

        private void GenelOzetiYukle()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteStoredProcedure(
                    "sp_Rapor_GenelOzet",
                    new SqlParameter("@kritik_esik", SqlDbType.Int) { Value = 10 });

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    _toplamGelir = r["ToplamCiro"] != DBNull.Value ? Convert.ToDecimal(r["ToplamCiro"]) : 0m;
                    _toplamMusteri = r["ToplamMusteri"] != DBNull.Value ? Convert.ToInt32(r["ToplamMusteri"]) : 0;
                    _vipMusteri = r["VipMusteri"] != DBNull.Value ? Convert.ToInt32(r["VipMusteri"]) : 0;
                    _toplamMasa = r["ToplamMasa"] != DBNull.Value ? Convert.ToInt32(r["ToplamMasa"]) : 0;
                    _musaitMasa = r["MusaitMasa"] != DBNull.Value ? Convert.ToInt32(r["MusaitMasa"]) : 0;
                    _toplamOturum = r["ToplamOturum"] != DBNull.Value ? Convert.ToInt32(r["ToplamOturum"]) : 0;
                    _kritikStok = r["KritikStokUrun"] != DBNull.Value ? Convert.ToInt32(r["KritikStokUrun"]) : 0;
                    _toplamLog = r["ToplamLog"] != DBNull.Value ? Convert.ToInt32(r["ToplamLog"]) : 0;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Dashboard özet verileri yüklenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard yükleme hatası: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MasalariYukle()
        {
            try
            {
                DataTable dtMasalar = DbHelper.ExecuteStoredProcedure("sp_Masa_Select");
                int doluSayisi = 0;
                int musaitSayisi = 0;

                flp_masalar.SuspendLayout();
                flp_masalar.Controls.Clear();

                foreach (DataRow row in dtMasalar.Rows)
                {
                    int masaId = Convert.ToInt32(row["ID"]);
                    string masaAdi = Convert.ToString(row["MASA ADI"]);
                    string oyunTuru = Convert.ToString(row["OYUN TÜRÜ"]);
                    decimal ucret = row["SAATLİK ÜCRET"] != DBNull.Value ? Convert.ToDecimal(row["SAATLİK ÜCRET"]) : 0m;
                    string durum = Convert.ToString(row["DURUM"]).Trim();

                    if (string.Equals(durum, "Dolu", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(durum, "Aktif", StringComparison.OrdinalIgnoreCase))
                    {
                        doluSayisi++;
                    }
                    else if (string.Equals(durum, "Müsait", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(durum, "Boş", StringComparison.OrdinalIgnoreCase))
                    {
                        musaitSayisi++;
                    }

                    flp_masalar.Controls.Add(KompaktMasaKartiOlustur(masaId, masaAdi, oyunTuru, ucret, durum));
                }

                flp_masalar.ResumeLayout();
                _toplamMasa = dtMasalar.Rows.Count;
                _aktifMasa = doluSayisi;
                _musaitMasa = musaitSayisi;
            }
            catch
            {
                // Hata durumunda diger dashboard kartlarinin yuklenmesini engelleme
            }
        }

        private Panel KompaktMasaKartiOlustur(int masaId, string masaAdi, string oyunTuru, decimal ucret, string durum)
        {
            Panel kart = new Panel
            {
                Size = new Size(166, 76),
                Margin = new Padding(4, 4, 8, 8),
                BackColor = Color.FromArgb(24, 28, 52),
                Cursor = Cursors.Hand
            };
            ThemeHelper.EnableDoubleBuffering(kart);

            bool hover = false;
            Color durumRenk = MasaDurumRengi(durum);

            kart.MouseEnter += (s, e) => { hover = true; kart.Invalidate(); };
            kart.MouseLeave += (s, e) => { hover = false; kart.Invalidate(); };
            kart.Click += (s, e) =>
            {
                if (MasaYonetimiIstendi != null)
                {
                    MasaYonetimiIstendi(this, EventArgs.Empty);
                }
            };

            kart.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                Rectangle rect = new Rectangle(1, 1, kart.Width - 3, kart.Height - 3);
                using (GraphicsPath path = VisualDrawingHelper.CreateRoundedRectPath(rect, 12))
                {
                    Color topC = hover ? Color.FromArgb(42, 48, 84) : Color.FromArgb(31, 36, 66);
                    Color botC = hover ? Color.FromArgb(28, 33, 60) : Color.FromArgb(22, 26, 48);
                    using (LinearGradientBrush grad = new LinearGradientBrush(rect, topC, botC, LinearGradientMode.Vertical))
                    {
                        g.FillPath(grad, path);
                    }

                    Color border = hover ? durumRenk : Color.FromArgb(145, durumRenk);
                    using (Pen pen = new Pen(border, hover ? 1.8f : 1.2f))
                    {
                        g.DrawPath(pen, path);
                    }
                }

                // Sol kucuk GDI+ oyun turu ikonu
                Rectangle iconArea = new Rectangle(10, 15, 34, 34);
                VisualDrawingHelper.DrawGameTypeIcon(g, oyunTuru, iconArea, durumRenk);

                // Masa adi
                using (Font fTitle = new Font("Segoe UI", 9.8F, FontStyle.Bold))
                using (SolidBrush bTitle = new SolidBrush(ThemeHelper.TextPrimary))
                using (StringFormat sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                {
                    g.DrawString(masaAdi, fTitle, bTitle, new RectangleF(50, 10, kart.Width - 58, 20), sf);
                }

                // Oyun turu kisa
                using (Font fSub = new Font("Segoe UI", 7.6F, FontStyle.Regular))
                using (SolidBrush bSub = new SolidBrush(ThemeHelper.TextSecondary))
                using (StringFormat sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                {
                    g.DrawString(KisaAd(oyunTuru, 16), fSub, bSub, new RectangleF(50, 30, kart.Width - 58, 16), sf);
                }

                // Alt durum rozeti ve ucret
                using (Font fBadge = new Font("Segoe UI", 7.2F, FontStyle.Bold))
                {
                    Rectangle badgeRect = new Rectangle(50, 50, 56, 17);
                    Color textC = (durumRenk == NeonMint) ? ThemeHelper.TextDark : Color.White;
                    VisualDrawingHelper.DrawPillBadge(g, durum, badgeRect, durumRenk, textC, fBadge);
                }

                using (Font fPrice = new Font("Segoe UI", 7.8F, FontStyle.Bold))
                using (SolidBrush bPrice = new SolidBrush(Color.FromArgb(205, 212, 232)))
                using (StringFormat rf = new StringFormat { Alignment = StringAlignment.Far })
                {
                    g.DrawString(string.Format("₺{0:0}", ucret), fPrice, bPrice, new RectangleF(104, 51, kart.Width - 114, 16), rf);
                }
            };

            return kart;
        }

        private void SonAktiviteleriYukle()
        {
            _sonAktiviteler.Clear();
            try
            {
                DataTable dtLog = DbHelper.ExecuteStoredProcedure(
                    "sp_IslemLog_Select",
                    new SqlParameter("@islem_tipi", SqlDbType.NVarChar, 20) { Value = DBNull.Value });

                int limit = Math.Min(5, dtLog.Rows.Count);
                for (int i = 0; i < limit; i++)
                {
                    DataRow r = dtLog.Rows[i];
                    _sonAktiviteler.Add(new AktiviteKaydi
                    {
                        UrunAdi = Convert.ToString(r["ÜRÜN ADI"]),
                        IslemTipi = Convert.ToString(r["İŞLEM TİPİ"]),
                        Aciklama = Convert.ToString(r["AÇIKLAMA"]),
                        Tarih = r["LOG TARİHİ"] != DBNull.Value ? Convert.ToDateTime(r["LOG TARİHİ"]) : DateTime.Now
                    });
                }
            }
            catch
            {
                // Hata durumunda bos liste gosterilir
            }
        }

        private void GelirGrafiginiYukle()
        {
            _gelirNoktalari.Clear();
            try
            {
                DataTable dtOturum = DbHelper.ExecuteStoredProcedure("sp_Oturum_Select");
                if (dtOturum.Rows.Count == 0)
                {
                    return;
                }

                // Once gun bazli grupla; 3'ten fazla farkli gun varsa gunluk ciro, yoksa son oturum bazli ciz
                SortedDictionary<DateTime, decimal> gunluk = new SortedDictionary<DateTime, decimal>();
                foreach (DataRow r in dtOturum.Rows)
                {
                    if (r["İŞLEM TARİHİ"] == DBNull.Value || r["TOPLAM TUTAR"] == DBNull.Value) continue;
                    DateTime gun = Convert.ToDateTime(r["İŞLEM TARİHİ"]).Date;
                    decimal tutar = Convert.ToDecimal(r["TOPLAM TUTAR"]);
                    if (gunluk.ContainsKey(gun)) gunluk[gun] += tutar;
                    else gunluk[gun] = tutar;
                }

                if (gunluk.Count >= 3)
                {
                    _gelirGrafikAltBaslik = "Günlük Toplam Ciro (₺) • Table_Oturumlar";
                    foreach (KeyValuePair<DateTime, decimal> kv in gunluk)
                    {
                        _gelirNoktalari.Add(new GelirNoktasi
                        {
                            Etiket = kv.Key.ToString("dd.MM"),
                            Tutar = kv.Value
                        });
                    }
                    if (_gelirNoktalari.Count > 8)
                    {
                        _gelirNoktalari.RemoveRange(0, _gelirNoktalari.Count - 8);
                    }
                }
                else
                {
                    _gelirGrafikAltBaslik = "Son Oturum Gelirleri (₺) • Table_Oturumlar";
                    int maxAdet = Math.Min(8, dtOturum.Rows.Count);
                    for (int i = maxAdet - 1; i >= 0; i--)
                    {
                        DataRow r = dtOturum.Rows[i];
                        string id = Convert.ToString(r["ID"]);
                        decimal tutar = r["TOPLAM TUTAR"] != DBNull.Value ? Convert.ToDecimal(r["TOPLAM TUTAR"]) : 0m;
                        _gelirNoktalari.Add(new GelirNoktasi
                        {
                            Etiket = "#" + id,
                            Tutar = tutar
                        });
                    }
                }
            }
            catch
            {
                // Sessizce bos grafik goster
            }
        }

        private void OyunTurleriniYukle()
        {
            _oyunTurleri.Clear();
            try
            {
                DataTable dtOyun = DbHelper.ExecuteStoredProcedure("sp_Rapor_EnCokOynananOyunTuru");
                int limit = Math.Min(5, dtOyun.Rows.Count);
                for (int i = 0; i < limit; i++)
                {
                    DataRow r = dtOyun.Rows[i];
                    _oyunTurleri.Add(new OyunTuruSiralama
                    {
                        TurAdi = Convert.ToString(r["OYUN TÜRÜ"]),
                        ToplamSaat = r["TOPLAM SÜRE (SAAT)"] != DBNull.Value ? Convert.ToInt32(r["TOPLAM SÜRE (SAAT)"]) : 0,
                        OturumSayisi = r["OTURUM SAYISI"] != DBNull.Value ? Convert.ToInt32(r["OTURUM SAYISI"]) : 0,
                        ToplamGelir = r["TOPLAM GELİR (TL)"] != DBNull.Value ? Convert.ToDecimal(r["TOPLAM GELİR (TL)"]) : 0m
                    });
                }
            }
            catch
            {
                // Sessizce bos liste goster
            }
        }

        /* ====================================================================
           GDI+ ÖZEL ÇİZİM METOTLARI (Koyu Mor/Lacivert Neon Kartlar)
           ==================================================================== */

        private static void DrawNeonCard(Graphics g, Rectangle bounds, Color accentColor, int radius)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(bounds.X + 1, bounds.Y + 1, Math.Max(4, bounds.Width - 3), Math.Max(4, bounds.Height - 3));

            using (GraphicsPath path = VisualDrawingHelper.CreateRoundedRectPath(rect, radius))
            using (LinearGradientBrush grad = new LinearGradientBrush(rect, CardGradTop, CardGradBot, LinearGradientMode.ForwardDiagonal))
            using (Pen borderPen = new Pen(Color.FromArgb(95, accentColor), 1.25f))
            {
                g.FillPath(grad, path);

                // Ust kenarda ince neon parlama cizgisi
                g.SetClip(path);
                using (LinearGradientBrush topGlow = new LinearGradientBrush(
                    new Rectangle(rect.X, rect.Y, rect.Width, 3),
                    accentColor,
                    Color.FromArgb(40, accentColor),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(topGlow, rect.X, rect.Y, rect.Width, 3);
                }
                g.ResetClip();

                g.DrawPath(borderPen, path);
            }
        }

        private void CardContainer_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;
            DrawNeonCard(e.Graphics, p.ClientRectangle, NeonPurple, 13);
        }

        private void pnl_saat_rozet_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new Rectangle(1, 1, pnl_saat_rozet.Width - 3, pnl_saat_rozet.Height - 3);
            int radius = rect.Height / 2;

            using (GraphicsPath path = VisualDrawingHelper.CreateRoundedRectPath(rect, radius))
            using (LinearGradientBrush grad = new LinearGradientBrush(rect, Color.FromArgb(35, 39, 72), Color.FromArgb(22, 25, 48), LinearGradientMode.Horizontal))
            using (Pen pen = new Pen(Color.FromArgb(145, NeonPurple), 1.3f))
            {
                g.FillPath(grad, path);
                g.DrawPath(pen, path);
            }

            // Canli yesil nokta
            using (SolidBrush dotGlow = new SolidBrush(Color.FromArgb(70, NeonMint)))
            using (SolidBrush dotBrush = new SolidBrush(NeonMint))
            {
                g.FillEllipse(dotGlow, 12, 12, 14, 14);
                g.FillEllipse(dotBrush, 15, 15, 8, 8);
            }

            CultureInfo tr = CultureInfo.GetCultureInfo("tr-TR");
            string tarihSaat = DateTime.Now.ToString("dd MMM yyyy  •  HH:mm:ss", tr);
            using (Font f = new Font("Segoe UI", 9.2F, FontStyle.Bold))
            using (SolidBrush b = new SolidBrush(ThemeHelper.TextPrimary))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(tarihSaat, f, b, new RectangleF(28, 0, rect.Width - 32, rect.Height), sf);
            }
        }

        private void pnl_kpi_gelir_Paint(object sender, PaintEventArgs e)
        {
            DrawSimpleKpiCard(
                e.Graphics,
                pnl_kpi_gelir.ClientRectangle,
                "TOPLAM GELİR",
                string.Format("₺ {0:N2}", _toplamGelir),
                string.Format("{0} oturum net geliri", _toplamOturum),
                "₺",
                NeonMint);
        }

        private void pnl_kpi_musteri_Paint(object sender, PaintEventArgs e)
        {
            int standart = Math.Max(0, _toplamMusteri - _vipMusteri);
            DrawSimpleKpiCard(
                e.Graphics,
                pnl_kpi_musteri.ClientRectangle,
                "TOPLAM MÜŞTERİ",
                _toplamMusteri.ToString(),
                string.Format("{0} VIP  •  {1} Standart üye", _vipMusteri, standart),
                "★",
                NeonPurple);
        }

        private void pnl_kpi_oturum_Paint(object sender, PaintEventArgs e)
        {
            bool kritikVar = _kritikStok > 0;
            Color accent = kritikVar ? NeonCoral : NeonAmber;
            string alt = kritikVar
                ? string.Format("⚠ {0} ürün kritik stokta (≤10)", _kritikStok)
                : string.Format("✔ Stoklar güvenli • {0} log", _toplamLog);

            DrawSimpleKpiCard(
                e.Graphics,
                pnl_kpi_oturum.ClientRectangle,
                "OTURUM & STOK",
                string.Format("{0} Oturum", _toplamOturum),
                alt,
                kritikVar ? "!" : "⚡",
                accent);
        }

        private static void DrawSimpleKpiCard(
            Graphics g,
            Rectangle bounds,
            string title,
            string value,
            string subtitle,
            string badgeGlyph,
            Color accent)
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            DrawNeonCard(g, bounds, accent, 13);

            // Sag ust dairesel ikon rozeti
            Rectangle badge = new Rectangle(bounds.Width - 52, 16, 36, 36);
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(40, accent)))
            using (Pen pen = new Pen(Color.FromArgb(140, accent), 1.3f))
            using (Font gf = new Font("Segoe UI", 13F, FontStyle.Bold))
            using (SolidBrush gb = new SolidBrush(accent))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillEllipse(bg, badge);
                g.DrawEllipse(pen, badge);
                g.DrawString(badgeGlyph, gf, gb, badge, sf);
            }

            using (Font fTitle = new Font("Segoe UI", 8.2F, FontStyle.Bold))
            using (Font fVal = new Font("Segoe UI", 16.5F, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 8.2F, FontStyle.Regular))
            using (SolidBrush bTitle = new SolidBrush(Color.FromArgb(164, 174, 202)))
            using (SolidBrush bVal = new SolidBrush(ThemeHelper.TextPrimary))
            using (SolidBrush bSub = new SolidBrush(accent))
            using (StringFormat clipFmt = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            {
                g.DrawString(title, fTitle, bTitle, new RectangleF(16, 14, bounds.Width - 74, 18), clipFmt);
                g.DrawString(value, fVal, bVal, new RectangleF(15, 34, bounds.Width - 72, 32), clipFmt);
                g.DrawString(subtitle, fSub, bSub, new RectangleF(16, 72, bounds.Width - 32, 18), clipFmt);
            }
        }

        private void pnl_kpi_masa_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            Rectangle bounds = pnl_kpi_masa.ClientRectangle;

            DrawNeonCard(g, bounds, NeonBlue, 13);

            // Sol metinler
            using (Font fTitle = new Font("Segoe UI", 8.2F, FontStyle.Bold))
            using (Font fVal = new Font("Segoe UI", 16.5F, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 8.2F, FontStyle.Regular))
            using (SolidBrush bTitle = new SolidBrush(Color.FromArgb(164, 174, 202)))
            using (SolidBrush bVal = new SolidBrush(ThemeHelper.TextPrimary))
            using (SolidBrush bSub = new SolidBrush(NeonMint))
            using (StringFormat clipFmt = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            {
                g.DrawString("AKTİF MASA", fTitle, bTitle, new RectangleF(16, 14, bounds.Width - 96, 18), clipFmt);
                g.DrawString(string.Format("{0} / {1}", _aktifMasa, _toplamMasa), fVal, bVal, new RectangleF(15, 34, bounds.Width - 96, 32), clipFmt);
                g.DrawString(string.Format("{0} masa müsait", _musaitMasa), fSub, bSub, new RectangleF(16, 72, bounds.Width - 96, 18), clipFmt);
            }

            // Sagda GDI+ Dairesel Ilerleme Halkasi (Circular Progress Ring)
            int ringSize = 62;
            Rectangle ringRect = new Rectangle(bounds.Width - ringSize - 16, (bounds.Height - ringSize) / 2, ringSize, ringSize);
            float oran = (_toplamMasa > 0) ? ((float)_aktifMasa / _toplamMasa) : 0f;
            float sweepAngle = oran * 360f;

            using (Pen trackPen = new Pen(Color.FromArgb(44, 52, 86), 6f))
            {
                g.DrawEllipse(trackPen, ringRect);
            }

            if (sweepAngle > 0.5f)
            {
                using (Pen glowPen = new Pen(Color.FromArgb(75, NeonPurple), 9f))
                using (Pen progPen = new Pen(NeonPurple, 6f))
                {
                    glowPen.StartCap = LineCap.Round;
                    glowPen.EndCap = LineCap.Round;
                    progPen.StartCap = LineCap.Round;
                    progPen.EndCap = LineCap.Round;
                    g.DrawArc(glowPen, ringRect, -90f, sweepAngle);
                    g.DrawArc(progPen, ringRect, -90f, sweepAngle);
                }
            }

            string yuzdeMetin = string.Format("%{0:0}", oran * 100f);
            using (Font fPct = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (SolidBrush bPct = new SolidBrush(ThemeHelper.TextPrimary))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(yuzdeMetin, fPct, bPct, ringRect, sf);
            }
        }

        private void pnl_aktivite_liste_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle area = pnl_aktivite_liste.ClientRectangle;

            if (_sonAktiviteler.Count == 0)
            {
                using (Font fEmpty = new Font("Segoe UI", 9F, FontStyle.Italic))
                using (SolidBrush bEmpty = new SolidBrush(ThemeHelper.TextSecondary))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("Henüz işlem logu bulunmuyor.", fEmpty, bEmpty, area, sf);
                }
                return;
            }

            int satirYukseklik = Math.Max(30, area.Height / Math.Max(4, _sonAktiviteler.Count));
            using (Font fBaslik = new Font("Segoe UI", 8.6F, FontStyle.Bold))
            using (Font fAciklama = new Font("Segoe UI", 7.8F, FontStyle.Regular))
            using (Font fSaat = new Font("Segoe UI", 7.6F, FontStyle.Regular))
            using (SolidBrush bPrimary = new SolidBrush(ThemeHelper.TextPrimary))
            using (SolidBrush bSecondary = new SolidBrush(ThemeHelper.TextSecondary))
            using (Pen sepPen = new Pen(Color.FromArgb(45, 110, 125, 180), 1f))
            using (StringFormat leftTrim = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            using (StringFormat rightFmt = new StringFormat { Alignment = StringAlignment.Far, FormatFlags = StringFormatFlags.NoWrap })
            {
                for (int i = 0; i < _sonAktiviteler.Count; i++)
                {
                    AktiviteKaydi item = _sonAktiviteler[i];
                    int y = i * satirYukseklik;
                    Color tipRenk = LogTipRengi(item.IslemTipi);

                    // Yuvarlak ikon rozeti
                    Rectangle dot = new Rectangle(4, y + (satirYukseklik - 22) / 2, 22, 22);
                    using (SolidBrush dotBg = new SolidBrush(Color.FromArgb(45, tipRenk)))
                    using (Pen dotPen = new Pen(tipRenk, 1.3f))
                    using (SolidBrush dotCenter = new SolidBrush(tipRenk))
                    {
                        g.FillEllipse(dotBg, dot);
                        g.DrawEllipse(dotPen, dot);
                        g.FillEllipse(dotCenter, dot.X + 7, dot.Y + 7, 8, 8);
                    }

                    // Ust satir: Urun + Islem Tipi | Sagda Tarih/Saat
                    string baslik = string.Format("{0} • {1}", KisaAd(item.UrunAdi, 18), LogTipEtiketi(item.IslemTipi));
                    g.DrawString(baslik, fBaslik, bPrimary, new RectangleF(34, y + 3, Math.Max(60, area.Width - 110), 16), leftTrim);
                    g.DrawString(item.Tarih.ToString("dd.MM HH:mm"), fSaat, bSecondary, new RectangleF(area.Width - 76, y + 4, 72, 15), rightFmt);

                    // Alt satir: Aciklama
                    g.DrawString(item.Aciklama, fAciklama, bSecondary, new RectangleF(34, y + 18, Math.Max(60, area.Width - 40), 15), leftTrim);

                    if (i < _sonAktiviteler.Count - 1)
                    {
                        g.DrawLine(sepPen, 34, y + satirYukseklik - 1, area.Width - 4, y + satirYukseklik - 1);
                    }
                }
            }
        }

        private void pnl_gelir_grafik_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle bounds = pnl_gelir_grafik.ClientRectangle;
            DrawNeonCard(g, bounds, NeonPurple, 13);

            // Baslik ve alt baslik
            using (Font fTitle = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 8F, FontStyle.Regular))
            using (SolidBrush bTitle = new SolidBrush(ThemeHelper.TextPrimary))
            using (SolidBrush bSub = new SolidBrush(ThemeHelper.TextSecondary))
            {
                g.DrawString("📈  Gelir Grafiği", fTitle, bTitle, 16, 12);
                g.DrawString(_gelirGrafikAltBaslik, fSub, bSub, 18, 34);
            }

            Rectangle plot = new Rectangle(52, 58, Math.Max(80, bounds.Width - 74), Math.Max(60, bounds.Height - 92));

            if (_gelirNoktalari.Count == 0)
            {
                using (Font fEmpty = new Font("Segoe UI", 9F, FontStyle.Italic))
                using (SolidBrush bEmpty = new SolidBrush(ThemeHelper.TextSecondary))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("Gelir grafiği için henüz oturum kaydı yok.", fEmpty, bEmpty, plot, sf);
                }
                return;
            }

            decimal maxVal = 0m;
            for (int i = 0; i < _gelirNoktalari.Count; i++)
            {
                if (_gelirNoktalari[i].Tutar > maxVal) maxVal = _gelirNoktalari[i].Tutar;
            }
            if (maxVal <= 0m) maxVal = 100m;
            decimal ceiling = Math.Ceiling(maxVal * 1.15m / 50m) * 50m;
            if (ceiling <= 0m) ceiling = 100m;

            // Yatay klavuz cizgileri ve Y ekseni etiketleri
            using (Pen gridPen = new Pen(Color.FromArgb(48, 120, 135, 190), 1f))
            using (Font yFont = new Font("Segoe UI", 7.5F, FontStyle.Regular))
            using (SolidBrush yBrush = new SolidBrush(ThemeHelper.TextSecondary))
            using (StringFormat yFmt = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                gridPen.DashStyle = DashStyle.Dash;
                for (int step = 0; step <= 3; step++)
                {
                    float ratio = step / 3f;
                    int y = plot.Bottom - (int)(plot.Height * ratio);
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                    decimal tickVal = ceiling * (decimal)ratio;
                    g.DrawString(string.Format("₺{0:0}", tickVal), yFont, yBrush, new RectangleF(4, y - 8, plot.Left - 10, 16), yFmt);
                }
            }

            // Nokta koordinatlari
            int count = _gelirNoktalari.Count;
            PointF[] pts = new PointF[count];
            for (int i = 0; i < count; i++)
            {
                float x = (count == 1)
                    ? plot.Left + plot.Width / 2f
                    : plot.Left + (plot.Width * i / (float)(count - 1));
                float yRatio = (float)(_gelirNoktalari[i].Tutar / ceiling);
                float y = plot.Bottom - (plot.Height * yRatio);
                pts[i] = new PointF(x, y);
            }

            // Neon mor alan dolgusu (Area Fill)
            if (count >= 2)
            {
                using (GraphicsPath areaPath = new GraphicsPath())
                {
                    areaPath.AddLine(pts[0].X, plot.Bottom, pts[0].X, pts[0].Y);
                    areaPath.AddCurve(pts, 0.35f);
                    areaPath.AddLine(pts[count - 1].X, pts[count - 1].Y, pts[count - 1].X, plot.Bottom);
                    areaPath.CloseFigure();

                    using (LinearGradientBrush areaBrush = new LinearGradientBrush(
                        plot,
                        Color.FromArgb(115, 148, 108, 255),
                        Color.FromArgb(5, 148, 108, 255),
                        LinearGradientMode.Vertical))
                    {
                        g.FillPath(areaBrush, areaPath);
                    }
                }

                // Neon parlama katmani + ana cizgi
                using (Pen outerGlow = new Pen(Color.FromArgb(65, NeonPurple), 6.5f))
                using (Pen linePen = new Pen(NeonPurple, 2.5f))
                {
                    g.DrawCurve(outerGlow, pts, 0.35f);
                    g.DrawCurve(linePen, pts, 0.35f);
                }
            }

            // Veri noktalari, deger ve X ekseni etiketleri
            using (Font valFont = new Font("Segoe UI", 7.6F, FontStyle.Bold))
            using (Font xFont = new Font("Segoe UI", 7.8F, FontStyle.Regular))
            using (SolidBrush valBrush = new SolidBrush(ThemeHelper.TextPrimary))
            using (SolidBrush xBrush = new SolidBrush(ThemeHelper.TextSecondary))
            using (SolidBrush ringBrush = new SolidBrush(NeonPurple))
            using (SolidBrush coreBrush = new SolidBrush(Color.White))
            using (StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                for (int i = 0; i < count; i++)
                {
                    PointF pt = pts[i];
                    g.FillEllipse(ringBrush, pt.X - 4.5f, pt.Y - 4.5f, 9f, 9f);
                    g.FillEllipse(coreBrush, pt.X - 2.2f, pt.Y - 2.2f, 4.4f, 4.4f);

                    g.DrawString(
                        string.Format("₺{0:0}", _gelirNoktalari[i].Tutar),
                        valFont,
                        valBrush,
                        new RectangleF(pt.X - 26, Math.Max(plot.Top - 16, pt.Y - 20), 52, 15),
                        centerFmt);

                    g.DrawString(
                        _gelirNoktalari[i].Etiket,
                        xFont,
                        xBrush,
                        new RectangleF(pt.X - 24, plot.Bottom + 5, 48, 16),
                        centerFmt);
                }
            }
        }

        private void pnl_oyun_turleri_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle bounds = pnl_oyun_turleri.ClientRectangle;
            DrawNeonCard(g, bounds, NeonPurple, 13);

            using (Font fTitle = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 8F, FontStyle.Regular))
            using (SolidBrush bTitle = new SolidBrush(ThemeHelper.TextPrimary))
            using (SolidBrush bSub = new SolidBrush(ThemeHelper.TextSecondary))
            {
                g.DrawString("🎮  En Çok Tercih Edilen Oyun Türleri", fTitle, bTitle, 16, 12);
                g.DrawString("Toplam oynanan saat ve gelir sıralaması", fSub, bSub, 18, 34);
            }

            Rectangle listArea = new Rectangle(18, 58, Math.Max(80, bounds.Width - 36), Math.Max(60, bounds.Height - 72));

            if (_oyunTurleri.Count == 0)
            {
                using (Font fEmpty = new Font("Segoe UI", 9F, FontStyle.Italic))
                using (SolidBrush bEmpty = new SolidBrush(ThemeHelper.TextSecondary))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("Henüz oyun türü istatistiği bulunmuyor.", fEmpty, bEmpty, listArea, sf);
                }
                return;
            }

            int maxSaat = 1;
            for (int i = 0; i < _oyunTurleri.Count; i++)
            {
                if (_oyunTurleri[i].ToplamSaat > maxSaat) maxSaat = _oyunTurleri[i].ToplamSaat;
            }

            int rowHeight = Math.Max(32, Math.Min(42, listArea.Height / _oyunTurleri.Count));
            using (Font fName = new Font("Segoe UI", 8.8F, FontStyle.Bold))
            using (Font fMeta = new Font("Segoe UI", 8F, FontStyle.Regular))
            using (SolidBrush bName = new SolidBrush(ThemeHelper.TextPrimary))
            using (SolidBrush bMeta = new SolidBrush(Color.FromArgb(186, 174, 245)))
            using (SolidBrush trackBrush = new SolidBrush(Color.FromArgb(37, 43, 74)))
            using (StringFormat leftTrim = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            using (StringFormat rightFmt = new StringFormat { Alignment = StringAlignment.Far, FormatFlags = StringFormatFlags.NoWrap })
            {
                for (int i = 0; i < _oyunTurleri.Count; i++)
                {
                    OyunTuruSiralama item = _oyunTurleri[i];
                    int y = listArea.Y + i * rowHeight;

                    string meta = string.Format("{0} sa • {1} oturum • ₺{2:N0}", item.ToplamSaat, item.OturumSayisi, item.ToplamGelir);
                    g.DrawString(item.TurAdi, fName, bName, new RectangleF(listArea.X, y, listArea.Width - 155, 18), leftTrim);
                    g.DrawString(meta, fMeta, bMeta, new RectangleF(listArea.X + listArea.Width - 155, y + 1, 155, 16), rightFmt);

                    // Yatay mor ilerleme cubugu (Horizontal Progress Bar)
                    Rectangle track = new Rectangle(listArea.X, y + 20, listArea.Width, 9);
                    using (GraphicsPath trackPath = VisualDrawingHelper.CreateRoundedRectPath(track, 4))
                    {
                        g.FillPath(trackBrush, trackPath);
                    }

                    int fillW = (int)Math.Round(((double)item.ToplamSaat / maxSaat) * track.Width);
                    if (item.ToplamSaat > 0 && fillW < 12) fillW = 12;

                    if (fillW > 0)
                    {
                        Rectangle fillRect = new Rectangle(track.X, track.Y, fillW, track.Height);
                        using (GraphicsPath fillPath = VisualDrawingHelper.CreateRoundedRectPath(fillRect, 4))
                        using (LinearGradientBrush progGrad = new LinearGradientBrush(
                            fillRect,
                            NeonPurpleSoft,
                            Color.FromArgb(175, 130, 255),
                            LinearGradientMode.Horizontal))
                        {
                            g.FillPath(progGrad, fillPath);
                        }
                    }
                }
            }
        }

        private static Color MasaDurumRengi(string durum)
        {
            string d = (durum ?? string.Empty).Trim();
            if (string.Equals(d, "Müsait", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(d, "Boş", StringComparison.OrdinalIgnoreCase))
            {
                return NeonMint; // Bos = Yesil
            }
            if (string.Equals(d, "Dolu", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(d, "Aktif", StringComparison.OrdinalIgnoreCase))
            {
                return NeonPurple; // Dolu = Mavi/Mor
            }
            return NeonAmber; // Bakimda = Turuncu/Gri
        }

        private static Color LogTipRengi(string tip)
        {
            string t = (tip ?? string.Empty).Trim().ToUpperInvariant();
            if (t == "OTURUM_SATIS" || t == "URUN_EKLE") return NeonMint;
            if (t == "STOK_IADE") return NeonCoral;
            return NeonPurple;
        }

        private static string LogTipEtiketi(string tip)
        {
            switch ((tip ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "OTURUM_SATIS": return "Satış";
                case "OTURUM_GUNCELLE": return "Güncelleme";
                case "STOK_IADE": return "Stok İade";
                case "URUN_EKLE": return "Yeni Ürün";
                case "URUN_GUNCELLE": return "Ürün Güncelleme";
                default: return tip;
            }
        }

        private static string KisaAd(string metin, int maxUzunluk)
        {
            if (string.IsNullOrEmpty(metin)) return string.Empty;
            int p = metin.IndexOf('(');
            string temiz = p > 0 ? metin.Substring(0, p).Trim() : metin.Trim();
            return temiz.Length > maxUzunluk ? temiz.Substring(0, maxUzunluk - 1) + "…" : temiz;
        }

        private void btn_yenile_Click(object sender, EventArgs e)
        {
            VerileriYenile();
        }

        private void lbl_tumunu_gor_Click(object sender, EventArgs e)
        {
            if (TumLoglariGorIstendi != null)
            {
                TumLoglariGorIstendi(this, EventArgs.Empty);
            }
        }

        private void lbl_masalar_yonet_Click(object sender, EventArgs e)
        {
            if (MasaYonetimiIstendi != null)
            {
                MasaYonetimiIstendi(this, EventArgs.Empty);
            }
        }
    }
}
