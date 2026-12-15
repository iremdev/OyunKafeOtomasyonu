namespace OyunKafeOtomasyon
{
    partial class Form_AnaMenu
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
            this.pnl_sidebar = new System.Windows.Forms.Panel();
            this.pnl_logo = new System.Windows.Forms.Panel();
            this.lbl_logo_baslik = new System.Windows.Forms.Label();
            this.lbl_logo_alt = new System.Windows.Forms.Label();
            this.pnl_logo_line = new System.Windows.Forms.Panel();
            this.pnl_nav_container = new System.Windows.Forms.Panel();
            this.pnl_active_indicator = new System.Windows.Forms.Panel();
            this.btn_nav_dashboard = new System.Windows.Forms.Button();
            this.btn_nav_musteriler = new System.Windows.Forms.Button();
            this.btn_nav_oyunturleri = new System.Windows.Forms.Button();
            this.btn_nav_masalar = new System.Windows.Forms.Button();
            this.btn_nav_urunler = new System.Windows.Forms.Button();
            this.btn_nav_oturumlar = new System.Windows.Forms.Button();
            this.btn_nav_raporlar = new System.Windows.Forms.Button();
            this.btn_nav_loglar = new System.Windows.Forms.Button();
            this.btn_nav_cikis = new System.Windows.Forms.Button();
            this.pnl_main = new System.Windows.Forms.Panel();
            this.pnl_header = new System.Windows.Forms.Panel();
            this.pnl_header_line = new System.Windows.Forms.Panel();
            this.lbl_sayfa_baslik = new System.Windows.Forms.Label();
            this.lbl_sayfa_altbaslik = new System.Windows.Forms.Label();
            this.lbl_db_durum = new System.Windows.Forms.Label();
            this.lbl_saat = new System.Windows.Forms.Label();
            this.pnl_content = new System.Windows.Forms.Panel();
            this.tmr_saat = new System.Windows.Forms.Timer(this.components);

            this.pnl_sidebar.SuspendLayout();
            this.pnl_logo.SuspendLayout();
            this.pnl_nav_container.SuspendLayout();
            this.pnl_main.SuspendLayout();
            this.pnl_header.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnl_sidebar
            // 
            this.pnl_sidebar.BackColor = System.Drawing.Color.FromArgb(14, 17, 26);
            this.pnl_sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_sidebar.Name = "pnl_sidebar";
            this.pnl_sidebar.Width = 235;
            this.pnl_sidebar.Controls.Add(this.pnl_nav_container);
            this.pnl_sidebar.Controls.Add(this.btn_nav_cikis);
            this.pnl_sidebar.Controls.Add(this.pnl_logo);

            // 
            // pnl_logo
            // 
            this.pnl_logo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_logo.Height = 84;
            this.pnl_logo.Controls.Add(this.pnl_logo_line);
            this.pnl_logo.Controls.Add(this.lbl_logo_alt);
            this.pnl_logo.Controls.Add(this.lbl_logo_baslik);

            this.lbl_logo_baslik.AutoSize = true;
            this.lbl_logo_baslik.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lbl_logo_baslik.ForeColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.lbl_logo_baslik.Location = new System.Drawing.Point(20, 18);
            this.lbl_logo_baslik.Text = "🎮 OYUN KAFE";

            this.lbl_logo_alt.AutoSize = true;
            this.lbl_logo_alt.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lbl_logo_alt.ForeColor = System.Drawing.Color.FromArgb(130, 144, 165);
            this.lbl_logo_alt.Location = new System.Drawing.Point(24, 48);
            this.lbl_logo_alt.Text = "VTYS Yönetim Otomasyonu";

            this.pnl_logo_line.BackColor = System.Drawing.Color.FromArgb(30, 38, 56);
            this.pnl_logo_line.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_logo_line.Height = 1;

            // 
            // pnl_nav_container
            // 
            this.pnl_nav_container.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_nav_container.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.pnl_nav_container.Controls.Add(this.pnl_active_indicator);
            this.pnl_nav_container.Controls.Add(this.btn_nav_loglar);
            this.pnl_nav_container.Controls.Add(this.btn_nav_raporlar);
            this.pnl_nav_container.Controls.Add(this.btn_nav_oturumlar);
            this.pnl_nav_container.Controls.Add(this.btn_nav_urunler);
            this.pnl_nav_container.Controls.Add(this.btn_nav_masalar);
            this.pnl_nav_container.Controls.Add(this.btn_nav_oyunturleri);
            this.pnl_nav_container.Controls.Add(this.btn_nav_musteriler);
            this.pnl_nav_container.Controls.Add(this.btn_nav_dashboard);

            this.pnl_active_indicator.BackColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.pnl_active_indicator.Location = new System.Drawing.Point(0, 58);
            this.pnl_active_indicator.Size = new System.Drawing.Size(4, 46);

            // Nav Buttons
            this.btn_nav_dashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_nav_dashboard.Height = 46;
            this.btn_nav_dashboard.Name = "btn_nav_dashboard";
            this.btn_nav_dashboard.Text = "📊   Dashboard";
            this.btn_nav_dashboard.Click += new System.EventHandler(this.btn_nav_dashboard_Click);

            this.btn_nav_musteriler.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_nav_musteriler.Height = 46;
            this.btn_nav_musteriler.Name = "btn_nav_musteriler";
            this.btn_nav_musteriler.Text = "👥   Müşteriler";
            this.btn_nav_musteriler.Click += new System.EventHandler(this.btn_nav_musteriler_Click);

            this.btn_nav_oyunturleri.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_nav_oyunturleri.Height = 46;
            this.btn_nav_oyunturleri.Name = "btn_nav_oyunturleri";
            this.btn_nav_oyunturleri.Text = "🕹️   Oyun Türleri";
            this.btn_nav_oyunturleri.Click += new System.EventHandler(this.btn_nav_oyunturleri_Click);

            this.btn_nav_masalar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_nav_masalar.Height = 46;
            this.btn_nav_masalar.Name = "btn_nav_masalar";
            this.btn_nav_masalar.Text = "🖥️   Masa Yönetimi";
            this.btn_nav_masalar.Click += new System.EventHandler(this.btn_nav_masalar_Click);

            this.btn_nav_urunler.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_nav_urunler.Height = 46;
            this.btn_nav_urunler.Name = "btn_nav_urunler";
            this.btn_nav_urunler.Text = "☕   Kafe Ürünleri";
            this.btn_nav_urunler.Click += new System.EventHandler(this.btn_nav_urunler_Click);

            this.btn_nav_oturumlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_nav_oturumlar.Height = 46;
            this.btn_nav_oturumlar.Name = "btn_nav_oturumlar";
            this.btn_nav_oturumlar.Text = "⏱️   Oturum & Satış";
            this.btn_nav_oturumlar.Click += new System.EventHandler(this.btn_nav_oturumlar_Click);

            this.btn_nav_raporlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_nav_raporlar.Height = 46;
            this.btn_nav_raporlar.Name = "btn_nav_raporlar";
            this.btn_nav_raporlar.Text = "📈   Raporlar & Analiz";
            this.btn_nav_raporlar.Click += new System.EventHandler(this.btn_nav_raporlar_Click);

            this.btn_nav_loglar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_nav_loglar.Height = 46;
            this.btn_nav_loglar.Name = "btn_nav_loglar";
            this.btn_nav_loglar.Text = "📜   İşlem Logları";
            this.btn_nav_loglar.Click += new System.EventHandler(this.btn_nav_loglar_Click);

            // Exit Button
            this.btn_nav_cikis.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_nav_cikis.Height = 48;
            this.btn_nav_cikis.Name = "btn_nav_cikis";
            this.btn_nav_cikis.Text = "🚪   Çıkış Yap";
            this.btn_nav_cikis.Click += new System.EventHandler(this.btn_nav_cikis_Click);

            // 
            // pnl_main
            // 
            this.pnl_main.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.pnl_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_main.Controls.Add(this.pnl_content);
            this.pnl_main.Controls.Add(this.pnl_header);

            // 
            // pnl_header
            // 
            this.pnl_header.BackColor = System.Drawing.Color.FromArgb(22, 27, 41);
            this.pnl_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_header.Height = 66;
            this.pnl_header.Controls.Add(this.lbl_saat);
            this.pnl_header.Controls.Add(this.lbl_db_durum);
            this.pnl_header.Controls.Add(this.lbl_sayfa_altbaslik);
            this.pnl_header.Controls.Add(this.lbl_sayfa_baslik);
            this.pnl_header.Controls.Add(this.pnl_header_line);

            this.pnl_header_line.BackColor = System.Drawing.Color.FromArgb(36, 46, 68);
            this.pnl_header_line.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_header_line.Height = 1;

            this.lbl_sayfa_baslik.AutoSize = true;
            this.lbl_sayfa_baslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_sayfa_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_sayfa_baslik.Location = new System.Drawing.Point(22, 10);
            this.lbl_sayfa_baslik.Text = "Müşteri Yönetimi";

            this.lbl_sayfa_altbaslik.AutoSize = true;
            this.lbl_sayfa_altbaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lbl_sayfa_altbaslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_sayfa_altbaslik.Location = new System.Drawing.Point(24, 38);
            this.lbl_sayfa_altbaslik.Text = "Stored Procedure tabanlı müşteri kayıt ve üyelik işlemleri";

            this.lbl_db_durum.AutoSize = true;
            this.lbl_db_durum.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_db_durum.ForeColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.lbl_db_durum.Location = new System.Drawing.Point(820, 14);
            this.lbl_db_durum.Text = "● OyunKafeDB Bağlı";

            this.lbl_saat.AutoSize = true;
            this.lbl_saat.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lbl_saat.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_saat.Location = new System.Drawing.Point(820, 36);
            this.lbl_saat.Text = "15.12.2026 • 00:00:00";

            // 
            // pnl_content
            // 
            this.pnl_content.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.pnl_content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_content.Name = "pnl_content";

            // 
            // tmr_saat
            // 
            this.tmr_saat.Interval = 1000;
            this.tmr_saat.Tick += new System.EventHandler(this.tmr_saat_Tick);

            // 
            // Form_AnaMenu
            // 
            this.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.ClientSize = new System.Drawing.Size(1220, 720);
            this.MinimumSize = new System.Drawing.Size(1060, 640);
            this.Controls.Add(this.pnl_main);
            this.Controls.Add(this.pnl_sidebar);
            this.Name = "Form_AnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oyun Kafe Otomasyonu — Yönetim Paneli";
            this.Load += new System.EventHandler(this.Form_AnaMenu_Load);

            this.pnl_sidebar.ResumeLayout(false);
            this.pnl_logo.ResumeLayout(false);
            this.pnl_logo.PerformLayout();
            this.pnl_nav_container.ResumeLayout(false);
            this.pnl_main.ResumeLayout(false);
            this.pnl_header.ResumeLayout(false);
            this.pnl_header.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnl_sidebar;
        private System.Windows.Forms.Panel pnl_logo;
        private System.Windows.Forms.Label lbl_logo_baslik;
        private System.Windows.Forms.Label lbl_logo_alt;
        private System.Windows.Forms.Panel pnl_logo_line;
        private System.Windows.Forms.Panel pnl_nav_container;
        private System.Windows.Forms.Panel pnl_active_indicator;
        private System.Windows.Forms.Button btn_nav_dashboard;
        private System.Windows.Forms.Button btn_nav_musteriler;
        private System.Windows.Forms.Button btn_nav_oyunturleri;
        private System.Windows.Forms.Button btn_nav_masalar;
        private System.Windows.Forms.Button btn_nav_urunler;
        private System.Windows.Forms.Button btn_nav_oturumlar;
        private System.Windows.Forms.Button btn_nav_raporlar;
        private System.Windows.Forms.Button btn_nav_loglar;
        private System.Windows.Forms.Button btn_nav_cikis;
        private System.Windows.Forms.Panel pnl_main;
        private System.Windows.Forms.Panel pnl_header;
        private System.Windows.Forms.Panel pnl_header_line;
        private System.Windows.Forms.Label lbl_sayfa_baslik;
        private System.Windows.Forms.Label lbl_sayfa_altbaslik;
        private System.Windows.Forms.Label lbl_db_durum;
        private System.Windows.Forms.Label lbl_saat;
        private System.Windows.Forms.Panel pnl_content;
        private System.Windows.Forms.Timer tmr_saat;
    }
}
