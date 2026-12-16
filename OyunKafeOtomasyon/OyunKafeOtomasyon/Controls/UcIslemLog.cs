using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon.Controls
{
    public partial class UcIslemLog : UserControl
    {
        private DataTable _tablo;
        private bool _hazirlaniyor = true;

        public UcIslemLog()
        {
            InitializeComponent();
            StilleriUygula();
            pnl_toolbar.Resize += (s, e) => AracCubuguHizala();
        }

        private void StilleriUygula()
        {
            ThemeHelper.StyleInput(cmb_islem_tipi);
            ThemeHelper.StyleInput(txt_arama);
            ThemeHelper.StyleButton(btn_yenile, ButtonVariant.Info);
            ThemeHelper.StyleDataGridView(dgv_loglar);

            if (cmb_islem_tipi.Items.Count > 0)
            {
                cmb_islem_tipi.SelectedIndex = 0;
            }
            _hazirlaniyor = false;
        }

        private void AracCubuguHizala()
        {
            if (pnl_toolbar == null || btn_yenile == null) return;

            int sag = pnl_toolbar.ClientSize.Width;
            btn_yenile.Location = new Point(Math.Max(500, sag - btn_yenile.Width), 10);
            txt_arama.Location = new Point(btn_yenile.Left - txt_arama.Width - 10, 12);
            lbl_arama.Location = new Point(txt_arama.Left - lbl_arama.Width - 6, 16);
            cmb_islem_tipi.Location = new Point(lbl_arama.Left - cmb_islem_tipi.Width - 14, 12);
            lbl_filtre.Location = new Point(cmb_islem_tipi.Left - lbl_filtre.Width - 6, 16);
        }

        private void UcIslemLog_Load(object sender, EventArgs e)
        {
            AracCubuguHizala();
            if (this.DesignMode) return;

            LoglariListele();
        }

        public void LoglariListele()
        {
            try
            {
                string seciliTip = cmb_islem_tipi.SelectedItem != null
                    ? cmb_islem_tipi.SelectedItem.ToString()
                    : "Tümü";

                object paramDeger = string.Equals(seciliTip, "Tümü", StringComparison.OrdinalIgnoreCase)
                    ? (object)DBNull.Value
                    : seciliTip;

                _tablo = DbHelper.ExecuteStoredProcedure(
                    "sp_IslemLog_Select",
                    new SqlParameter("@islem_tipi", SqlDbType.NVarChar, 20) { Value = paramDeger });

                dgv_loglar.DataSource = _tablo;
                KolonlariDuzenle();
                OzetKartlariniGuncelle();
                AramaFiltresiniUygula();
                dgv_loglar.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "İşlem logları listelenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KolonlariDuzenle()
        {
            if (dgv_loglar.Columns.Contains("LOG ID"))
            {
                dgv_loglar.Columns["LOG ID"].FillWeight = 45;
            }
            if (dgv_loglar.Columns.Contains("ÜRÜN ID"))
            {
                dgv_loglar.Columns["ÜRÜN ID"].Visible = false;
            }
            if (dgv_loglar.Columns.Contains("ÜRÜN ADI"))
            {
                dgv_loglar.Columns["ÜRÜN ADI"].FillWeight = 110;
            }
            if (dgv_loglar.Columns.Contains("İŞLEM TİPİ"))
            {
                dgv_loglar.Columns["İŞLEM TİPİ"].FillWeight = 95;
            }
            if (dgv_loglar.Columns.Contains("AÇIKLAMA"))
            {
                dgv_loglar.Columns["AÇIKLAMA"].FillWeight = 260;
            }
            if (dgv_loglar.Columns.Contains("LOG TARİHİ"))
            {
                dgv_loglar.Columns["LOG TARİHİ"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
                dgv_loglar.Columns["LOG TARİHİ"].FillWeight = 105;
            }
        }

        private void OzetKartlariniGuncelle()
        {
            if (_tablo == null) return;

            int toplam = _tablo.Rows.Count;
            int satis = 0;
            int iade = 0;
            int urunVeGuncelle = 0;

            foreach (DataRow row in _tablo.Rows)
            {
                string tip = row["İŞLEM TİPİ"] != DBNull.Value ? row["İŞLEM TİPİ"].ToString().Trim() : string.Empty;
                if (tip == "OTURUM_SATIS") satis++;
                else if (tip == "STOK_IADE") iade++;
                else urunVeGuncelle++;
            }

            lbl_kpi_toplam_deger.Text = toplam.ToString();
            lbl_kpi_satis_deger.Text = satis.ToString();
            lbl_kpi_iade_deger.Text = iade.ToString();
            lbl_kpi_urun_deger.Text = urunVeGuncelle.ToString();
        }

        private void AramaFiltresiniUygula()
        {
            if (_tablo == null)
            {
                lbl_kayit_sayisi.Text = "0 kayıt listeleniyor";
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
                    "CONVERT([AÇIKLAMA], 'System.String') LIKE '%{0}%' OR " +
                    "CONVERT([İŞLEM TİPİ], 'System.String') LIKE '%{0}%'",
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

        private void cmb_islem_tipi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_hazirlaniyor) return;
            LoglariListele();
        }

        private void txt_arama_TextChanged(object sender, EventArgs e)
        {
            AramaFiltresiniUygula();
        }

        private void btn_yenile_Click(object sender, EventArgs e)
        {
            txt_arama.Clear();
            LoglariListele();
        }

        private void dgv_loglar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;

            if (dgv_loglar.Columns[e.ColumnIndex].Name == "İŞLEM TİPİ")
            {
                string tip = e.Value.ToString().Trim();
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                if (tip == "OTURUM_SATIS" || tip == "URUN_EKLE")
                {
                    e.CellStyle.ForeColor = ThemeHelper.AccentMint;
                }
                else if (tip == "STOK_IADE")
                {
                    e.CellStyle.ForeColor = ThemeHelper.AccentDangerHover;
                }
                else
                {
                    e.CellStyle.ForeColor = ThemeHelper.AccentAmberHover;
                }
            }
        }
    }
}
