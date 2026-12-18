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
            this.components = new System.ComponentModel.Container();
            this.pnl_root = new System.Windows.Forms.Panel();
            this.pnl_welcome = new System.Windows.Forms.Panel();
            this.lbl_merhaba = new System.Windows.Forms.Label();
            this.lbl_hosgeldiniz = new System.Windows.Forms.Label();
            this.pnl_saat_rozet = new System.Windows.Forms.Panel();
            this.btn_yenile = new System.Windows.Forms.Button();
            this.tlp_kpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnl_kpi_gelir = new System.Windows.Forms.Panel();
            this.pnl_kpi_musteri = new System.Windows.Forms.Panel();
            this.pnl_kpi_masa = new System.Windows.Forms.Panel();
            this.pnl_kpi_oturum = new System.Windows.Forms.Panel();
            this.tlp_middle = new System.Windows.Forms.TableLayoutPanel();
            this.pnl_masalar_card = new System.Windows.Forms.Panel();
            this.pnl_masalar_header = new System.Windows.Forms.Panel();
            this.lbl_masalar_baslik = new System.Windows.Forms.Label();
            this.lbl_masalar_yonet = new System.Windows.Forms.Label();
            this.flp_masalar = new System.Windows.Forms.FlowLayoutPanel();
            this.pnl_aktivite_card = new System.Windows.Forms.Panel();
            this.pnl_aktivite_header = new System.Windows.Forms.Panel();
            this.lbl_aktivite_baslik = new System.Windows.Forms.Label();
            this.lbl_tumunu_gor = new System.Windows.Forms.Label();
            this.pnl_aktivite_liste = new System.Windows.Forms.Panel();
            this.tlp_bottom = new System.Windows.Forms.TableLayoutPanel();
            this.pnl_gelir_grafik = new System.Windows.Forms.Panel();
            this.pnl_oyun_turleri = new System.Windows.Forms.Panel();
            this.tmr_canli_saat = new System.Windows.Forms.Timer(this.components);

            this.pnl_root.SuspendLayout();
            this.pnl_welcome.SuspendLayout();
            this.tlp_kpi.SuspendLayout();
            this.tlp_middle.SuspendLayout();
            this.pnl_masalar_card.SuspendLayout();
            this.pnl_masalar_header.SuspendLayout();
            this.pnl_aktivite_card.SuspendLayout();
            this.pnl_aktivite_header.SuspendLayout();
            this.tlp_bottom.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnl_root (Responsive tasiyici)
            // 
            this.pnl_root.AutoScroll = true;
            this.pnl_root.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.pnl_root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_root.Padding = new System.Windows.Forms.Padding(16, 10, 16, 14);
            this.pnl_root.Controls.Add(this.tlp_bottom);
            this.pnl_root.Controls.Add(this.tlp_middle);
            this.pnl_root.Controls.Add(this.tlp_kpi);
            this.pnl_root.Controls.Add(this.pnl_welcome);

            // 
            // pnl_welcome (Ust Karsilama Satiri)
            // 
            this.pnl_welcome.BackColor = System.Drawing.Color.Transparent;
            this.pnl_welcome.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_welcome.Height = 64;
            this.pnl_welcome.Controls.Add(this.btn_yenile);
            this.pnl_welcome.Controls.Add(this.pnl_saat_rozet);
            this.pnl_welcome.Controls.Add(this.lbl_hosgeldiniz);
            this.pnl_welcome.Controls.Add(this.lbl_merhaba);

            this.lbl_merhaba.AutoSize = true;
            this.lbl_merhaba.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this.lbl_merhaba.ForeColor = System.Drawing.Color.FromArgb(245, 246, 252);
            this.lbl_merhaba.Location = new System.Drawing.Point(6, 4);
            this.lbl_merhaba.Text = "Merhaba İrem! 👋";

            this.lbl_hosgeldiniz.AutoSize = true;
            this.lbl_hosgeldiniz.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Regular);
            this.lbl_hosgeldiniz.ForeColor = System.Drawing.Color.FromArgb(158, 168, 194);
            this.lbl_hosgeldiniz.Location = new System.Drawing.Point(8, 36);
            this.lbl_hosgeldiniz.Text = "Oyun Kafe Otomasyon Sistemine Hoş Geldiniz.";

            this.pnl_saat_rozet.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.pnl_saat_rozet.Location = new System.Drawing.Point(560, 12);
            this.pnl_saat_rozet.Name = "pnl_saat_rozet";
            this.pnl_saat_rozet.Size = new System.Drawing.Size(242, 38);
            this.pnl_saat_rozet.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_saat_rozet_Paint);

            this.btn_yenile.Location = new System.Drawing.Point(812, 13);
            this.btn_yenile.Name = "btn_yenile";
            this.btn_yenile.Size = new System.Drawing.Size(110, 36);
            this.btn_yenile.Text = "↻ Yenile";
            this.btn_yenile.Click += new System.EventHandler(this.btn_yenile_Click);

            // 
            // tlp_kpi (4 KPI Karti)
            // 
            this.tlp_kpi.BackColor = System.Drawing.Color.Transparent;
            this.tlp_kpi.ColumnCount = 4;
            this.tlp_kpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_kpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_kpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_kpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlp_kpi.RowCount = 1;
            this.tlp_kpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_kpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_kpi.Height = 114;
            this.tlp_kpi.Padding = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.tlp_kpi.Controls.Add(this.pnl_kpi_gelir, 0, 0);
            this.tlp_kpi.Controls.Add(this.pnl_kpi_musteri, 1, 0);
            this.tlp_kpi.Controls.Add(this.pnl_kpi_masa, 2, 0);
            this.tlp_kpi.Controls.Add(this.pnl_kpi_oturum, 3, 0);

            this.pnl_kpi_gelir.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.pnl_kpi_gelir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_kpi_gelir.Margin = new System.Windows.Forms.Padding(5);
            this.pnl_kpi_gelir.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_kpi_gelir_Paint);

            this.pnl_kpi_musteri.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.pnl_kpi_musteri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_kpi_musteri.Margin = new System.Windows.Forms.Padding(5);
            this.pnl_kpi_musteri.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_kpi_musteri_Paint);

            this.pnl_kpi_masa.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.pnl_kpi_masa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_kpi_masa.Margin = new System.Windows.Forms.Padding(5);
            this.pnl_kpi_masa.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_kpi_masa_Paint);

            this.pnl_kpi_oturum.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.pnl_kpi_oturum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_kpi_oturum.Margin = new System.Windows.Forms.Padding(5);
            this.pnl_kpi_oturum.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_kpi_oturum_Paint);

            // 
            // tlp_middle (Sol %65 Masa Durumlari | Sag %35 Son Aktiviteler)
            // 
            this.tlp_middle.BackColor = System.Drawing.Color.Transparent;
            this.tlp_middle.ColumnCount = 2;
            this.tlp_middle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlp_middle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlp_middle.RowCount = 1;
            this.tlp_middle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_middle.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_middle.Height = 224;
            this.tlp_middle.Padding = new System.Windows.Forms.Padding(0, 2, 0, 6);
            this.tlp_middle.Controls.Add(this.pnl_masalar_card, 0, 0);
            this.tlp_middle.Controls.Add(this.pnl_aktivite_card, 1, 0);

            // Masa Durumlari Karti
            this.pnl_masalar_card.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.pnl_masalar_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_masalar_card.Margin = new System.Windows.Forms.Padding(5);
            this.pnl_masalar_card.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this.pnl_masalar_card.Controls.Add(this.flp_masalar);
            this.pnl_masalar_card.Controls.Add(this.pnl_masalar_header);
            this.pnl_masalar_card.Paint += new System.Windows.Forms.PaintEventHandler(this.CardContainer_Paint);

            this.pnl_masalar_header.BackColor = System.Drawing.Color.Transparent;
            this.pnl_masalar_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_masalar_header.Height = 32;
            this.pnl_masalar_header.Controls.Add(this.lbl_masalar_yonet);
            this.pnl_masalar_header.Controls.Add(this.lbl_masalar_baslik);

            this.lbl_masalar_baslik.AutoSize = true;
            this.lbl_masalar_baslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_masalar_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 252);
            this.lbl_masalar_baslik.Location = new System.Drawing.Point(2, 4);
            this.lbl_masalar_baslik.Text = "🖥️  Masa Durumları";

            this.lbl_masalar_yonet.AutoSize = true;
            this.lbl_masalar_yonet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_masalar_yonet.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this.lbl_masalar_yonet.ForeColor = System.Drawing.Color.FromArgb(155, 130, 255);
            this.lbl_masalar_yonet.Location = new System.Drawing.Point(450, 7);
            this.lbl_masalar_yonet.Text = "Masa Planı →";
            this.lbl_masalar_yonet.Click += new System.EventHandler(this.lbl_masalar_yonet_Click);

            this.flp_masalar.AutoScroll = true;
            this.flp_masalar.BackColor = System.Drawing.Color.FromArgb(24, 28, 52);
            this.flp_masalar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flp_masalar.Padding = new System.Windows.Forms.Padding(2, 4, 2, 2);

            // Son Aktiviteler Karti
            this.pnl_aktivite_card.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.pnl_aktivite_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_aktivite_card.Margin = new System.Windows.Forms.Padding(5);
            this.pnl_aktivite_card.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this.pnl_aktivite_card.Controls.Add(this.pnl_aktivite_liste);
            this.pnl_aktivite_card.Controls.Add(this.pnl_aktivite_header);
            this.pnl_aktivite_card.Paint += new System.Windows.Forms.PaintEventHandler(this.CardContainer_Paint);

            this.pnl_aktivite_header.BackColor = System.Drawing.Color.Transparent;
            this.pnl_aktivite_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_aktivite_header.Height = 32;
            this.pnl_aktivite_header.Controls.Add(this.lbl_tumunu_gor);
            this.pnl_aktivite_header.Controls.Add(this.lbl_aktivite_baslik);

            this.lbl_aktivite_baslik.AutoSize = true;
            this.lbl_aktivite_baslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_aktivite_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 252);
            this.lbl_aktivite_baslik.Location = new System.Drawing.Point(2, 4);
            this.lbl_aktivite_baslik.Text = "⚡ Son Aktiviteler";

            this.lbl_tumunu_gor.AutoSize = true;
            this.lbl_tumunu_gor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_tumunu_gor.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this.lbl_tumunu_gor.ForeColor = System.Drawing.Color.FromArgb(155, 130, 255);
            this.lbl_tumunu_gor.Location = new System.Drawing.Point(190, 7);
            this.lbl_tumunu_gor.Text = "Tümünü Gör →";
            this.lbl_tumunu_gor.Click += new System.EventHandler(this.lbl_tumunu_gor_Click);

            this.pnl_aktivite_liste.BackColor = System.Drawing.Color.FromArgb(24, 28, 52);
            this.pnl_aktivite_liste.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_aktivite_liste.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_aktivite_liste_Paint);

            // 
            // tlp_bottom (Sol %55 Gelir Grafigi | Sag %45 En Cok Tercih Edilen Oyun Turleri)
            // 
            this.tlp_bottom.BackColor = System.Drawing.Color.Transparent;
            this.tlp_bottom.ColumnCount = 2;
            this.tlp_bottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlp_bottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlp_bottom.RowCount = 1;
            this.tlp_bottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_bottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlp_bottom.MinimumSize = new System.Drawing.Size(0, 210);
            this.tlp_bottom.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.tlp_bottom.Controls.Add(this.pnl_gelir_grafik, 0, 0);
            this.tlp_bottom.Controls.Add(this.pnl_oyun_turleri, 1, 0);

            this.pnl_gelir_grafik.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.pnl_gelir_grafik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_gelir_grafik.Margin = new System.Windows.Forms.Padding(5);
            this.pnl_gelir_grafik.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_gelir_grafik_Paint);

            this.pnl_oyun_turleri.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.pnl_oyun_turleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_oyun_turleri.Margin = new System.Windows.Forms.Padding(5);
            this.pnl_oyun_turleri.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_oyun_turleri_Paint);

            // 
            // tmr_canli_saat
            // 
            this.tmr_canli_saat.Interval = 1000;
            this.tmr_canli_saat.Tick += new System.EventHandler(this.tmr_canli_saat_Tick);

            // 
            // UcDashboard
            // 
            this.BackColor = System.Drawing.Color.FromArgb(15, 18, 30);
            this.Controls.Add(this.pnl_root);
            this.Name = "UcDashboard";
            this.Size = new System.Drawing.Size(960, 640);
            this.Load += new System.EventHandler(this.UcDashboard_Load);

            this.pnl_root.ResumeLayout(false);
            this.pnl_welcome.ResumeLayout(false);
            this.pnl_welcome.PerformLayout();
            this.tlp_kpi.ResumeLayout(false);
            this.tlp_middle.ResumeLayout(false);
            this.pnl_masalar_card.ResumeLayout(false);
            this.pnl_masalar_header.ResumeLayout(false);
            this.pnl_masalar_header.PerformLayout();
            this.pnl_aktivite_card.ResumeLayout(false);
            this.pnl_aktivite_header.ResumeLayout(false);
            this.pnl_aktivite_header.PerformLayout();
            this.tlp_bottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnl_root;
        private System.Windows.Forms.Panel pnl_welcome;
        private System.Windows.Forms.Label lbl_merhaba;
        private System.Windows.Forms.Label lbl_hosgeldiniz;
        private System.Windows.Forms.Panel pnl_saat_rozet;
        private System.Windows.Forms.Button btn_yenile;
        private System.Windows.Forms.TableLayoutPanel tlp_kpi;
        private System.Windows.Forms.Panel pnl_kpi_gelir;
        private System.Windows.Forms.Panel pnl_kpi_musteri;
        private System.Windows.Forms.Panel pnl_kpi_masa;
        private System.Windows.Forms.Panel pnl_kpi_oturum;
        private System.Windows.Forms.TableLayoutPanel tlp_middle;
        private System.Windows.Forms.Panel pnl_masalar_card;
        private System.Windows.Forms.Panel pnl_masalar_header;
        private System.Windows.Forms.Label lbl_masalar_baslik;
        private System.Windows.Forms.Label lbl_masalar_yonet;
        private System.Windows.Forms.FlowLayoutPanel flp_masalar;
        private System.Windows.Forms.Panel pnl_aktivite_card;
        private System.Windows.Forms.Panel pnl_aktivite_header;
        private System.Windows.Forms.Label lbl_aktivite_baslik;
        private System.Windows.Forms.Label lbl_tumunu_gor;
        private System.Windows.Forms.Panel pnl_aktivite_liste;
        private System.Windows.Forms.TableLayoutPanel tlp_bottom;
        private System.Windows.Forms.Panel pnl_gelir_grafik;
        private System.Windows.Forms.Panel pnl_oyun_turleri;
        private System.Windows.Forms.Timer tmr_canli_saat;
    }
}
