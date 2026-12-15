namespace OyunKafeOtomasyon.Controls
{
    partial class UcMusteriler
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
            this.pnl_kpi_vip = new System.Windows.Forms.Panel();
            this.pnl_kpi_vip_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_vip_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_vip_deger = new System.Windows.Forms.Label();
            this.pnl_kpi_standart = new System.Windows.Forms.Panel();
            this.pnl_kpi_standart_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_standart_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_standart_deger = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.pnl_grid_wrapper = new System.Windows.Forms.Panel();
            this.pnl_grid_card = new System.Windows.Forms.Panel();
            this.dgv_musteriler = new System.Windows.Forms.DataGridView();
            this.pnl_grid_header = new System.Windows.Forms.Panel();
            this.lbl_liste_baslik = new System.Windows.Forms.Label();
            this.lbl_arama = new System.Windows.Forms.Label();
            this.txt_arama = new System.Windows.Forms.TextBox();
            this.lbl_kayit_sayisi = new System.Windows.Forms.Label();
            this.pnl_form_card = new System.Windows.Forms.Panel();
            this.pnl_form_accent = new System.Windows.Forms.Panel();
            this.lbl_form_baslik = new System.Windows.Forms.Label();
            this.lbl_secili_bilgi = new System.Windows.Forms.Label();
            this.lbl_m_ad = new System.Windows.Forms.Label();
            this.txt_m_ad = new System.Windows.Forms.TextBox();
            this.lbl_m_soyad = new System.Windows.Forms.Label();
            this.txt_m_soyad = new System.Windows.Forms.TextBox();
            this.lbl_m_tel = new System.Windows.Forms.Label();
            this.msk_m_tel = new System.Windows.Forms.MaskedTextBox();
            this.lbl_m_uyelik = new System.Windows.Forms.Label();
            this.cmb_m_uyelik = new System.Windows.Forms.ComboBox();
            this.btn_m_ekle = new System.Windows.Forms.Button();
            this.btn_m_guncelle = new System.Windows.Forms.Button();
            this.btn_m_temizle = new System.Windows.Forms.Button();
            this.btn_m_yenile = new System.Windows.Forms.Button();
            this.btn_m_sil = new System.Windows.Forms.Button();
            this.lbl_ipucu = new System.Windows.Forms.Label();

            this.pnl_kpi.SuspendLayout();
            this.flp_kpi.SuspendLayout();
            this.pnl_kpi_toplam.SuspendLayout();
            this.pnl_kpi_vip.SuspendLayout();
            this.pnl_kpi_standart.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.pnl_grid_wrapper.SuspendLayout();
            this.pnl_grid_card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_musteriler)).BeginInit();
            this.pnl_grid_header.SuspendLayout();
            this.pnl_form_card.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnl_kpi
            // 
            this.pnl_kpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_kpi.Height = 96;
            this.pnl_kpi.Padding = new System.Windows.Forms.Padding(20, 14, 20, 6);
            this.pnl_kpi.Controls.Add(this.flp_kpi);

            // 
            // flp_kpi
            // 
            this.flp_kpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flp_kpi.WrapContents = false;
            this.flp_kpi.Controls.Add(this.pnl_kpi_toplam);
            this.flp_kpi.Controls.Add(this.pnl_kpi_vip);
            this.flp_kpi.Controls.Add(this.pnl_kpi_standart);

            // KPI 1: Toplam Musteri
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
            this.lbl_kpi_toplam_baslik.Text = "TOPLAM MÜŞTERİ";

            this.lbl_kpi_toplam_deger.AutoSize = true;
            this.lbl_kpi_toplam_deger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_toplam_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_toplam_deger.Location = new System.Drawing.Point(18, 32);
            this.lbl_kpi_toplam_deger.Text = "0";

            // KPI 2: VIP Uyeler
            this.pnl_kpi_vip.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_vip.Size = new System.Drawing.Size(220, 72);
            this.pnl_kpi_vip.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnl_kpi_vip.Controls.Add(this.lbl_kpi_vip_deger);
            this.pnl_kpi_vip.Controls.Add(this.lbl_kpi_vip_baslik);
            this.pnl_kpi_vip.Controls.Add(this.pnl_kpi_vip_bar);

            this.pnl_kpi_vip_bar.BackColor = System.Drawing.Color.FromArgb(108, 92, 231);
            this.pnl_kpi_vip_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_vip_bar.Width = 5;

            this.lbl_kpi_vip_baslik.AutoSize = true;
            this.lbl_kpi_vip_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_vip_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_vip_baslik.Location = new System.Drawing.Point(18, 12);
            this.lbl_kpi_vip_baslik.Text = "VIP ÜYELER";

            this.lbl_kpi_vip_deger.AutoSize = true;
            this.lbl_kpi_vip_deger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_vip_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_vip_deger.Location = new System.Drawing.Point(18, 32);
            this.lbl_kpi_vip_deger.Text = "0";

            // KPI 3: Standart Uyeler
            this.pnl_kpi_standart.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_standart.Size = new System.Drawing.Size(220, 72);
            this.pnl_kpi_standart.Margin = new System.Windows.Forms.Padding(0);
            this.pnl_kpi_standart.Controls.Add(this.lbl_kpi_standart_deger);
            this.pnl_kpi_standart.Controls.Add(this.lbl_kpi_standart_baslik);
            this.pnl_kpi_standart.Controls.Add(this.pnl_kpi_standart_bar);

            this.pnl_kpi_standart_bar.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnl_kpi_standart_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_standart_bar.Width = 5;

            this.lbl_kpi_standart_baslik.AutoSize = true;
            this.lbl_kpi_standart_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_standart_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_standart_baslik.Location = new System.Drawing.Point(18, 12);
            this.lbl_kpi_standart_baslik.Text = "STANDART ÜYELER";

            this.lbl_kpi_standart_deger.AutoSize = true;
            this.lbl_kpi_standart_deger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_standart_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_standart_deger.Location = new System.Drawing.Point(18, 32);
            this.lbl_kpi_standart_deger.Text = "0";

            // 
            // pnl_body
            // 
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnl_body.Controls.Add(this.pnl_grid_wrapper);
            this.pnl_body.Controls.Add(this.pnl_form_card);

            // 
            // pnl_form_card (Sol Kart)
            // 
            this.pnl_form_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_form_card.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_form_card.Width = 330;
            this.pnl_form_card.Controls.Add(this.lbl_ipucu);
            this.pnl_form_card.Controls.Add(this.btn_m_sil);
            this.pnl_form_card.Controls.Add(this.btn_m_yenile);
            this.pnl_form_card.Controls.Add(this.btn_m_temizle);
            this.pnl_form_card.Controls.Add(this.btn_m_guncelle);
            this.pnl_form_card.Controls.Add(this.btn_m_ekle);
            this.pnl_form_card.Controls.Add(this.cmb_m_uyelik);
            this.pnl_form_card.Controls.Add(this.lbl_m_uyelik);
            this.pnl_form_card.Controls.Add(this.msk_m_tel);
            this.pnl_form_card.Controls.Add(this.lbl_m_tel);
            this.pnl_form_card.Controls.Add(this.txt_m_soyad);
            this.pnl_form_card.Controls.Add(this.lbl_m_soyad);
            this.pnl_form_card.Controls.Add(this.txt_m_ad);
            this.pnl_form_card.Controls.Add(this.lbl_m_ad);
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
            this.lbl_form_baslik.Text = "Müşteri Bilgileri";

            this.lbl_secili_bilgi.AutoSize = true;
            this.lbl_secili_bilgi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_secili_bilgi.ForeColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.lbl_secili_bilgi.Location = new System.Drawing.Point(21, 44);
            this.lbl_secili_bilgi.Text = "● Yeni Kayıt Modu";

            this.lbl_m_ad.AutoSize = true;
            this.lbl_m_ad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_m_ad.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_m_ad.Location = new System.Drawing.Point(20, 74);
            this.lbl_m_ad.Text = "Müşteri Adı";

            this.txt_m_ad.Location = new System.Drawing.Point(20, 96);
            this.txt_m_ad.MaxLength = 50;
            this.txt_m_ad.Name = "txt_m_ad";
            this.txt_m_ad.Size = new System.Drawing.Size(290, 28);
            this.txt_m_ad.TabIndex = 0;

            this.lbl_m_soyad.AutoSize = true;
            this.lbl_m_soyad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_m_soyad.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_m_soyad.Location = new System.Drawing.Point(20, 134);
            this.lbl_m_soyad.Text = "Müşteri Soyadı";

            this.txt_m_soyad.Location = new System.Drawing.Point(20, 156);
            this.txt_m_soyad.MaxLength = 50;
            this.txt_m_soyad.Name = "txt_m_soyad";
            this.txt_m_soyad.Size = new System.Drawing.Size(290, 28);
            this.txt_m_soyad.TabIndex = 1;

            this.lbl_m_tel.AutoSize = true;
            this.lbl_m_tel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_m_tel.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_m_tel.Location = new System.Drawing.Point(20, 194);
            this.lbl_m_tel.Text = "Telefon Numarası";

            this.msk_m_tel.Location = new System.Drawing.Point(20, 216);
            this.msk_m_tel.Mask = "\\0 (000) 000 00 00";
            this.msk_m_tel.Name = "msk_m_tel";
            this.msk_m_tel.Size = new System.Drawing.Size(290, 28);
            this.msk_m_tel.TabIndex = 2;

            this.lbl_m_uyelik.AutoSize = true;
            this.lbl_m_uyelik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_m_uyelik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_m_uyelik.Location = new System.Drawing.Point(20, 254);
            this.lbl_m_uyelik.Text = "Üyelik Tipi";

            this.cmb_m_uyelik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_m_uyelik.Items.AddRange(new object[] { "Standart", "VIP" });
            this.cmb_m_uyelik.Location = new System.Drawing.Point(20, 276);
            this.cmb_m_uyelik.Name = "cmb_m_uyelik";
            this.cmb_m_uyelik.Size = new System.Drawing.Size(290, 28);
            this.cmb_m_uyelik.TabIndex = 3;

            this.btn_m_ekle.Location = new System.Drawing.Point(20, 326);
            this.btn_m_ekle.Name = "btn_m_ekle";
            this.btn_m_ekle.Size = new System.Drawing.Size(140, 38);
            this.btn_m_ekle.TabIndex = 4;
            this.btn_m_ekle.Text = "KAYDET";
            this.btn_m_ekle.Click += new System.EventHandler(this.btn_m_ekle_Click);

            this.btn_m_guncelle.Location = new System.Drawing.Point(170, 326);
            this.btn_m_guncelle.Name = "btn_m_guncelle";
            this.btn_m_guncelle.Size = new System.Drawing.Size(140, 38);
            this.btn_m_guncelle.TabIndex = 5;
            this.btn_m_guncelle.Text = "GÜNCELLE";
            this.btn_m_guncelle.Click += new System.EventHandler(this.btn_m_guncelle_Click);

            this.btn_m_temizle.Location = new System.Drawing.Point(20, 374);
            this.btn_m_temizle.Name = "btn_m_temizle";
            this.btn_m_temizle.Size = new System.Drawing.Size(140, 36);
            this.btn_m_temizle.TabIndex = 6;
            this.btn_m_temizle.Text = "TEMİZLE";
            this.btn_m_temizle.Click += new System.EventHandler(this.btn_m_temizle_Click);

            this.btn_m_yenile.Location = new System.Drawing.Point(170, 374);
            this.btn_m_yenile.Name = "btn_m_yenile";
            this.btn_m_yenile.Size = new System.Drawing.Size(140, 36);
            this.btn_m_yenile.TabIndex = 7;
            this.btn_m_yenile.Text = "LİSTEYİ YENİLE";
            this.btn_m_yenile.Click += new System.EventHandler(this.btn_m_yenile_Click);

            this.btn_m_sil.Location = new System.Drawing.Point(20, 420);
            this.btn_m_sil.Name = "btn_m_sil";
            this.btn_m_sil.Size = new System.Drawing.Size(290, 38);
            this.btn_m_sil.TabIndex = 8;
            this.btn_m_sil.Text = "SEÇİLİ MÜŞTERİYİ SİL";
            this.btn_m_sil.Click += new System.EventHandler(this.btn_m_sil_Click);

            this.lbl_ipucu.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Regular);
            this.lbl_ipucu.ForeColor = System.Drawing.Color.FromArgb(130, 144, 165);
            this.lbl_ipucu.Location = new System.Drawing.Point(20, 470);
            this.lbl_ipucu.Size = new System.Drawing.Size(290, 36);
            this.lbl_ipucu.Text = "İpucu: Güncellemek veya silmek için sağdaki listeden bir müşteriye tıklayın.";

            // 
            // pnl_grid_wrapper (Sag Kart Bosluklu Tasiyici)
            // 
            this.pnl_grid_wrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_grid_wrapper.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.pnl_grid_wrapper.Controls.Add(this.pnl_grid_card);

            // 
            // pnl_grid_card
            // 
            this.pnl_grid_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_grid_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_grid_card.Padding = new System.Windows.Forms.Padding(16);
            this.pnl_grid_card.Controls.Add(this.dgv_musteriler);
            this.pnl_grid_card.Controls.Add(this.pnl_grid_header);

            // 
            // pnl_grid_header
            // 
            this.pnl_grid_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_grid_header.Height = 52;
            this.pnl_grid_header.Controls.Add(this.lbl_kayit_sayisi);
            this.pnl_grid_header.Controls.Add(this.txt_arama);
            this.pnl_grid_header.Controls.Add(this.lbl_arama);
            this.pnl_grid_header.Controls.Add(this.lbl_liste_baslik);

            this.lbl_liste_baslik.AutoSize = true;
            this.lbl_liste_baslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_liste_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_liste_baslik.Location = new System.Drawing.Point(0, 6);
            this.lbl_liste_baslik.Text = "Kayıtlı Müşteriler";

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
            this.txt_arama.TabIndex = 9;
            this.txt_arama.TextChanged += new System.EventHandler(this.txt_arama_TextChanged);

            // 
            // dgv_musteriler
            // 
            this.dgv_musteriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_musteriler.Name = "dgv_musteriler";
            this.dgv_musteriler.TabIndex = 10;
            this.dgv_musteriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_musteriler_CellClick);
            this.dgv_musteriler.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgv_musteriler_CellFormatting);

            // 
            // UcMusteriler
            // 
            this.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_kpi);
            this.Name = "UcMusteriler";
            this.Size = new System.Drawing.Size(920, 620);
            this.Load += new System.EventHandler(this.UcMusteriler_Load);

            this.pnl_kpi.ResumeLayout(false);
            this.flp_kpi.ResumeLayout(false);
            this.pnl_kpi_toplam.ResumeLayout(false);
            this.pnl_kpi_toplam.PerformLayout();
            this.pnl_kpi_vip.ResumeLayout(false);
            this.pnl_kpi_vip.PerformLayout();
            this.pnl_kpi_standart.ResumeLayout(false);
            this.pnl_kpi_standart.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_grid_wrapper.ResumeLayout(false);
            this.pnl_grid_card.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_musteriler)).EndInit();
            this.pnl_grid_header.ResumeLayout(false);
            this.pnl_grid_header.PerformLayout();
            this.pnl_form_card.ResumeLayout(false);
            this.pnl_form_card.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnl_kpi;
        private System.Windows.Forms.FlowLayoutPanel flp_kpi;
        private System.Windows.Forms.Panel pnl_kpi_toplam;
        private System.Windows.Forms.Panel pnl_kpi_toplam_bar;
        private System.Windows.Forms.Label lbl_kpi_toplam_baslik;
        private System.Windows.Forms.Label lbl_kpi_toplam_deger;
        private System.Windows.Forms.Panel pnl_kpi_vip;
        private System.Windows.Forms.Panel pnl_kpi_vip_bar;
        private System.Windows.Forms.Label lbl_kpi_vip_baslik;
        private System.Windows.Forms.Label lbl_kpi_vip_deger;
        private System.Windows.Forms.Panel pnl_kpi_standart;
        private System.Windows.Forms.Panel pnl_kpi_standart_bar;
        private System.Windows.Forms.Label lbl_kpi_standart_baslik;
        private System.Windows.Forms.Label lbl_kpi_standart_deger;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Panel pnl_form_card;
        private System.Windows.Forms.Panel pnl_form_accent;
        private System.Windows.Forms.Label lbl_form_baslik;
        private System.Windows.Forms.Label lbl_secili_bilgi;
        private System.Windows.Forms.Label lbl_m_ad;
        private System.Windows.Forms.TextBox txt_m_ad;
        private System.Windows.Forms.Label lbl_m_soyad;
        private System.Windows.Forms.TextBox txt_m_soyad;
        private System.Windows.Forms.Label lbl_m_tel;
        private System.Windows.Forms.MaskedTextBox msk_m_tel;
        private System.Windows.Forms.Label lbl_m_uyelik;
        private System.Windows.Forms.ComboBox cmb_m_uyelik;
        private System.Windows.Forms.Button btn_m_ekle;
        private System.Windows.Forms.Button btn_m_guncelle;
        private System.Windows.Forms.Button btn_m_temizle;
        private System.Windows.Forms.Button btn_m_yenile;
        private System.Windows.Forms.Button btn_m_sil;
        private System.Windows.Forms.Label lbl_ipucu;
        private System.Windows.Forms.Panel pnl_grid_wrapper;
        private System.Windows.Forms.Panel pnl_grid_card;
        private System.Windows.Forms.Panel pnl_grid_header;
        private System.Windows.Forms.Label lbl_liste_baslik;
        private System.Windows.Forms.Label lbl_kayit_sayisi;
        private System.Windows.Forms.Label lbl_arama;
        private System.Windows.Forms.TextBox txt_arama;
        private System.Windows.Forms.DataGridView dgv_musteriler;
    }
}
