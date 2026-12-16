namespace OyunKafeOtomasyon.Controls
{
    partial class UcIslemLog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnl_kpi = new System.Windows.Forms.Panel();
            this.flp_kpi = new System.Windows.Forms.FlowLayoutPanel();
            this.pnl_kpi_toplam = new System.Windows.Forms.Panel();
            this.pnl_kpi_toplam_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_toplam_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_toplam_deger = new System.Windows.Forms.Label();
            this.pnl_kpi_satis = new System.Windows.Forms.Panel();
            this.pnl_kpi_satis_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_satis_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_satis_deger = new System.Windows.Forms.Label();
            this.pnl_kpi_iade = new System.Windows.Forms.Panel();
            this.pnl_kpi_iade_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_iade_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_iade_deger = new System.Windows.Forms.Label();
            this.pnl_kpi_urun = new System.Windows.Forms.Panel();
            this.pnl_kpi_urun_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_urun_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_urun_deger = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.pnl_card = new System.Windows.Forms.Panel();
            this.dgv_loglar = new System.Windows.Forms.DataGridView();
            this.pnl_toolbar = new System.Windows.Forms.Panel();
            this.lbl_baslik = new System.Windows.Forms.Label();
            this.lbl_kayit_sayisi = new System.Windows.Forms.Label();
            this.lbl_filtre = new System.Windows.Forms.Label();
            this.cmb_islem_tipi = new System.Windows.Forms.ComboBox();
            this.lbl_arama = new System.Windows.Forms.Label();
            this.txt_arama = new System.Windows.Forms.TextBox();
            this.btn_yenile = new System.Windows.Forms.Button();

            this.pnl_kpi.SuspendLayout();
            this.flp_kpi.SuspendLayout();
            this.pnl_kpi_toplam.SuspendLayout();
            this.pnl_kpi_satis.SuspendLayout();
            this.pnl_kpi_iade.SuspendLayout();
            this.pnl_kpi_urun.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.pnl_card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_loglar)).BeginInit();
            this.pnl_toolbar.SuspendLayout();
            this.SuspendLayout();

            // pnl_kpi
            this.pnl_kpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_kpi.Height = 96;
            this.pnl_kpi.Padding = new System.Windows.Forms.Padding(20, 14, 20, 6);
            this.pnl_kpi.Controls.Add(this.flp_kpi);

            this.flp_kpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flp_kpi.WrapContents = false;
            this.flp_kpi.Controls.Add(this.pnl_kpi_toplam);
            this.flp_kpi.Controls.Add(this.pnl_kpi_satis);
            this.flp_kpi.Controls.Add(this.pnl_kpi_iade);
            this.flp_kpi.Controls.Add(this.pnl_kpi_urun);

            // KPI 1
            this.pnl_kpi_toplam.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_toplam.Size = new System.Drawing.Size(200, 72);
            this.pnl_kpi_toplam.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnl_kpi_toplam.Controls.Add(this.lbl_kpi_toplam_deger);
            this.pnl_kpi_toplam.Controls.Add(this.lbl_kpi_toplam_baslik);
            this.pnl_kpi_toplam.Controls.Add(this.pnl_kpi_toplam_bar);

            this.pnl_kpi_toplam_bar.BackColor = System.Drawing.Color.FromArgb(108, 92, 231);
            this.pnl_kpi_toplam_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_toplam_bar.Width = 5;

            this.lbl_kpi_toplam_baslik.AutoSize = true;
            this.lbl_kpi_toplam_baslik.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_toplam_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_toplam_baslik.Location = new System.Drawing.Point(16, 12);
            this.lbl_kpi_toplam_baslik.Text = "LİSTELENEN LOG";

            this.lbl_kpi_toplam_deger.AutoSize = true;
            this.lbl_kpi_toplam_deger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_toplam_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_toplam_deger.Location = new System.Drawing.Point(16, 32);
            this.lbl_kpi_toplam_deger.Text = "0";

            // KPI 2
            this.pnl_kpi_satis.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_satis.Size = new System.Drawing.Size(200, 72);
            this.pnl_kpi_satis.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnl_kpi_satis.Controls.Add(this.lbl_kpi_satis_deger);
            this.pnl_kpi_satis.Controls.Add(this.lbl_kpi_satis_baslik);
            this.pnl_kpi_satis.Controls.Add(this.pnl_kpi_satis_bar);

            this.pnl_kpi_satis_bar.BackColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.pnl_kpi_satis_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_satis_bar.Width = 5;

            this.lbl_kpi_satis_baslik.AutoSize = true;
            this.lbl_kpi_satis_baslik.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_satis_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_satis_baslik.Location = new System.Drawing.Point(16, 12);
            this.lbl_kpi_satis_baslik.Text = "OTURUM SATIŞ LOGU";

            this.lbl_kpi_satis_deger.AutoSize = true;
            this.lbl_kpi_satis_deger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_satis_deger.ForeColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.lbl_kpi_satis_deger.Location = new System.Drawing.Point(16, 32);
            this.lbl_kpi_satis_deger.Text = "0";

            // KPI 3
            this.pnl_kpi_iade.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_iade.Size = new System.Drawing.Size(200, 72);
            this.pnl_kpi_iade.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnl_kpi_iade.Controls.Add(this.lbl_kpi_iade_deger);
            this.pnl_kpi_iade.Controls.Add(this.lbl_kpi_iade_baslik);
            this.pnl_kpi_iade.Controls.Add(this.pnl_kpi_iade_bar);

            this.pnl_kpi_iade_bar.BackColor = System.Drawing.Color.FromArgb(214, 48, 49);
            this.pnl_kpi_iade_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_iade_bar.Width = 5;

            this.lbl_kpi_iade_baslik.AutoSize = true;
            this.lbl_kpi_iade_baslik.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_iade_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_iade_baslik.Location = new System.Drawing.Point(16, 12);
            this.lbl_kpi_iade_baslik.Text = "STOK İADE LOGU";

            this.lbl_kpi_iade_deger.AutoSize = true;
            this.lbl_kpi_iade_deger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_iade_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_iade_deger.Location = new System.Drawing.Point(16, 32);
            this.lbl_kpi_iade_deger.Text = "0";

            // KPI 4
            this.pnl_kpi_urun.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_urun.Size = new System.Drawing.Size(200, 72);
            this.pnl_kpi_urun.Margin = new System.Windows.Forms.Padding(0);
            this.pnl_kpi_urun.Controls.Add(this.lbl_kpi_urun_deger);
            this.pnl_kpi_urun.Controls.Add(this.lbl_kpi_urun_baslik);
            this.pnl_kpi_urun.Controls.Add(this.pnl_kpi_urun_bar);

            this.pnl_kpi_urun_bar.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnl_kpi_urun_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_urun_bar.Width = 5;

            this.lbl_kpi_urun_baslik.AutoSize = true;
            this.lbl_kpi_urun_baslik.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_urun_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_urun_baslik.Location = new System.Drawing.Point(16, 12);
            this.lbl_kpi_urun_baslik.Text = "ÜRÜN / GÜNCELLEME";

            this.lbl_kpi_urun_deger.AutoSize = true;
            this.lbl_kpi_urun_deger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_urun_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_urun_deger.Location = new System.Drawing.Point(16, 32);
            this.lbl_kpi_urun_deger.Text = "0";

            // pnl_body
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnl_body.Controls.Add(this.pnl_card);

            // pnl_card
            this.pnl_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_card.Padding = new System.Windows.Forms.Padding(16);
            this.pnl_card.Controls.Add(this.dgv_loglar);
            this.pnl_card.Controls.Add(this.pnl_toolbar);

            // pnl_toolbar
            this.pnl_toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_toolbar.Height = 60;
            this.pnl_toolbar.Controls.Add(this.btn_yenile);
            this.pnl_toolbar.Controls.Add(this.txt_arama);
            this.pnl_toolbar.Controls.Add(this.lbl_arama);
            this.pnl_toolbar.Controls.Add(this.cmb_islem_tipi);
            this.pnl_toolbar.Controls.Add(this.lbl_filtre);
            this.pnl_toolbar.Controls.Add(this.lbl_kayit_sayisi);
            this.pnl_toolbar.Controls.Add(this.lbl_baslik);

            this.lbl_baslik.AutoSize = true;
            this.lbl_baslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_baslik.Location = new System.Drawing.Point(0, 4);
            this.lbl_baslik.Text = "Trigger İşlem Geçmişi (Table_IslemLog)";

            this.lbl_kayit_sayisi.AutoSize = true;
            this.lbl_kayit_sayisi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lbl_kayit_sayisi.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kayit_sayisi.Location = new System.Drawing.Point(2, 30);
            this.lbl_kayit_sayisi.Text = "0 kayıt listeleniyor";

            this.lbl_filtre.AutoSize = true;
            this.lbl_filtre.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this.lbl_filtre.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_filtre.Location = new System.Drawing.Point(340, 16);
            this.lbl_filtre.Text = "İşlem Tipi:";

            this.cmb_islem_tipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_islem_tipi.Items.AddRange(new object[] {
                "Tümü",
                "OTURUM_SATIS",
                "OTURUM_GUNCELLE",
                "STOK_IADE",
                "URUN_EKLE",
                "URUN_GUNCELLE"
            });
            this.cmb_islem_tipi.Location = new System.Drawing.Point(412, 12);
            this.cmb_islem_tipi.Size = new System.Drawing.Size(155, 28);
            this.cmb_islem_tipi.SelectedIndexChanged += new System.EventHandler(this.cmb_islem_tipi_SelectedIndexChanged);

            this.lbl_arama.AutoSize = true;
            this.lbl_arama.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this.lbl_arama.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_arama.Location = new System.Drawing.Point(580, 16);
            this.lbl_arama.Text = "Ara:";

            this.txt_arama.Location = new System.Drawing.Point(616, 12);
            this.txt_arama.Size = new System.Drawing.Size(165, 28);
            this.txt_arama.TextChanged += new System.EventHandler(this.txt_arama_TextChanged);

            this.btn_yenile.Location = new System.Drawing.Point(792, 10);
            this.btn_yenile.Size = new System.Drawing.Size(96, 32);
            this.btn_yenile.Text = "YENİLE";
            this.btn_yenile.Click += new System.EventHandler(this.btn_yenile_Click);

            // dgv_loglar
            this.dgv_loglar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_loglar.Name = "dgv_loglar";
            this.dgv_loglar.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgv_loglar_CellFormatting);

            // UcIslemLog
            this.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_kpi);
            this.Name = "UcIslemLog";
            this.Size = new System.Drawing.Size(960, 620);
            this.Load += new System.EventHandler(this.UcIslemLog_Load);

            this.pnl_kpi.ResumeLayout(false);
            this.flp_kpi.ResumeLayout(false);
            this.pnl_kpi_toplam.ResumeLayout(false);
            this.pnl_kpi_toplam.PerformLayout();
            this.pnl_kpi_satis.ResumeLayout(false);
            this.pnl_kpi_satis.PerformLayout();
            this.pnl_kpi_iade.ResumeLayout(false);
            this.pnl_kpi_iade.PerformLayout();
            this.pnl_kpi_urun.ResumeLayout(false);
            this.pnl_kpi_urun.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_card.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_loglar)).EndInit();
            this.pnl_toolbar.ResumeLayout(false);
            this.pnl_toolbar.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnl_kpi;
        private System.Windows.Forms.FlowLayoutPanel flp_kpi;
        private System.Windows.Forms.Panel pnl_kpi_toplam;
        private System.Windows.Forms.Panel pnl_kpi_toplam_bar;
        private System.Windows.Forms.Label lbl_kpi_toplam_baslik;
        private System.Windows.Forms.Label lbl_kpi_toplam_deger;
        private System.Windows.Forms.Panel pnl_kpi_satis;
        private System.Windows.Forms.Panel pnl_kpi_satis_bar;
        private System.Windows.Forms.Label lbl_kpi_satis_baslik;
        private System.Windows.Forms.Label lbl_kpi_satis_deger;
        private System.Windows.Forms.Panel pnl_kpi_iade;
        private System.Windows.Forms.Panel pnl_kpi_iade_bar;
        private System.Windows.Forms.Label lbl_kpi_iade_baslik;
        private System.Windows.Forms.Label lbl_kpi_iade_deger;
        private System.Windows.Forms.Panel pnl_kpi_urun;
        private System.Windows.Forms.Panel pnl_kpi_urun_bar;
        private System.Windows.Forms.Label lbl_kpi_urun_baslik;
        private System.Windows.Forms.Label lbl_kpi_urun_deger;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Panel pnl_card;
        private System.Windows.Forms.Panel pnl_toolbar;
        private System.Windows.Forms.Label lbl_baslik;
        private System.Windows.Forms.Label lbl_kayit_sayisi;
        private System.Windows.Forms.Label lbl_filtre;
        private System.Windows.Forms.ComboBox cmb_islem_tipi;
        private System.Windows.Forms.Label lbl_arama;
        private System.Windows.Forms.TextBox txt_arama;
        private System.Windows.Forms.Button btn_yenile;
        private System.Windows.Forms.DataGridView dgv_loglar;
    }
}
