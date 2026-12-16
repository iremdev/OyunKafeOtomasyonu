using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon.Controls
{
    public partial class UcOturumlar : UserControl
    {
        private DataTable _oturumTablosu;
        private DataTable _masaTablosu;
        private DataTable _urunTablosu;
        private int? _seciliOturumId = null;
        private bool _secimlerYukleniyor = false;

        public UcOturumlar()
        {
            InitializeComponent();
            StilleriUygula();
            pnl_grid_header.Resize += (s, e) => AramaKutusuHizala();
        }

        private void StilleriUygula()
        {
            ThemeHelper.StyleInput(cmb_musteri);
            ThemeHelper.StyleInput(cmb_masa);
            ThemeHelper.StyleInput(cmb_urun);
            ThemeHelper.StyleInput(nud_sure);
            ThemeHelper.StyleInput(nud_adet);
            ThemeHelper.StyleInput(txt_arama);

            ThemeHelper.StyleButton(btn_ekle, ButtonVariant.Primary);
            ThemeHelper.StyleButton(btn_guncelle, ButtonVariant.Warning);
            ThemeHelper.StyleButton(btn_temizle, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btn_yenile, ButtonVariant.Info);
            ThemeHelper.StyleButton(btn_sil, ButtonVariant.Danger);

            ThemeHelper.StyleDataGridView(dgv_oturumlar);
        }

        private void AramaKutusuHizala()
        {
            if (pnl_grid_header == null || txt_arama == null || lbl_arama == null) return;

            txt_arama.Location = new Point(Math.Max(180, pnl_grid_header.ClientSize.Width - txt_arama.Width), 10);
            lbl_arama.Location = new Point(txt_arama.Left - lbl_arama.Width - 8, 14);
        }

        private void UcOturumlar_Load(object sender, EventArgs e)
        {
            AramaKutusuHizala();
            if (this.DesignMode) return;

            VerileriYenile();
        }

        public void VerileriYenile()
        {
            SecimListeleriniDoldur();
            OturumlariListele();
            TahminiTutariHesapla();
        }

        private void SecimListeleriniDoldur()
        {
            _secimlerYukleniyor = true;
            try
            {
                // Musteriler (sp_Musteri_Select)
                DataTable dtMusteri = DbHelper.ExecuteStoredProcedure("sp_Musteri_Select");
                dtMusteri.Columns.Add("GORUNUM", typeof(string));
                foreach (DataRow r in dtMusteri.Rows)
                {
                    r["GORUNUM"] = string.Format("{0} {1} ({2})", r["AD"], r["SOYAD"], r["ÜYELİK TİPİ"]);
                }
                cmb_musteri.DataSource = dtMusteri;
                cmb_musteri.DisplayMember = "GORUNUM";
                cmb_musteri.ValueMember = "ID";

                // Masalar (sp_Masa_Select)
                _masaTablosu = DbHelper.ExecuteStoredProcedure("sp_Masa_Select");
                _masaTablosu.Columns.Add("GORUNUM", typeof(string));
                foreach (DataRow r in _masaTablosu.Rows)
                {
                    r["GORUNUM"] = string.Format("{0} — {1} ({2:N2} TL/sa)",
                        r["MASA ADI"], r["OYUN TÜRÜ"], Convert.ToDecimal(r["SAATLİK ÜCRET"]));
                }
                cmb_masa.DataSource = _masaTablosu;
                cmb_masa.DisplayMember = "GORUNUM";
                cmb_masa.ValueMember = "ID";

                // Kafe Urunleri (sp_Urun_Select)
                _urunTablosu = DbHelper.ExecuteStoredProcedure("sp_Urun_Select");
                _urunTablosu.Columns.Add("GORUNUM", typeof(string));
                foreach (DataRow r in _urunTablosu.Rows)
                {
                    r["GORUNUM"] = string.Format("{0} — {1:N2} TL (Stok: {2})",
                        r["ÜRÜN ADI"], Convert.ToDecimal(r["FİYAT"]), r["STOK"]);
                }
                cmb_urun.DataSource = _urunTablosu;
                cmb_urun.DisplayMember = "GORUNUM";
                cmb_urun.ValueMember = "ID";
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Seçim listeleri yüklenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _secimlerYukleniyor = false;
            }
        }

        private void OturumlariListele()
        {
            try
            {
                _oturumTablosu = DbHelper.ExecuteStoredProcedure("sp_Oturum_Select");
                dgv_oturumlar.DataSource = _oturumTablosu;
                KolonlariDuzenle();
                OzetKartlariniGuncelle();
                AramaFiltresiniUygula();
                dgv_oturumlar.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Oturumlar listelenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KolonlariDuzenle()
        {
            string[] gizliKolonlar = new string[] { "MUSTERI_ID", "MASA_ID", "URUN_ID" };
            for (int i = 0; i < gizliKolonlar.Length; i++)
            {
                if (dgv_oturumlar.Columns.Contains(gizliKolonlar[i]))
                {
                    dgv_oturumlar.Columns[gizliKolonlar[i]].Visible = false;
                }
            }

            if (dgv_oturumlar.Columns.Contains("ID"))
            {
                dgv_oturumlar.Columns["ID"].FillWeight = 35;
            }

            if (dgv_oturumlar.Columns.Contains("SÜRE (SAAT)"))
            {
                dgv_oturumlar.Columns["SÜRE (SAAT)"].FillWeight = 60;
            }

            if (dgv_oturumlar.Columns.Contains("ÜRÜN ADET"))
            {
                dgv_oturumlar.Columns["ÜRÜN ADET"].FillWeight = 60;
            }

            if (dgv_oturumlar.Columns.Contains("TOPLAM TUTAR"))
            {
                dgv_oturumlar.Columns["TOPLAM TUTAR"].DefaultCellStyle.Format = "N2";
                dgv_oturumlar.Columns["TOPLAM TUTAR"].DefaultCellStyle.ForeColor = ThemeHelper.AccentMint;
                dgv_oturumlar.Columns["TOPLAM TUTAR"].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                dgv_oturumlar.Columns["TOPLAM TUTAR"].FillWeight = 80;
            }

            if (dgv_oturumlar.Columns.Contains("İŞLEM TARİHİ"))
            {
                dgv_oturumlar.Columns["İŞLEM TARİHİ"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dgv_oturumlar.Columns["İŞLEM TARİHİ"].FillWeight = 105;
            }
        }

        private void OzetKartlariniGuncelle()
        {
            if (_oturumTablosu == null) return;

            int toplamOturum = _oturumTablosu.Rows.Count;
            decimal toplamCiro = 0m;
            int toplamSaat = 0;

            foreach (DataRow row in _oturumTablosu.Rows)
            {
                if (row["TOPLAM TUTAR"] != DBNull.Value)
                {
                    toplamCiro += Convert.ToDecimal(row["TOPLAM TUTAR"]);
                }
                if (row["SÜRE (SAAT)"] != DBNull.Value)
                {
                    toplamSaat += Convert.ToInt32(row["SÜRE (SAAT)"]);
                }
            }

            lbl_kpi_oturum_deger.Text = toplamOturum.ToString();
            lbl_kpi_ciro_deger.Text = string.Format("{0:N2} TL", toplamCiro);
            lbl_kpi_saat_deger.Text = string.Format("{0} Saat", toplamSaat);
        }

        private void HesaplamaDegisti(object sender, EventArgs e)
        {
            if (_secimlerYukleniyor) return;
            TahminiTutariHesapla();
        }

        private void TahminiTutariHesapla()
        {
            decimal saatlikUcret = 0m;
            decimal urunFiyat = 0m;

            DataRowView masaRow = cmb_masa.SelectedItem as DataRowView;
            if (masaRow != null && masaRow["SAATLİK ÜCRET"] != DBNull.Value)
            {
                saatlikUcret = Convert.ToDecimal(masaRow["SAATLİK ÜCRET"]);
            }

            DataRowView urunRow = cmb_urun.SelectedItem as DataRowView;
            if (urunRow != null && urunRow["FİYAT"] != DBNull.Value)
            {
                urunFiyat = Convert.ToDecimal(urunRow["FİYAT"]);
            }

            decimal toplam = (saatlikUcret * nud_sure.Value) + (urunFiyat * nud_adet.Value);
            lbl_tahmini_tutar.Text = string.Format("{0:N2} TL", toplam);
        }

        private void AramaFiltresiniUygula()
        {
            if (_oturumTablosu == null)
            {
                lbl_kayit_sayisi.Text = "0 kayıt listeleniyor";
                return;
            }

            string aranan = txt_arama.Text.Trim();
            DataView dv = _oturumTablosu.DefaultView;
            if (string.IsNullOrEmpty(aranan))
            {
                dv.RowFilter = string.Empty;
            }
            else
            {
                string guvenli = EscapeLikeValue(aranan);
                dv.RowFilter = string.Format(
                    "CONVERT([MÜŞTERİ], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([MASA], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([OYUN TÜRÜ], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([KAFE ÜRÜNÜ], 'System.String') LIKE '%{0}%'",
                    guvenli);
            }

            lbl_kayit_sayisi.Text = string.Format("{0} kayıt listeleniyor", dv.Count);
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

        private bool FormuDogrula(out int musteriId, out int masaId, out int urunId, out byte sure, out byte adet)
        {
            musteriId = 0;
            masaId = 0;
            urunId = 0;
            sure = Convert.ToByte(nud_sure.Value);
            adet = Convert.ToByte(nud_adet.Value);

            if (cmb_musteri.SelectedValue == null || cmb_masa.SelectedValue == null || cmb_urun.SelectedValue == null)
            {
                MessageBox.Show("Lütfen müşteri, masa ve kafe ürünü seçimlerini eksiksiz yapınız.",
                    "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            musteriId = Convert.ToInt32(cmb_musteri.SelectedValue);
            masaId = Convert.ToInt32(cmb_masa.SelectedValue);
            urunId = Convert.ToInt32(cmb_urun.SelectedValue);
            return true;
        }

        private void FormuTemizle()
        {
            _seciliOturumId = null;
            if (cmb_musteri.Items.Count > 0) cmb_musteri.SelectedIndex = 0;
            if (cmb_masa.Items.Count > 0) cmb_masa.SelectedIndex = 0;
            if (cmb_urun.Items.Count > 0) cmb_urun.SelectedIndex = 0;
            nud_sure.Value = 2;
            nud_adet.Value = 1;

            lbl_secili_bilgi.Text = "● Yeni Oturum Modu";
            lbl_secili_bilgi.ForeColor = ThemeHelper.AccentMint;
            dgv_oturumlar.ClearSelection();
            TahminiTutariHesapla();
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            int musteriId, masaId, urunId;
            byte sure, adet;
            if (!FormuDogrula(out musteriId, out masaId, out urunId, out sure, out adet)) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Oturum_Insert",
                    new SqlParameter("@musteri_id", SqlDbType.Int) { Value = musteriId },
                    new SqlParameter("@masa_id", SqlDbType.Int) { Value = masaId },
                    new SqlParameter("@urun_id", SqlDbType.Int) { Value = urunId },
                    new SqlParameter("@sure_saat", SqlDbType.TinyInt) { Value = sure },
                    new SqlParameter("@urun_adet", SqlDbType.TinyInt) { Value = adet }
                );

                MessageBox.Show("Oturum kaydedildi! Trigger ile ürün stoğu düşüldü ve işlem logu eklendi.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                VerileriYenile();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Oturum kaydedilemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliOturumId.HasValue)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir oturum seçiniz.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int musteriId, masaId, urunId;
            byte sure, adet;
            if (!FormuDogrula(out musteriId, out masaId, out urunId, out sure, out adet)) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Oturum_Update",
                    new SqlParameter("@oturum_id", SqlDbType.Int) { Value = _seciliOturumId.Value },
                    new SqlParameter("@musteri_id", SqlDbType.Int) { Value = musteriId },
                    new SqlParameter("@masa_id", SqlDbType.Int) { Value = masaId },
                    new SqlParameter("@urun_id", SqlDbType.Int) { Value = urunId },
                    new SqlParameter("@sure_saat", SqlDbType.TinyInt) { Value = sure },
                    new SqlParameter("@urun_adet", SqlDbType.TinyInt) { Value = adet }
                );

                MessageBox.Show("Oturum güncellendi! Stok farkı ve işlem logu Trigger ile otomatik düzenlendi.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                VerileriYenile();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Oturum güncellenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (!_seciliOturumId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için listeden bir oturum seçiniz.", "Seçim Gerekli",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                string.Format("Oturum #{0} kaydını silmek istediğinize emin misiniz?\n(Satılan ürün adedi Trigger tarafından stoğa otomatik iade edilecektir.)",
                    _seciliOturumId.Value),
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes) return;

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Oturum_Delete",
                    new SqlParameter("@oturum_id", SqlDbType.Int) { Value = _seciliOturumId.Value }
                );

                MessageBox.Show("Oturum silindi, ürün stoğu iade edildi ve iade logu oluşturuldu.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                VerileriYenile();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Oturum silinemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btn_yenile_Click(object sender, EventArgs e)
        {
            txt_arama.Clear();
            VerileriYenile();
        }

        private void txt_arama_TextChanged(object sender, EventArgs e)
        {
            AramaFiltresiniUygula();
        }

        private void dgv_oturumlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgv_oturumlar.Rows.Count) return;

            DataGridViewRow row = dgv_oturumlar.Rows[e.RowIndex];
            if (row.Cells["ID"].Value == null || row.Cells["ID"].Value == DBNull.Value) return;

            _seciliOturumId = Convert.ToInt32(row.Cells["ID"].Value);

            if (row.Cells["MUSTERI_ID"].Value != DBNull.Value)
                cmb_musteri.SelectedValue = Convert.ToInt32(row.Cells["MUSTERI_ID"].Value);

            if (row.Cells["MASA_ID"].Value != DBNull.Value)
                cmb_masa.SelectedValue = Convert.ToInt32(row.Cells["MASA_ID"].Value);

            if (row.Cells["URUN_ID"].Value != DBNull.Value)
                cmb_urun.SelectedValue = Convert.ToInt32(row.Cells["URUN_ID"].Value);

            byte sure = Convert.ToByte(row.Cells["SÜRE (SAAT)"].Value);
            if (sure >= nud_sure.Minimum && sure <= nud_sure.Maximum) nud_sure.Value = sure;

            byte adet = Convert.ToByte(row.Cells["ÜRÜN ADET"].Value);
            if (adet >= nud_adet.Minimum && adet <= nud_adet.Maximum) nud_adet.Value = adet;

            lbl_secili_bilgi.Text = string.Format("✎ Düzenleme Modu • Oturum ID: #{0}", _seciliOturumId.Value);
            lbl_secili_bilgi.ForeColor = ThemeHelper.AccentAmberHover;
            TahminiTutariHesapla();
        }
    }
}
