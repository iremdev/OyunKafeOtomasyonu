using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon.Controls
{
    public partial class UcDashboard : UserControl
    {
        public UcDashboard()
        {
            InitializeComponent();
            ThemeHelper.StyleButton(btn_yenile, ButtonVariant.Info);
            ThemeHelper.StyleDataGridView(dgv_oyun_ozet);
            ThemeHelper.StyleDataGridView(dgv_son_loglar);
            pnl_top.Resize += (s, e) => YenileButonuHizala();
        }

        private void YenileButonuHizala()
        {
            if (pnl_top == null || btn_yenile == null) return;
            btn_yenile.Location = new Point(Math.Max(420, pnl_top.ClientSize.Width - btn_yenile.Width - 22), 10);
        }

        private void UcDashboard_Load(object sender, EventArgs e)
        {
            YenileButonuHizala();
            if (this.DesignMode) return;

            VerileriYenile();
        }

        public void VerileriYenile()
        {
            try
            {
                // 1) KPI Ozeti (sp_Rapor_GenelOzet)
                DataTable dtOzet = DbHelper.ExecuteStoredProcedure(
                    "sp_Rapor_GenelOzet",
                    new SqlParameter("@kritik_esik", SqlDbType.Int) { Value = 30 });

                if (dtOzet.Rows.Count > 0)
                {
                    DataRow r = dtOzet.Rows[0];
                    decimal toplamCiro = r["ToplamCiro"] != DBNull.Value ? Convert.ToDecimal(r["ToplamCiro"]) : 0m;
                    int toplamOturum = r["ToplamOturum"] != DBNull.Value ? Convert.ToInt32(r["ToplamOturum"]) : 0;
                    int toplamMusteri = r["ToplamMusteri"] != DBNull.Value ? Convert.ToInt32(r["ToplamMusteri"]) : 0;
                    int vipMusteri = r["VipMusteri"] != DBNull.Value ? Convert.ToInt32(r["VipMusteri"]) : 0;
                    int toplamMasa = r["ToplamMasa"] != DBNull.Value ? Convert.ToInt32(r["ToplamMasa"]) : 0;
                    int musaitMasa = r["MusaitMasa"] != DBNull.Value ? Convert.ToInt32(r["MusaitMasa"]) : 0;
                    int kritikStok = r["KritikStokUrun"] != DBNull.Value ? Convert.ToInt32(r["KritikStokUrun"]) : 0;
                    int toplamLog = r["ToplamLog"] != DBNull.Value ? Convert.ToInt32(r["ToplamLog"]) : 0;

                    lbl_k1_deger.Text = string.Format("{0:N2} TL", toplamCiro);
                    lbl_k1_alt.Text = string.Format("{0} tamamlanan oturum", toplamOturum);

                    lbl_k2_deger.Text = toplamMusteri.ToString();
                    lbl_k2_alt.Text = string.Format("{0} VIP • {1} Standart üye", vipMusteri, Math.Max(0, toplamMusteri - vipMusteri));

                    lbl_k3_deger.Text = string.Format("{0} / {1}", musaitMasa, toplamMasa);
                    lbl_k3_alt.Text = string.Format("{0} masa şu an müsait", musaitMasa);

                    lbl_k4_deger.Text = string.Format("{0} Ürün", kritikStok);
                    lbl_k4_alt.Text = string.Format("{0} Trigger işlem logu", toplamLog);
                }

                // 2) En Cok Oynanan Oyun Turleri
                DataTable dtOyun = DbHelper.ExecuteStoredProcedure("sp_Rapor_EnCokOynananOyunTuru");
                dgv_oyun_ozet.DataSource = dtOyun;
                if (dgv_oyun_ozet.Columns.Contains("TÜR ID")) dgv_oyun_ozet.Columns["TÜR ID"].Visible = false;
                if (dgv_oyun_ozet.Columns.Contains("SAATLİK ÜCRET (TL)")) dgv_oyun_ozet.Columns["SAATLİK ÜCRET (TL)"].Visible = false;
                if (dgv_oyun_ozet.Columns.Contains("ORTALAMA SÜRE (SAAT)")) dgv_oyun_ozet.Columns["ORTALAMA SÜRE (SAAT)"].Visible = false;
                if (dgv_oyun_ozet.Columns.Contains("TOPLAM GELİR (TL)"))
                {
                    dgv_oyun_ozet.Columns["TOPLAM GELİR (TL)"].DefaultCellStyle.Format = "N2";
                }
                dgv_oyun_ozet.ClearSelection();

                // 3) Son Islem Loglari
                DataTable dtLog = DbHelper.ExecuteStoredProcedure(
                    "sp_IslemLog_Select",
                    new SqlParameter("@islem_tipi", SqlDbType.NVarChar, 20) { Value = DBNull.Value });
                dgv_son_loglar.DataSource = dtLog;
                if (dgv_son_loglar.Columns.Contains("LOG ID")) dgv_son_loglar.Columns["LOG ID"].Visible = false;
                if (dgv_son_loglar.Columns.Contains("ÜRÜN ID")) dgv_son_loglar.Columns["ÜRÜN ID"].Visible = false;
                if (dgv_son_loglar.Columns.Contains("AÇIKLAMA")) dgv_son_loglar.Columns["AÇIKLAMA"].FillWeight = 180;
                if (dgv_son_loglar.Columns.Contains("LOG TARİHİ"))
                {
                    dgv_son_loglar.Columns["LOG TARİHİ"].DefaultCellStyle.Format = "dd.MM HH:mm";
                }
                dgv_son_loglar.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.GetSqlErrorMessage(ex, "Dashboard verileri yüklenemedi."),
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_yenile_Click(object sender, EventArgs e)
        {
            VerileriYenile();
        }
    }
}
