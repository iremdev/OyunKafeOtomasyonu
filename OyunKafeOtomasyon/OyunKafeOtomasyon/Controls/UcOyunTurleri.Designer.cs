namespace OyunKafeOtomasyon.Controls
{
    partial class UcOyunTurleri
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
            this.pnl_kpi_max = new System.Windows.Forms.Panel();
            this.pnl_kpi_max_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_max_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_max_deger = new System.Windows.Forms.Label();
            this.pnl_kpi_ort = new System.Windows.Forms.Panel();
            this.pnl_kpi_ort_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_ort_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_ort_deger = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.pnl_grid_wrapper = new System.Windows.Forms.Panel();
            this.pnl_grid_card = new System.Windows.Forms.Panel();
            this.flp_tur_kartlari = new System.Windows.Forms.FlowLayoutPanel();
            this.dgv_oyun_turleri = new System.Windows.Forms.DataGridView();
            this.pnl_grid_header = new System.Windows.Forms.Panel();
            this.lbl_liste_baslik = new System.Windows.Forms.Label();
            this.lbl_kayit_sayisi = new System.Windows.Forms.Label();
            this.btn_gorunum_degistir = new System.Windows.Forms.Button();
            this.lbl_arama = new System.Windows.Forms.Label();
            this.txt_arama = new System.Windows.Forms.TextBox();
            this.pnl_form_card = new System.Windows.Forms.Panel();
            this.pnl_form_accent = new System.Windows.Forms.Panel();
            this.lbl_form_baslik = new System.Windows.Forms.Label();
            this.lbl_secili_bilgi = new System.Windows.Forms.Label();
            this.lbl_tur_adi = new System.Windows.Forms.Label();
            this.txt_tur_adi = new System.Windows.Forms.TextBox();
            this.lbl_ucret = new System.Windows.Forms.Label();
            this.nud_saatlik_ucret = new System.Windows.Forms.NumericUpDown();
            this.btn_ekle = new System.Windows.Forms.Button();
            this.btn_guncelle = new System.Windows.Forms.Button();
            this.btn_temizle = new System.Windows.Forms.Button();
            this.btn_yenile = new System.Windows.Forms.Button();
            this.btn_sil = new System.Windows.Forms.Button();
            this.lbl_ipucu = new System.Windows.Forms.Label();

            this.pnl_kpi.SuspendLayout();
            this.flp_kpi.SuspendLayout();
            this.pnl_kpi_toplam.SuspendLayout();
            this.pnl_kpi_max.SuspendLayout();
            this.pnl_kpi_ort.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.pnl_grid_wrapper.SuspendLayout();
            this.pnl_grid_card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_oyun_turleri)).BeginInit();
            this.pnl_grid_header.SuspendLayout();
            this.pnl_form_card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_saatlik_ucret)).BeginInit();
            this.SuspendLayout();

            // pnl_kpi
            this.pnl_kpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_kpi.Height = 96;
            this.pnl_kpi.Padding = new System.Windows.Forms.Padding(20, 14, 20, 6);
            this.pnl_kpi.Controls.Add(this.flp_kpi);

            this.flp_kpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flp_kpi.WrapContents = false;
            this.flp_kpi.Controls.Add(this.pnl_kpi_toplam);
            this.flp_kpi.Controls.Add(this.pnl_kpi_max);
            this.flp_kpi.Controls.Add(this.pnl_kpi_ort);

            // KPI 1
            this.pnl_kpi_toplam.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_toplam.Size = new System.Drawing.Size(220, 72);
            this.pnl_kpi_toplam.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnl_kpi_toplam.Controls.Add(this.lbl_kpi_toplam_deger);
            this.pnl_kpi_toplam.Controls.Add(this.lbl_kpi_toplam_baslik);
            this.pnl_kpi_toplam.Controls.Add(this.pnl_kpi_toplam_bar);

            this.pnl_kpi_toplam_bar.BackColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.pnl_kpi_toplam_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_toplam_bar.Width = 5;

            this.lbl_kpi_toplam_baslik.AutoSize = true;
            this.lbl_kpi_toplam_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_toplam_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_toplam_baslik.Location = new System.Drawing.Point(18, 12);
            this.lbl_kpi_toplam_baslik.Text = "TOPLAM OYUN TÜRÜ";

            this.lbl_kpi_toplam_deger.AutoSize = true;
            this.lbl_kpi_toplam_deger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_toplam_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_toplam_deger.Location = new System.Drawing.Point(18, 32);
            this.lbl_kpi_toplam_deger.Text = "0";

            // KPI 2
            this.pnl_kpi_max.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_max.Size = new System.Drawing.Size(240, 72);
            this.pnl_kpi_max.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnl_kpi_max.Controls.Add(this.lbl_kpi_max_deger);
            this.pnl_kpi_max.Controls.Add(this.lbl_kpi_max_baslik);
            this.pnl_kpi_max.Controls.Add(this.pnl_kpi_max_bar);

            this.pnl_kpi_max_bar.BackColor = System.Drawing.Color.FromArgb(108, 92, 231);
            this.pnl_kpi_max_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_max_bar.Width = 5;

            this.lbl_kpi_max_baslik.AutoSize = true;
            this.lbl_kpi_max_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_max_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_max_baslik.Location = new System.Drawing.Point(18, 12);
            this.lbl_kpi_max_baslik.Text = "EN YÜKSEK SAATLİK ÜCRET";

            this.lbl_kpi_max_deger.AutoSize = true;
            this.lbl_kpi_max_deger.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_max_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_max_deger.Location = new System.Drawing.Point(18, 33);
            this.lbl_kpi_max_deger.Text = "0,00 TL";

            // KPI 3
            this.pnl_kpi_ort.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_ort.Size = new System.Drawing.Size(240, 72);
            this.pnl_kpi_ort.Margin = new System.Windows.Forms.Padding(0);
            this.pnl_kpi_ort.Controls.Add(this.lbl_kpi_ort_deger);
            this.pnl_kpi_ort.Controls.Add(this.lbl_kpi_ort_baslik);
            this.pnl_kpi_ort.Controls.Add(this.pnl_kpi_ort_bar);

            this.pnl_kpi_ort_bar.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnl_kpi_ort_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_ort_bar.Width = 5;

            this.lbl_kpi_ort_baslik.AutoSize = true;
            this.lbl_kpi_ort_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_ort_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_ort_baslik.Location = new System.Drawing.Point(18, 12);
            this.lbl_kpi_ort_baslik.Text = "ORTALAMA SAATLİK ÜCRET";

            this.lbl_kpi_ort_deger.AutoSize = true;
            this.lbl_kpi_ort_deger.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_ort_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_ort_deger.Location = new System.Drawing.Point(18, 33);
            this.lbl_kpi_ort_deger.Text = "0,00 TL";

            // pnl_body
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnl_body.Controls.Add(this.pnl_grid_wrapper);
            this.pnl_body.Controls.Add(this.pnl_form_card);

            // pnl_form_card
            this.pnl_form_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_form_card.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_form_card.Width = 330;
            this.pnl_form_card.Controls.Add(this.lbl_ipucu);
            this.pnl_form_card.Controls.Add(this.btn_sil);
            this.pnl_form_card.Controls.Add(this.btn_yenile);
            this.pnl_form_card.Controls.Add(this.btn_temizle);
            this.pnl_form_card.Controls.Add(this.btn_guncelle);
            this.pnl_form_card.Controls.Add(this.btn_ekle);
            this.pnl_form_card.Controls.Add(this.nud_saatlik_ucret);
            this.pnl_form_card.Controls.Add(this.lbl_ucret);
            this.pnl_form_card.Controls.Add(this.txt_tur_adi);
            this.pnl_form_card.Controls.Add(this.lbl_tur_adi);
            this.pnl_form_card.Controls.Add(this.lbl_secili_bilgi);
            this.pnl_form_card.Controls.Add(this.lbl_form_baslik);
            this.pnl_form_card.Controls.Add(this.pnl_form_accent);

            this.pnl_form_accent.BackColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.pnl_form_accent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_form_accent.Height = 4;

            this.lbl_form_baslik.AutoSize = true;
            this.lbl_form_baslik.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lbl_form_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_form_baslik.Location = new System.Drawing.Point(20, 18);
            this.lbl_form_baslik.Text = "Oyun Türü Bilgileri";

            this.lbl_secili_bilgi.AutoSize = true;
            this.lbl_secili_bilgi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_secili_bilgi.ForeColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.lbl_secili_bilgi.Location = new System.Drawing.Point(21, 44);
            this.lbl_secili_bilgi.Text = "● Yeni Kayıt Modu";

            this.lbl_tur_adi.AutoSize = true;
            this.lbl_tur_adi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_tur_adi.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_tur_adi.Location = new System.Drawing.Point(20, 80);
            this.lbl_tur_adi.Text = "Oyun Türü Adı";

            this.txt_tur_adi.Location = new System.Drawing.Point(20, 102);
            this.txt_tur_adi.MaxLength = 50;
            this.txt_tur_adi.Name = "txt_tur_adi";
            this.txt_tur_adi.Size = new System.Drawing.Size(290, 28);
            this.txt_tur_adi.TabIndex = 0;

            this.lbl_ucret.AutoSize = true;
            this.lbl_ucret.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_ucret.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_ucret.Location = new System.Drawing.Point(20, 146);
            this.lbl_ucret.Text = "Saatlik Ücret (TL)";

            this.nud_saatlik_ucret.DecimalPlaces = 2;
            this.nud_saatlik_ucret.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.nud_saatlik_ucret.Location = new System.Drawing.Point(20, 168);
            this.nud_saatlik_ucret.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nud_saatlik_ucret.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nud_saatlik_ucret.Name = "nud_saatlik_ucret";
            this.nud_saatlik_ucret.Size = new System.Drawing.Size(290, 28);
            this.nud_saatlik_ucret.TabIndex = 1;
            this.nud_saatlik_ucret.Value = new decimal(new int[] { 60, 0, 0, 0 });

            this.btn_ekle.Location = new System.Drawing.Point(20, 224);
            this.btn_ekle.Name = "btn_ekle";
            this.btn_ekle.Size = new System.Drawing.Size(140, 38);
            this.btn_ekle.TabIndex = 2;
            this.btn_ekle.Text = "KAYDET";
            this.btn_ekle.Click += new System.EventHandler(this.btn_ekle_Click);

            this.btn_guncelle.Location = new System.Drawing.Point(170, 224);
            this.btn_guncelle.Name = "btn_guncelle";
            this.btn_guncelle.Size = new System.Drawing.Size(140, 38);
            this.btn_guncelle.TabIndex = 3;
            this.btn_guncelle.Text = "GÜNCELLE";
            this.btn_guncelle.Click += new System.EventHandler(this.btn_guncelle_Click);

            this.btn_temizle.Location = new System.Drawing.Point(20, 272);
            this.btn_temizle.Name = "btn_temizle";
            this.btn_temizle.Size = new System.Drawing.Size(140, 36);
            this.btn_temizle.TabIndex = 4;
            this.btn_temizle.Text = "TEMİZLE";
            this.btn_temizle.Click += new System.EventHandler(this.btn_temizle_Click);

            this.btn_yenile.Location = new System.Drawing.Point(170, 272);
            this.btn_yenile.Name = "btn_yenile";
            this.btn_yenile.Size = new System.Drawing.Size(140, 36);
            this.btn_yenile.TabIndex = 5;
            this.btn_yenile.Text = "LİSTEYİ YENİLE";
            this.btn_yenile.Click += new System.EventHandler(this.btn_yenile_Click);

            this.btn_sil.Location = new System.Drawing.Point(20, 318);
            this.btn_sil.Name = "btn_sil";
            this.btn_sil.Size = new System.Drawing.Size(290, 38);
            this.btn_sil.TabIndex = 6;
            this.btn_sil.Text = "SEÇİLİ OYUN TÜRÜNÜ SİL";
            this.btn_sil.Click += new System.EventHandler(this.btn_sil_Click);

            this.lbl_ipucu.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Regular);
            this.lbl_ipucu.ForeColor = System.Drawing.Color.FromArgb(130, 144, 165);
            this.lbl_ipucu.Location = new System.Drawing.Point(20, 372);
            this.lbl_ipucu.Size = new System.Drawing.Size(290, 44);
            this.lbl_ipucu.Text = "İpucu: Bir masaya atanmış oyun türleri ilişkisel bütünlük gereği silinemez.";

            // pnl_grid_wrapper
            this.pnl_grid_wrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_grid_wrapper.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.pnl_grid_wrapper.Controls.Add(this.pnl_grid_card);

            // pnl_grid_card
            this.pnl_grid_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_grid_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_grid_card.Padding = new System.Windows.Forms.Padding(16);
            this.pnl_grid_card.Controls.Add(this.flp_tur_kartlari);
            this.pnl_grid_card.Controls.Add(this.dgv_oyun_turleri);
            this.pnl_grid_card.Controls.Add(this.pnl_grid_header);

            // flp_tur_kartlari
            this.flp_tur_kartlari.AutoScroll = true;
            this.flp_tur_kartlari.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.flp_tur_kartlari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flp_tur_kartlari.Name = "flp_tur_kartlari";
            this.flp_tur_kartlari.Padding = new System.Windows.Forms.Padding(2, 6, 2, 6);

            // pnl_grid_header
            this.pnl_grid_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_grid_header.Height = 52;
            this.pnl_grid_header.Controls.Add(this.btn_gorunum_degistir);
            this.pnl_grid_header.Controls.Add(this.lbl_kayit_sayisi);
            this.pnl_grid_header.Controls.Add(this.txt_arama);
            this.pnl_grid_header.Controls.Add(this.lbl_arama);
            this.pnl_grid_header.Controls.Add(this.lbl_liste_baslik);

            this.btn_gorunum_degistir.Location = new System.Drawing.Point(165, 8);
            this.btn_gorunum_degistir.Name = "btn_gorunum_degistir";
            this.btn_gorunum_degistir.Size = new System.Drawing.Size(142, 32);
            this.btn_gorunum_degistir.TabIndex = 6;
            this.btn_gorunum_degistir.Text = "Liste Görünümü";
            this.btn_gorunum_degistir.Click += new System.EventHandler(this.btn_gorunum_degistir_Click);

            this.lbl_liste_baslik.AutoSize = true;
            this.lbl_liste_baslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_liste_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_liste_baslik.Location = new System.Drawing.Point(0, 6);
            this.lbl_liste_baslik.Text = "Kayıtlı Oyun Türleri";

            this.lbl_kayit_sayisi.AutoSize = true;
            this.lbl_kayit_sayisi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lbl_kayit_sayisi.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kayit_sayisi.Location = new System.Drawing.Point(2, 30);
            this.lbl_kayit_sayisi.Text = "0 kayıt listeleniyor";

            this.lbl_arama.AutoSize = true;
            this.lbl_arama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_arama.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_arama.Location = new System.Drawing.Point(240, 14);
            this.lbl_arama.Text = "Ara:";

            this.txt_arama.Location = new System.Drawing.Point(278, 10);
            this.txt_arama.Name = "txt_arama";
            this.txt_arama.Size = new System.Drawing.Size(220, 28);
            this.txt_arama.TabIndex = 7;
            this.txt_arama.TextChanged += new System.EventHandler(this.txt_arama_TextChanged);

            // dgv_oyun_turleri
            this.dgv_oyun_turleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_oyun_turleri.Name = "dgv_oyun_turleri";
            this.dgv_oyun_turleri.TabIndex = 8;
            this.dgv_oyun_turleri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_oyun_turleri_CellClick);

            // UcOyunTurleri
            this.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_kpi);
            this.Name = "UcOyunTurleri";
            this.Size = new System.Drawing.Size(920, 620);
            this.Load += new System.EventHandler(this.UcOyunTurleri_Load);

            this.pnl_kpi.ResumeLayout(false);
            this.flp_kpi.ResumeLayout(false);
            this.pnl_kpi_toplam.ResumeLayout(false);
            this.pnl_kpi_toplam.PerformLayout();
            this.pnl_kpi_max.ResumeLayout(false);
            this.pnl_kpi_max.PerformLayout();
            this.pnl_kpi_ort.ResumeLayout(false);
            this.pnl_kpi_ort.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_grid_wrapper.ResumeLayout(false);
            this.pnl_grid_card.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_oyun_turleri)).EndInit();
            this.pnl_grid_header.ResumeLayout(false);
            this.pnl_grid_header.PerformLayout();
            this.pnl_form_card.ResumeLayout(false);
            this.pnl_form_card.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_saatlik_ucret)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnl_kpi;
        private System.Windows.Forms.FlowLayoutPanel flp_kpi;
        private System.Windows.Forms.Panel pnl_kpi_toplam;
        private System.Windows.Forms.Panel pnl_kpi_toplam_bar;
        private System.Windows.Forms.Label lbl_kpi_toplam_baslik;
        private System.Windows.Forms.Label lbl_kpi_toplam_deger;
        private System.Windows.Forms.Panel pnl_kpi_max;
        private System.Windows.Forms.Panel pnl_kpi_max_bar;
        private System.Windows.Forms.Label lbl_kpi_max_baslik;
        private System.Windows.Forms.Label lbl_kpi_max_deger;
        private System.Windows.Forms.Panel pnl_kpi_ort;
        private System.Windows.Forms.Panel pnl_kpi_ort_bar;
        private System.Windows.Forms.Label lbl_kpi_ort_baslik;
        private System.Windows.Forms.Label lbl_kpi_ort_deger;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Panel pnl_form_card;
        private System.Windows.Forms.Panel pnl_form_accent;
        private System.Windows.Forms.Label lbl_form_baslik;
        private System.Windows.Forms.Label lbl_secili_bilgi;
        private System.Windows.Forms.Label lbl_tur_adi;
        private System.Windows.Forms.TextBox txt_tur_adi;
        private System.Windows.Forms.Label lbl_ucret;
        private System.Windows.Forms.NumericUpDown nud_saatlik_ucret;
        private System.Windows.Forms.Button btn_ekle;
        private System.Windows.Forms.Button btn_guncelle;
        private System.Windows.Forms.Button btn_temizle;
        private System.Windows.Forms.Button btn_yenile;
        private System.Windows.Forms.Button btn_sil;
        private System.Windows.Forms.Label lbl_ipucu;
        private System.Windows.Forms.Panel pnl_grid_wrapper;
        private System.Windows.Forms.Panel pnl_grid_card;
        private System.Windows.Forms.Panel pnl_grid_header;
        private System.Windows.Forms.Label lbl_liste_baslik;
        private System.Windows.Forms.Label lbl_kayit_sayisi;
        private System.Windows.Forms.Button btn_gorunum_degistir;
        private System.Windows.Forms.Label lbl_arama;
        private System.Windows.Forms.TextBox txt_arama;
        private System.Windows.Forms.FlowLayoutPanel flp_tur_kartlari;
        private System.Windows.Forms.DataGridView dgv_oyun_turleri;
    }
}
