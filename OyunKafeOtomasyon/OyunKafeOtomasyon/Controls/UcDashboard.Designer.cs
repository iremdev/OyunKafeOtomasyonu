namespace OyunKafeOtomasyon.Controls
{
    partial class UcDashboard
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
            this.pnl_top = new System.Windows.Forms.Panel();
            this.lbl_hosgeldin = new System.Windows.Forms.Label();
            this.btn_yenile = new System.Windows.Forms.Button();
            this.tlp_kpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnl_k1 = new System.Windows.Forms.Panel();
            this.pnl_k1_bar = new System.Windows.Forms.Panel();
            this.lbl_k1_baslik = new System.Windows.Forms.Label();
            this.lbl_k1_deger = new System.Windows.Forms.Label();
            this.lbl_k1_alt = new System.Windows.Forms.Label();
            this.pnl_k2 = new System.Windows.Forms.Panel();
            this.pnl_k2_bar = new System.Windows.Forms.Panel();
            this.lbl_k2_baslik = new System.Windows.Forms.Label();
            this.lbl_k2_deger = new System.Windows.Forms.Label();
            this.lbl_k2_alt = new System.Windows.Forms.Label();
            this.pnl_k3 = new System.Windows.Forms.Panel();
            this.pnl_k3_bar = new System.Windows.Forms.Panel();
            this.lbl_k3_baslik = new System.Windows.Forms.Label();
            this.lbl_k3_deger = new System.Windows.Forms.Label();
            this.lbl_k3_alt = new System.Windows.Forms.Label();
            this.pnl_k4 = new System.Windows.Forms.Panel();
            this.pnl_k4_bar = new System.Windows.Forms.Panel();
            this.lbl_k4_baslik = new System.Windows.Forms.Label();
            this.lbl_k4_deger = new System.Windows.Forms.Label();
            this.lbl_k4_alt = new System.Windows.Forms.Label();
            this.tlp_grids = new System.Windows.Forms.TableLayoutPanel();
            this.pnl_sol_card = new System.Windows.Forms.Panel();
            this.lbl_sol_baslik = new System.Windows.Forms.Label();
            this.dgv_oyun_ozet = new System.Windows.Forms.DataGridView();
            this.pnl_sag_card = new System.Windows.Forms.Panel();
            this.lbl_sag_baslik = new System.Windows.Forms.Label();
            this.dgv_son_loglar = new System.Windows.Forms.DataGridView();

            this.pnl_top.SuspendLayout();
            this.tlp_kpi.SuspendLayout();
            this.pnl_k1.SuspendLayout();
            this.pnl_k2.SuspendLayout();
            this.pnl_k3.SuspendLayout();
            this.pnl_k4.SuspendLayout();
            this.tlp_grids.SuspendLayout();
            this.pnl_sol_card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_oyun_ozet)).BeginInit();
            this.pnl_sag_card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_son_loglar)).BeginInit();
            this.SuspendLayout();

            // pnl_top
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Height = 52;
            this.pnl_top.Padding = new System.Windows.Forms.Padding(20, 12, 20, 0);
            this.pnl_top.Controls.Add(this.btn_yenile);
            this.pnl_top.Controls.Add(this.lbl_hosgeldin);

            this.lbl_hosgeldin.AutoSize = true;
            this.lbl_hosgeldin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_hosgeldin.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_hosgeldin.Location = new System.Drawing.Point(20, 16);
            this.lbl_hosgeldin.Text = "Canlı Sistem Özeti (Stored Procedure KPI & Trigger İzleme)";

            this.btn_yenile.Location = new System.Drawing.Point(800, 10);
            this.btn_yenile.Size = new System.Drawing.Size(130, 34);
            this.btn_yenile.Text = "VERİLERİ YENİLE";
            this.btn_yenile.Click += new System.EventHandler(this.btn_yenile_Click);

            // tlp_kpi
            this.tlp_kpi.ColumnCount = 4;
            this.tlp_kpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_kpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_kpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_kpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_kpi.RowCount = 1;
            this.tlp_kpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_kpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_kpi.Height = 114;
            this.tlp_kpi.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.tlp_kpi.Controls.Add(this.pnl_k1, 0, 0);
            this.tlp_kpi.Controls.Add(this.pnl_k2, 1, 0);
            this.tlp_kpi.Controls.Add(this.pnl_k3, 2, 0);
            this.tlp_kpi.Controls.Add(this.pnl_k4, 3, 0);

            // KPI 1: Toplam Ciro
            this.pnl_k1.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_k1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_k1.Margin = new System.Windows.Forms.Padding(6);
            this.pnl_k1.Controls.Add(this.lbl_k1_alt);
            this.pnl_k1.Controls.Add(this.lbl_k1_deger);
            this.pnl_k1.Controls.Add(this.lbl_k1_baslik);
            this.pnl_k1.Controls.Add(this.pnl_k1_bar);

            this.pnl_k1_bar.BackColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.pnl_k1_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_k1_bar.Width = 5;

            this.lbl_k1_baslik.AutoSize = true;
            this.lbl_k1_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_k1_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_k1_baslik.Location = new System.Drawing.Point(16, 10);
            this.lbl_k1_baslik.Text = "TOPLAM CİRO";

            this.lbl_k1_deger.AutoSize = true;
            this.lbl_k1_deger.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this.lbl_k1_deger.ForeColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.lbl_k1_deger.Location = new System.Drawing.Point(16, 30);
            this.lbl_k1_deger.Text = "0,00 TL";

            this.lbl_k1_alt.AutoSize = true;
            this.lbl_k1_alt.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Regular);
            this.lbl_k1_alt.ForeColor = System.Drawing.Color.FromArgb(130, 144, 165);
            this.lbl_k1_alt.Location = new System.Drawing.Point(16, 62);
            this.lbl_k1_alt.Text = "0 tamamlanan oturum";

            // KPI 2: Musteriler
            this.pnl_k2.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_k2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_k2.Margin = new System.Windows.Forms.Padding(6);
            this.pnl_k2.Controls.Add(this.lbl_k2_alt);
            this.pnl_k2.Controls.Add(this.lbl_k2_deger);
            this.pnl_k2.Controls.Add(this.lbl_k2_baslik);
            this.pnl_k2.Controls.Add(this.pnl_k2_bar);

            this.pnl_k2_bar.BackColor = System.Drawing.Color.FromArgb(108, 92, 231);
            this.pnl_k2_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_k2_bar.Width = 5;

            this.lbl_k2_baslik.AutoSize = true;
            this.lbl_k2_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_k2_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_k2_baslik.Location = new System.Drawing.Point(16, 10);
            this.lbl_k2_baslik.Text = "KAYITLI MÜŞTERİ";

            this.lbl_k2_deger.AutoSize = true;
            this.lbl_k2_deger.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this.lbl_k2_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_k2_deger.Location = new System.Drawing.Point(16, 30);
            this.lbl_k2_deger.Text = "0";

            this.lbl_k2_alt.AutoSize = true;
            this.lbl_k2_alt.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Regular);
            this.lbl_k2_alt.ForeColor = System.Drawing.Color.FromArgb(130, 144, 165);
            this.lbl_k2_alt.Location = new System.Drawing.Point(16, 62);
            this.lbl_k2_alt.Text = "0 VIP üye";

            // KPI 3: Masalar
            this.pnl_k3.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_k3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_k3.Margin = new System.Windows.Forms.Padding(6);
            this.pnl_k3.Controls.Add(this.lbl_k3_alt);
            this.pnl_k3.Controls.Add(this.lbl_k3_deger);
            this.pnl_k3.Controls.Add(this.lbl_k3_baslik);
            this.pnl_k3.Controls.Add(this.pnl_k3_bar);

            this.pnl_k3_bar.BackColor = System.Drawing.Color.FromArgb(0, 210, 167);
            this.pnl_k3_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_k3_bar.Width = 5;

            this.lbl_k3_baslik.AutoSize = true;
            this.lbl_k3_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_k3_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_k3_baslik.Location = new System.Drawing.Point(16, 10);
            this.lbl_k3_baslik.Text = "MÜSAİT MASALAR";

            this.lbl_k3_deger.AutoSize = true;
            this.lbl_k3_deger.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this.lbl_k3_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_k3_deger.Location = new System.Drawing.Point(16, 30);
            this.lbl_k3_deger.Text = "0 / 0";

            this.lbl_k3_alt.AutoSize = true;
            this.lbl_k3_alt.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Regular);
            this.lbl_k3_alt.ForeColor = System.Drawing.Color.FromArgb(130, 144, 165);
            this.lbl_k3_alt.Location = new System.Drawing.Point(16, 62);
            this.lbl_k3_alt.Text = "Anlık kapasite durumu";

            // KPI 4: Kritik Stok & Log
            this.pnl_k4.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_k4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_k4.Margin = new System.Windows.Forms.Padding(6);
            this.pnl_k4.Controls.Add(this.lbl_k4_alt);
            this.pnl_k4.Controls.Add(this.lbl_k4_deger);
            this.pnl_k4.Controls.Add(this.lbl_k4_baslik);
            this.pnl_k4.Controls.Add(this.pnl_k4_bar);

            this.pnl_k4_bar.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnl_k4_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_k4_bar.Width = 5;

            this.lbl_k4_baslik.AutoSize = true;
            this.lbl_k4_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_k4_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_k4_baslik.Location = new System.Drawing.Point(16, 10);
            this.lbl_k4_baslik.Text = "KRİTİK STOK (≤ 30)";

            this.lbl_k4_deger.AutoSize = true;
            this.lbl_k4_deger.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this.lbl_k4_deger.ForeColor = System.Drawing.Color.FromArgb(234, 138, 20);
            this.lbl_k4_deger.Location = new System.Drawing.Point(16, 30);
            this.lbl_k4_deger.Text = "0 Ürün";

            this.lbl_k4_alt.AutoSize = true;
            this.lbl_k4_alt.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Regular);
            this.lbl_k4_alt.ForeColor = System.Drawing.Color.FromArgb(130, 144, 165);
            this.lbl_k4_alt.Location = new System.Drawing.Point(16, 62);
            this.lbl_k4_alt.Text = "0 Trigger log kaydı";

            // tlp_grids
            this.tlp_grids.ColumnCount = 2;
            this.tlp_grids.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_grids.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_grids.RowCount = 1;
            this.tlp_grids.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_grids.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_grids.Padding = new System.Windows.Forms.Padding(16, 4, 16, 16);
            this.tlp_grids.Controls.Add(this.pnl_sol_card, 0, 0);
            this.tlp_grids.Controls.Add(this.pnl_sag_card, 1, 0);

            // Sol Kart: Oyun Turleri Performansi
            this.pnl_sol_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_sol_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_sol_card.Margin = new System.Windows.Forms.Padding(6);
            this.pnl_sol_card.Padding = new System.Windows.Forms.Padding(14);
            this.pnl_sol_card.Controls.Add(this.dgv_oyun_ozet);
            this.pnl_sol_card.Controls.Add(this.lbl_sol_baslik);

            this.lbl_sol_baslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_sol_baslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_sol_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_sol_baslik.Height = 34;
            this.lbl_sol_baslik.Text = "🎮  En Çok Oynanan Oyun Türleri";

            this.dgv_oyun_ozet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_oyun_ozet.Name = "dgv_oyun_ozet";

            // Sag Kart: Son Trigger Loglari
            this.pnl_sag_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_sag_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_sag_card.Margin = new System.Windows.Forms.Padding(6);
            this.pnl_sag_card.Padding = new System.Windows.Forms.Padding(14);
            this.pnl_sag_card.Controls.Add(this.dgv_son_loglar);
            this.pnl_sag_card.Controls.Add(this.lbl_sag_baslik);

            this.lbl_sag_baslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_sag_baslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_sag_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_sag_baslik.Height = 34;
            this.lbl_sag_baslik.Text = "📜  Son Trigger İşlem Logları";

            this.dgv_son_loglar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_son_loglar.Name = "dgv_son_loglar";

            // UcDashboard
            this.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.Controls.Add(this.tlp_grids);
            this.Controls.Add(this.tlp_kpi);
            this.Controls.Add(this.pnl_top);
            this.Name = "UcDashboard";
            this.Size = new System.Drawing.Size(960, 620);
            this.Load += new System.EventHandler(this.UcDashboard_Load);

            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.tlp_kpi.ResumeLayout(false);
            this.pnl_k1.ResumeLayout(false);
            this.pnl_k1.PerformLayout();
            this.pnl_k2.ResumeLayout(false);
            this.pnl_k2.PerformLayout();
            this.pnl_k3.ResumeLayout(false);
            this.pnl_k3.PerformLayout();
            this.pnl_k4.ResumeLayout(false);
            this.pnl_k4.PerformLayout();
            this.tlp_grids.ResumeLayout(false);
            this.pnl_sol_card.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_oyun_ozet)).EndInit();
            this.pnl_sag_card.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_son_loglar)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Label lbl_hosgeldin;
        private System.Windows.Forms.Button btn_yenile;
        private System.Windows.Forms.TableLayoutPanel tlp_kpi;
        private System.Windows.Forms.Panel pnl_k1;
        private System.Windows.Forms.Panel pnl_k1_bar;
        private System.Windows.Forms.Label lbl_k1_baslik;
        private System.Windows.Forms.Label lbl_k1_deger;
        private System.Windows.Forms.Label lbl_k1_alt;
        private System.Windows.Forms.Panel pnl_k2;
        private System.Windows.Forms.Panel pnl_k2_bar;
        private System.Windows.Forms.Label lbl_k2_baslik;
        private System.Windows.Forms.Label lbl_k2_deger;
        private System.Windows.Forms.Label lbl_k2_alt;
        private System.Windows.Forms.Panel pnl_k3;
        private System.Windows.Forms.Panel pnl_k3_bar;
        private System.Windows.Forms.Label lbl_k3_baslik;
        private System.Windows.Forms.Label lbl_k3_deger;
        private System.Windows.Forms.Label lbl_k3_alt;
        private System.Windows.Forms.Panel pnl_k4;
        private System.Windows.Forms.Panel pnl_k4_bar;
        private System.Windows.Forms.Label lbl_k4_baslik;
        private System.Windows.Forms.Label lbl_k4_deger;
        private System.Windows.Forms.Label lbl_k4_alt;
        private System.Windows.Forms.TableLayoutPanel tlp_grids;
        private System.Windows.Forms.Panel pnl_sol_card;
        private System.Windows.Forms.Label lbl_sol_baslik;
        private System.Windows.Forms.DataGridView dgv_oyun_ozet;
        private System.Windows.Forms.Panel pnl_sag_card;
        private System.Windows.Forms.Label lbl_sag_baslik;
        private System.Windows.Forms.DataGridView dgv_son_loglar;
    }
}
