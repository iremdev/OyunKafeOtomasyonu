using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon.Controls
{
    public partial class UcKafeUrunleri : UserControl
    {
        private const int KritikStokEsigi = 10;

        private DataTable _tablo;
        private int? _seciliUrunId = null;
        private bool _kartGorunumuAktif = true;

        public UcKafeUrunleri()
        {
            InitializeComponent();
            StilleriUygula();
            pnl_grid_header.Resize += (s, e) => AramaKutusuHizala();
        }

        private void StilleriUygula()
        {
            ThemeHelper.StyleInput(txt_urun_adi);
            ThemeHelper.StyleInput(cmb_kategori);
            ThemeHelper.StyleInput(nud_fiyat);
            ThemeHelper.StyleInput(nud_stok);
            ThemeHelper.StyleInput(txt_arama);

            ThemeHelper.StyleButton(btn_ekle, ButtonVariant.Primary);
            ThemeHelper.StyleButton(btn_guncelle, ButtonVariant.Warning);
            ThemeHelper.StyleButton(btn_temizle, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btn_yenile, ButtonVariant.Info);
            ThemeHelper.StyleButton(btn_sil, ButtonVariant.Danger);
            ThemeHelper.StyleToggleButton(btn_gorunum_degistir, _kartGorunumuAktif);

            ThemeHelper.StyleDataGridView(dgv_urunler);
            ThemeHelper.EnableDoubleBuffering(flp_urun_kartlari);

            if (cmb_kategori.Items.Count > 0)
            {
                cmb_kategori.SelectedIndex = 0;
            }

            GorunumuUygula();
        }

        private void GorunumuUygula()
        {
            flp_urun_kartlari.Visible = _kartGorunumuAktif;
            dgv_urunler.Visible = !_kartGorunumuAktif;
            ThemeHelper.StyleToggleButton(btn_gorunum_degistir, _kartGorunumuAktif);

            if (_kartGorunumuAktif)
            {
                flp_urun_kartlari.BringToFront();
                btn_gorunum_degistir.Text = "Liste Görünümü";
                lbl_liste_baslik.Text = "Kafe Menüsü (Kart)";
            }
            else
            {
                dgv_urunler.BringToFront();
                btn_gorunum_degistir.Text = "Kart Görünümü";
                lbl_liste_baslik.Text = "Kafe Ürünleri & Stoklar";
            }
        }

        private void AramaKutusuHizala()
        {
            if (pnl_grid_header == null || txt_arama == null || lbl_arama == null || btn_gorunum_degistir == null) return;

            int sag = pnl_grid_header.ClientSize.Width;
            btn_gorunum_degistir.Location = new Point(Math.Max(220, sag - btn_gorunum_degistir.Width), 9);
            int aramaGenislik = Math.Max(105, Math.Min(185, btn_gorunum_degistir.Left - 210));
            txt_arama.Width = aramaGenislik;
            txt_arama.Location = new Point(Math.Max(170, btn_gorunum_degistir.Left - txt_arama.Width - 10), 11);
            lbl_arama.Location = new Point(txt_arama.Left - lbl_arama.Width - 6, 15);
        }

        private void UcKafeUrunleri_Load(object sender, EventArgs e)
        {
            AramaKutusuHizala();
            if (this.DesignMode) return;

            VerileriListele();
        }

        public void VerileriListele()
        {
            try
            {
                _tablo = DbHelper.ExecuteStoredProcedure("sp_Urun_Select");
                dgv_urunler.DataSource = _tablo;
                KolonlariDuzenle();
                OzetKartlariniGuncelle();
                AramaFiltresiniUygula();
                dgv_urunler.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Kafe ürünleri listelenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KolonlariDuzenle()
        {
            if (dgv_urunler.Columns.Contains("ID"))
            {
                dgv_urunler.Columns["ID"].FillWeight = 35;
            }

            if (dgv_urunler.Columns.Contains("FİYAT"))
            {
                dgv_urunler.Columns["FİYAT"].DefaultCellStyle.Format = "N2";
                dgv_urunler.Columns["FİYAT"].FillWeight = 65;
            }

            if (dgv_urunler.Columns.Contains("STOK"))
            {
                dgv_urunler.Columns["STOK"].FillWeight = 85;
            }
        }

        private void OzetKartlariniGuncelle()
        {
            if (_tablo == null) return;

            int toplamCesit = _tablo.Rows.Count;
            int kritikSayisi = 0;
            int toplamStok = 0;

            foreach (DataRow row in _tablo.Rows)
            {
                int stok = row["STOK"] != DBNull.Value ? Convert.ToInt32(row["STOK"]) : 0;
                toplamStok += stok;
                if (stok <= KritikStokEsigi) kritikSayisi++;
            }

            lbl_kpi_toplam_deger.Text = toplamCesit.ToString();
            lbl_kpi_kritik_deger.Text = kritikSayisi.ToString();
            lbl_kpi_kritik_deger.ForeColor = kritikSayisi > 0 ? ThemeHelper.AccentDangerHover : ThemeHelper.AccentMint;
            lbl_kpi_stok_deger.Text = toplamStok.ToString();
        }

        private void AramaFiltresiniUygula()
        {
            if (_tablo == null)
            {
                lbl_kayit_sayisi.Text = "0 kayıt listeleniyor";
                flp_urun_kartlari.Controls.Clear();
                return;
            }

            string aranan = txt_arama.Text.Trim();
            DataView dv = _tablo.DefaultView;
            if (string.IsNullOrEmpty(aranan))
            {
                dv.RowFilter = string.Empty;
            }
            else
            {
                string guvenli = EscapeLikeValue(aranan);
                dv.RowFilter = string.Format(
                    "CONVERT([ÜRÜN ADI], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([KATEGORİ], 'System.String') LIKE '%{0}%'",
                    guvenli);
            }

            lbl_kayit_sayisi.Text = string.Format("{0} kayıt listeleniyor", dv.Count);
            UrunKartlariniOlustur(dv);
        }

        private void UrunKartlariniOlustur(DataView dv)
        {
            flp_urun_kartlari.SuspendLayout();
            flp_urun_kartlari.Controls.Clear();

            for (int i = 0; i < dv.Count; i++)
            {
                DataRowView rv = dv[i];
                int urunId = Convert.ToInt32(rv["ID"]);
                string urunAdi = Convert.ToString(rv["ÜRÜN ADI"]);
                string kategori = Convert.ToString(rv["KATEGORİ"]);
                decimal fiyat = rv["FİYAT"] != DBNull.Value ? Convert.ToDecimal(rv["FİYAT"]) : 0m;
                int stok = rv["STOK"] != DBNull.Value ? Convert.ToInt32(rv["STOK"]) : 0;

                Panel kart = UrunKartiOlustur(urunId, urunAdi, kategori, fiyat, stok);
                flp_urun_kartlari.Controls.Add(kart);
            }

            flp_urun_kartlari.ResumeLayout();
        }

        private Panel UrunKartiOlustur(int urunId, string urunAdi, string kategori, decimal fiyat, int stok)
        {
            Panel kart = new Panel
            {
                Size = new Size(216, 168),
                Margin = new Padding(6, 6, 10, 10),
                BackColor = ThemeHelper.BgCard,
                Cursor = Cursors.Hand,
                Tag = urunId
            };
            ThemeHelper.EnableDoubleBuffering(kart);

            bool hover = false;
            bool kritik = stok <= KritikStokEsigi;
            Color kategoriRengi = KategoriRenginiGetir(kategori);
            Color ustSeritRengi = kritik ? ThemeHelper.AccentDanger : kategoriRengi;

            kart.MouseEnter += (s, e) =>
            {
                hover = true;
                kart.Invalidate();
            };
            kart.MouseLeave += (s, e) =>
            {
                hover = false;
                kart.Invalidate();
            };
            kart.Click += (s, e) =>
            {
                UrunSeciminiFormaYukle(urunId, urunAdi, kategori, fiyat, stok);
                KartSecimleriniYenile();
            };

            kart.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                bool secili = _seciliUrunId.HasValue && _seciliUrunId.Value == urunId;
                Color dolgu = hover
                    ? Color.FromArgb(38, 48, 70)
                    : (kritik ? Color.FromArgb(42, 30, 42) : ThemeHelper.BgCardAlt);

                Color kenar = secili
                    ? ThemeHelper.AccentMint
                    : (kritik ? ThemeHelper.AccentDangerHover : (hover ? kategoriRengi : ThemeHelper.BorderColor));
                int kenarKalinlik = (secili || kritik) ? 2 : 1;

                VisualDrawingHelper.DrawRoundedCardBackground(
                    g,
                    kart.ClientRectangle,
                    dolgu,
                    kenar,
                    ustSeritRengi,
                    kenarKalinlik,
                    10);

                // Sol ustte kategoriye gore GDI+ ikon
                Rectangle iconArea = new Rectangle(14, 18, 44, 44);
                VisualDrawingHelper.DrawProductCategoryIcon(g, kategori, iconArea, kategoriRengi);

                // Sag ustte stok rozeti (stok <= 10 ise kirmizi Kritik Stok uyarisi)
                using (Font badgeFont = new Font("Segoe UI", 7.8F, FontStyle.Bold))
                {
                    if (kritik)
                    {
                        Rectangle badgeRect = new Rectangle(kart.Width - 114, 21, 100, 24);
                        string uyari = stok == 0 ? "⚠ TÜKENDİ" : "⚠ KRİTİK STOK";
                        VisualDrawingHelper.DrawPillBadge(g, uyari, badgeRect, ThemeHelper.AccentDanger, Color.White, badgeFont);
                    }
                    else
                    {
                        Rectangle badgeRect = new Rectangle(kart.Width - 96, 21, 82, 24);
                        Color rozetRenk = stok <= 25 ? ThemeHelper.AccentAmber : Color.FromArgb(24, 78, 73);
                        Color yaziRenk = stok <= 25 ? Color.White : ThemeHelper.AccentMint;
                        VisualDrawingHelper.DrawPillBadge(g, "Stok: " + stok, badgeRect, rozetRenk, yaziRenk, badgeFont);
                    }
                }

                // Urun Adi
                using (Font titleFont = new Font("Segoe UI", 10.5F, FontStyle.Bold))
                using (SolidBrush titleBrush = new SolidBrush(ThemeHelper.TextPrimary))
                using (StringFormat sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                {
                    g.DrawString(urunAdi, titleFont, titleBrush, new RectangleF(14, 72, kart.Width - 28, 22), sf);
                }

                // Kategori
                using (Font katFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
                using (SolidBrush katBrush = new SolidBrush(ThemeHelper.TextSecondary))
                using (StringFormat sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                {
                    g.DrawString(kategori, katFont, katBrush, new RectangleF(14, 96, kart.Width - 28, 18), sf);
                }

                // Alt ayirici cizgi
                using (Pen linePen = new Pen(Color.FromArgb(70, ThemeHelper.BorderColor), 1f))
                {
                    g.DrawLine(linePen, 14, 122, kart.Width - 14, 122);
                }

                // Fiyat (Sol alt)
                using (Font priceFont = new Font("Segoe UI", 11F, FontStyle.Bold))
                using (SolidBrush priceBrush = new SolidBrush(ThemeHelper.AccentMint))
                {
                    g.DrawString(string.Format("{0:N2} TL", fiyat), priceFont, priceBrush, 14, 130);
                }

                // Stok detayi (Sag alt)
                using (Font stokFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                using (SolidBrush stokBrush = new SolidBrush(kritik ? ThemeHelper.AccentDangerHover : ThemeHelper.TextSecondary))
                using (StringFormat rightFmt = new StringFormat { Alignment = StringAlignment.Far })
                {
                    g.DrawString(string.Format("{0} adet", stok), stokFont, stokBrush, new RectangleF(14, 134, kart.Width - 28, 20), rightFmt);
                }
            };

            return kart;
        }

        private void KartSecimleriniYenile()
        {
            foreach (Control ctrl in flp_urun_kartlari.Controls)
            {
                ctrl.Invalidate();
            }
        }

        private static Color KategoriRenginiGetir(string kategori)
        {
            string kat = (kategori ?? string.Empty).ToUpperInvariant();
            if (kat.Contains("İÇECEK") || kat.Contains("ICECEK") || kat.Contains("KAHVE"))
                return Color.FromArgb(0, 206, 201);
            if (kat.Contains("YEMEK") || kat.Contains("SICAK"))
                return ThemeHelper.AccentAmberHover;
            if (kat.Contains("ATIŞTIR") || kat.Contains("ATISTIR"))
                return ThemeHelper.AccentPurpleHover;
            if (kat.Contains("TATLI"))
                return Color.FromArgb(253, 121, 168);
            return ThemeHelper.AccentMint;
        }

        private void UrunSeciminiFormaYukle(int urunId, string urunAdi, string kategori, decimal fiyat, int stok)
        {
            _seciliUrunId = urunId;
            txt_urun_adi.Text = urunAdi;
            cmb_kategori.Text = kategori;

            if (fiyat >= nud_fiyat.Minimum && fiyat <= nud_fiyat.Maximum)
            {
                nud_fiyat.Value = fiyat;
            }

            if (stok >= nud_stok.Minimum && stok <= nud_stok.Maximum)
            {
                nud_stok.Value = stok;
            }

            lbl_secili_bilgi.Text = string.Format("✎ Düzenleme Modu • Kayıt ID: #{0}", _seciliUrunId.Value);
            lbl_secili_bilgi.ForeColor = ThemeHelper.AccentAmberHover;
        }

        private static string EscapeLikeValue(string value)
        {
            StringBuilder sb = new StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (c == '*' || c == '%' || c == '[' || c == ']')
                {
                    sb.Append('[').Append(c).Append(']');
                }
                else if (c == '\'')
                {
                    sb.Append("''");
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private bool FormuDogrula(out string urunAdi, out string kategori, out decimal fiyat, out int stok)
        {
            urunAdi = txt_urun_adi.Text.Trim();
            kategori = cmb_kategori.Text.Trim();
            fiyat = nud_fiyat.Value;
            stok = Convert.ToInt32(nud_stok.Value);

            if (string.IsNullOrWhiteSpace(urunAdi))
            {
                MessageBox.Show("Lütfen ürün adını giriniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_urun_adi.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(kategori))
            {
                MessageBox.Show("Lütfen ürün kategorisini seçiniz veya yazınız.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmb_kategori.Focus();
                return false;
            }

            return true;
        }

        private void FormuTemizle()
        {
            _seciliUrunId = null;
            txt_urun_adi.Clear();
            if (cmb_kategori.Items.Count > 0) cmb_kategori.SelectedIndex = 0;
            nud_fiyat.Value = 45;
            nud_stok.Value = 50;

            lbl_secili_bilgi.Text = "● Yeni Kayıt Modu";
            lbl_secili_bilgi.ForeColor = ThemeHelper.AccentMint;
            dgv_urunler.ClearSelection();
            KartSecimleriniYenile();
            txt_urun_adi.Focus();
        }

        private void btn_gorunum_degistir_Click(object sender, EventArgs e)
        {
            _kartGorunumuAktif = !_kartGorunumuAktif;
            GorunumuUygula();
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            string urunAdi, kategori;
            decimal fiyat;
            int stok;
            if (!FormuDogrula(out urunAdi, out kategori, out fiyat, out stok)) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Urun_Insert",
                    new SqlParameter("@urun_adi", SqlDbType.NVarChar, 100) { Value = urunAdi },
                    new SqlParameter("@kategori", SqlDbType.NVarChar, 40) { Value = kategori },
                    new SqlParameter("@fiyat", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = fiyat },
                    new SqlParameter("@stok", SqlDbType.Int) { Value = stok }
                );

                MessageBox.Show("Kafe ürünü başarıyla eklendi ve işlem logu oluşturuldu!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                VerileriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Ürün eklenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliUrunId.HasValue)
            {
                MessageBox.Show("Lütfen güncellemek için listeden veya kartlardan bir ürün seçiniz.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string urunAdi, kategori;
            decimal fiyat;
            int stok;
            if (!FormuDogrula(out urunAdi, out kategori, out fiyat, out stok)) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Urun_Update",
                    new SqlParameter("@urun_id", SqlDbType.Int) { Value = _seciliUrunId.Value },
                    new SqlParameter("@urun_adi", SqlDbType.NVarChar, 100) { Value = urunAdi },
                    new SqlParameter("@kategori", SqlDbType.NVarChar, 40) { Value = kategori },
                    new SqlParameter("@fiyat", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = fiyat },
                    new SqlParameter("@stok", SqlDbType.Int) { Value = stok }
                );

                MessageBox.Show("Ürün bilgileri güncellendi ve işlem loguna kaydedildi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                VerileriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Ürün güncellenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (!_seciliUrunId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için listeden veya kartlardan bir ürün seçiniz.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                string.Format("'{0}' (ID: #{1}) ürününü silmek istediğinize emin misiniz?",
                    txt_urun_adi.Text.Trim(), _seciliUrunId.Value),
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Urun_Delete",
                    new SqlParameter("@urun_id", SqlDbType.Int) { Value = _seciliUrunId.Value }
                );

                MessageBox.Show("Ürün kaydı silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                VerileriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Ürün silinemedi."),
                    "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btn_yenile_Click(object sender, EventArgs e)
        {
            txt_arama.Clear();
            VerileriListele();
        }

        private void txt_arama_TextChanged(object sender, EventArgs e)
        {
            AramaFiltresiniUygula();
        }

        private void dgv_urunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgv_urunler.Rows.Count) return;

            DataGridViewRow row = dgv_urunler.Rows[e.RowIndex];
            if (row.Cells["ID"].Value == null || row.Cells["ID"].Value == DBNull.Value) return;

            int urunId = Convert.ToInt32(row.Cells["ID"].Value);
            string urunAdi = Convert.ToString(row.Cells["ÜRÜN ADI"].Value);
            string kategori = Convert.ToString(row.Cells["KATEGORİ"].Value);
            decimal fiyat = Convert.ToDecimal(row.Cells["FİYAT"].Value);
            int stok = Convert.ToInt32(row.Cells["STOK"].Value);

            UrunSeciminiFormaYukle(urunId, urunAdi, kategori, fiyat, stok);
            KartSecimleriniYenile();
        }

        private void dgv_urunler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgv_urunler.Columns[e.ColumnIndex].Name == "STOK" && e.Value != null && e.Value != DBNull.Value)
            {
                int stok;
                if (!int.TryParse(e.Value.ToString(), out stok)) return;

                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

                if (stok <= KritikStokEsigi)
                {
                    e.Value = stok == 0
                        ? "0  ⚠ TÜKENDİ"
                        : string.Format("{0}  ⚠ KRİTİK STOK", stok);
                    e.FormattingApplied = true;
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.BackColor = Color.FromArgb(145, 34, 42);
                    e.CellStyle.SelectionBackColor = ThemeHelper.AccentDanger;
                }
                else if (stok <= 25)
                {
                    e.CellStyle.ForeColor = ThemeHelper.AccentAmberHover;
                }
                else
                {
                    e.CellStyle.ForeColor = ThemeHelper.AccentMint;
                }
            }
        }
    }
}
