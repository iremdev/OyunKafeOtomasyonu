using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon.Controls
{
    public partial class UcMusteriler : UserControl
    {
        private DataTable _musteriTablosu;
        private int? _seciliMusteriId = null;

        public UcMusteriler()
        {
            InitializeComponent();
            StilleriUygula();
            pnl_grid_header.Resize += (s, e) => AramaKutusuHizala();
        }

        private void AramaKutusuHizala()
        {
            if (pnl_grid_header == null || txt_arama == null || lbl_arama == null)
            {
                return;
            }

            txt_arama.Location = new Point(Math.Max(180, pnl_grid_header.ClientSize.Width - txt_arama.Width), 10);
            lbl_arama.Location = new Point(txt_arama.Left - lbl_arama.Width - 8, 14);
        }

        private void StilleriUygula()
        {
            ThemeHelper.StyleInput(txt_m_ad);
            ThemeHelper.StyleInput(txt_m_soyad);
            ThemeHelper.StyleInput(msk_m_tel);
            ThemeHelper.StyleInput(cmb_m_uyelik);
            ThemeHelper.StyleInput(txt_arama);

            ThemeHelper.StyleButton(btn_m_ekle, ButtonVariant.Primary);
            ThemeHelper.StyleButton(btn_m_guncelle, ButtonVariant.Warning);
            ThemeHelper.StyleButton(btn_m_temizle, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btn_m_yenile, ButtonVariant.Info);
            ThemeHelper.StyleButton(btn_m_sil, ButtonVariant.Danger);

            ThemeHelper.StyleDataGridView(dgv_musteriler);

            if (cmb_m_uyelik.Items.Count > 0)
            {
                cmb_m_uyelik.SelectedIndex = 0;
            }
        }

        private void UcMusteriler_Load(object sender, EventArgs e)
        {
            AramaKutusuHizala();
            if (this.DesignMode)
            {
                return;
            }

            MusterileriListele();
        }

        public void MusterileriListele()
        {
            try
            {
                _musteriTablosu = DbHelper.ExecuteStoredProcedure("sp_Musteri_Select");
                dgv_musteriler.DataSource = _musteriTablosu;
                KolonlariDuzenle();
                OzetKartlariniGuncelle();
                AramaFiltresiniUygula();
                dgv_musteriler.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Müşteriler listelenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KolonlariDuzenle()
        {
            if (dgv_musteriler.Columns.Count == 0)
            {
                return;
            }

            if (dgv_musteriler.Columns.Contains("ID"))
            {
                dgv_musteriler.Columns["ID"].FillWeight = 40;
            }

            if (dgv_musteriler.Columns.Contains("KAYIT TARİHİ"))
            {
                dgv_musteriler.Columns["KAYIT TARİHİ"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dgv_musteriler.Columns["KAYIT TARİHİ"].FillWeight = 115;
            }

            if (dgv_musteriler.Columns.Contains("ÜYELİK TİPİ"))
            {
                dgv_musteriler.Columns["ÜYELİK TİPİ"].FillWeight = 80;
            }
        }

        private void OzetKartlariniGuncelle()
        {
            if (_musteriTablosu == null)
            {
                return;
            }

            int toplam = _musteriTablosu.Rows.Count;
            int vip = 0;
            int standart = 0;

            foreach (DataRow row in _musteriTablosu.Rows)
            {
                string uyelik = row["ÜYELİK TİPİ"] != DBNull.Value
                    ? row["ÜYELİK TİPİ"].ToString().Trim()
                    : string.Empty;

                if (string.Equals(uyelik, "VIP", StringComparison.OrdinalIgnoreCase))
                {
                    vip++;
                }
                else
                {
                    standart++;
                }
            }

            lbl_kpi_toplam_deger.Text = toplam.ToString();
            lbl_kpi_vip_deger.Text = vip.ToString();
            lbl_kpi_standart_deger.Text = standart.ToString();
        }

        private void AramaFiltresiniUygula()
        {
            if (_musteriTablosu == null)
            {
                lbl_kayit_sayisi.Text = "0 kayıt listeleniyor";
                return;
            }

            string aranan = txt_arama.Text.Trim();
            DataView dv = _musteriTablosu.DefaultView;

            if (string.IsNullOrEmpty(aranan))
            {
                dv.RowFilter = string.Empty;
            }
            else
            {
                string guvenli = EscapeLikeValue(aranan);
                dv.RowFilter = string.Format(
                    "CONVERT([AD], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([SOYAD], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([TELEFON], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([ÜYELİK TİPİ], 'System.String') LIKE '%{0}%'",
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

        private static string SadeceRakamlar(string metin)
        {
            if (string.IsNullOrEmpty(metin))
            {
                return string.Empty;
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < metin.Length; i++)
            {
                if (char.IsDigit(metin[i]))
                {
                    sb.Append(metin[i]);
                }
            }
            return sb.ToString();
        }

        private bool FormuDogrula(out string ad, out string soyad, out string telefon, out string uyelik)
        {
            ad = txt_m_ad.Text.Trim();
            soyad = txt_m_soyad.Text.Trim();
            uyelik = cmb_m_uyelik.SelectedItem != null ? cmb_m_uyelik.SelectedItem.ToString() : string.Empty;
            telefon = SadeceRakamlar(msk_m_tel.Text);

            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Lütfen müşteri adını giriniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_m_ad.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(soyad))
            {
                MessageBox.Show("Lütfen müşteri soyadını giriniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_m_soyad.Focus();
                return false;
            }

            if (!msk_m_tel.MaskCompleted || telefon.Length != 11)
            {
                MessageBox.Show("Lütfen 11 haneli geçerli bir telefon numarası giriniz (Örn: 0 (5XX) XXX XX XX).",
                    "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                msk_m_tel.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(uyelik))
            {
                MessageBox.Show("Lütfen üyelik tipini seçiniz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmb_m_uyelik.Focus();
                return false;
            }

            return true;
        }

        private void FormuTemizle()
        {
            _seciliMusteriId = null;
            txt_m_ad.Clear();
            txt_m_soyad.Clear();
            msk_m_tel.Clear();
            cmb_m_uyelik.SelectedIndex = 0;

            lbl_secili_bilgi.Text = "● Yeni Kayıt Modu";
            lbl_secili_bilgi.ForeColor = ThemeHelper.AccentMint;
            dgv_musteriler.ClearSelection();
            txt_m_ad.Focus();
        }

        private void btn_m_ekle_Click(object sender, EventArgs e)
        {
            string ad, soyad, telefon, uyelik;
            if (!FormuDogrula(out ad, out soyad, out telefon, out uyelik))
            {
                return;
            }

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Musteri_Insert",
                    new SqlParameter("@musteri_ad", SqlDbType.NVarChar, 50) { Value = ad },
                    new SqlParameter("@musteri_soyad", SqlDbType.NVarChar, 50) { Value = soyad },
                    new SqlParameter("@telefon", SqlDbType.NVarChar, 15) { Value = telefon },
                    new SqlParameter("@uyelik_tipi", SqlDbType.NVarChar, 20) { Value = uyelik }
                );

                MessageBox.Show("Müşteri başarıyla eklendi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                FormuTemizle();
                MusterileriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Müşteri eklenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_m_guncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliMusteriId.HasValue)
            {
                MessageBox.Show("Lütfen güncellemek için önce listeden bir müşteri seçiniz.",
                    "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ad, soyad, telefon, uyelik;
            if (!FormuDogrula(out ad, out soyad, out telefon, out uyelik))
            {
                return;
            }

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Musteri_Update",
                    new SqlParameter("@musteri_id", SqlDbType.Int) { Value = _seciliMusteriId.Value },
                    new SqlParameter("@musteri_ad", SqlDbType.NVarChar, 50) { Value = ad },
                    new SqlParameter("@musteri_soyad", SqlDbType.NVarChar, 50) { Value = soyad },
                    new SqlParameter("@telefon", SqlDbType.NVarChar, 15) { Value = telefon },
                    new SqlParameter("@uyelik_tipi", SqlDbType.NVarChar, 20) { Value = uyelik }
                );

                MessageBox.Show("Müşteri bilgileri başarıyla güncellendi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                FormuTemizle();
                MusterileriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Müşteri güncellenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_m_sil_Click(object sender, EventArgs e)
        {
            if (!_seciliMusteriId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için listeden bir müşteri seçiniz.",
                    "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string musteriTamAd = (txt_m_ad.Text + " " + txt_m_soyad.Text).Trim();
            DialogResult onay = MessageBox.Show(
                string.Format("'{0}' (ID: #{1}) adlı müşteriyi silmek istediğinize emin misiniz?",
                    musteriTamAd, _seciliMusteriId.Value),
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DbHelper.ExecuteNonQueryStoredProcedure(
                    "sp_Musteri_Delete",
                    new SqlParameter("@musteri_id", SqlDbType.Int) { Value = _seciliMusteriId.Value }
                );

                MessageBox.Show("Müşteri kaydı silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                FormuTemizle();
                MusterileriListele();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Müşteri silinemedi."),
                    "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_m_temizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btn_m_yenile_Click(object sender, EventArgs e)
        {
            txt_arama.Clear();
            MusterileriListele();
        }

        private void txt_arama_TextChanged(object sender, EventArgs e)
        {
            AramaFiltresiniUygula();
        }

        private void dgv_musteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgv_musteriler.Rows.Count)
            {
                return;
            }

            DataGridViewRow row = dgv_musteriler.Rows[e.RowIndex];
            if (row.Cells["ID"].Value == null || row.Cells["ID"].Value == DBNull.Value)
            {
                return;
            }

            _seciliMusteriId = Convert.ToInt32(row.Cells["ID"].Value);
            txt_m_ad.Text = Convert.ToString(row.Cells["AD"].Value);
            txt_m_soyad.Text = Convert.ToString(row.Cells["SOYAD"].Value);

            string telRakam = SadeceRakamlar(Convert.ToString(row.Cells["TELEFON"].Value));
            if (telRakam.Length == 11 && telRakam.StartsWith("0"))
            {
                telRakam = telRakam.Substring(1);
            }
            msk_m_tel.Text = telRakam;

            string uyelik = Convert.ToString(row.Cells["ÜYELİK TİPİ"].Value);
            int idx = cmb_m_uyelik.FindStringExact(uyelik);
            cmb_m_uyelik.SelectedIndex = idx >= 0 ? idx : 0;

            lbl_secili_bilgi.Text = string.Format("✎ Düzenleme Modu • Kayıt ID: #{0}", _seciliMusteriId.Value);
            lbl_secili_bilgi.ForeColor = ThemeHelper.AccentAmberHover;
        }

        private void dgv_musteriler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgv_musteriler.Columns[e.ColumnIndex].Name == "ÜYELİK TİPİ" && e.Value != null)
            {
                string deger = e.Value.ToString().Trim();
                if (string.Equals(deger, "VIP", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = ThemeHelper.AccentMint;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
            }
        }
    }
}
