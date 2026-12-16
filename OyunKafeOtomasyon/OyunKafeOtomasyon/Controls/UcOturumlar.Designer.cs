namespace OyunKafeOtomasyon.Controls
{
    partial class UcOturumlar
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
            this.pnl_kpi_oturum = new System.Windows.Forms.Panel();
            this.pnl_kpi_oturum_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_oturum_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_oturum_deger = new System.Windows.Forms.Label();
            this.pnl_kpi_ciro = new System.Windows.Forms.Panel();
            this.pnl_kpi_ciro_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_ciro_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_ciro_deger = new System.Windows.Forms.Label();
            this.pnl_kpi_saat = new System.Windows.Forms.Panel();
            this.pnl_kpi_saat_bar = new System.Windows.Forms.Panel();
            this.lbl_kpi_saat_baslik = new System.Windows.Forms.Label();
            this.lbl_kpi_saat_deger = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.pnl_grid_wrapper = new System.Windows.Forms.Panel();
            this.pnl_grid_card = new System.Windows.Forms.Panel();
            this.dgv_oturumlar = new System.Windows.Forms.DataGridView();
            this.pnl_grid_header = new System.Windows.Forms.Panel();
            this.lbl_liste_baslik = new System.Windows.Forms.Label();
            this.lbl_kayit_sayisi = new System.Windows.Forms.Label();
            this.lbl_arama = new System.Windows.Forms.Label();
            this.txt_arama = new System.Windows.Forms.TextBox();
            this.pnl_form_card = new System.Windows.Forms.Panel();
            this.pnl_form_accent = new System.Windows.Forms.Panel();
            this.lbl_form_baslik = new System.Windows.Forms.Label();
            this.lbl_secili_bilgi = new System.Windows.Forms.Label();
            this.lbl_musteri = new System.Windows.Forms.Label();
            this.cmb_musteri = new System.Windows.Forms.ComboBox();
            this.lbl_masa = new System.Windows.Forms.Label();
            this.cmb_masa = new System.Windows.Forms.ComboBox();
            this.lbl_urun = new System.Windows.Forms.Label();
            this.cmb_urun = new System.Windows.Forms.ComboBox();
            this.lbl_sure = new System.Windows.Forms.Label();
            this.nud_sure = new System.Windows.Forms.NumericUpDown();
            this.lbl_adet = new System.Windows.Forms.Label();
            this.nud_adet = new System.Windows.Forms.NumericUpDown();
            this.pnl_tutar_box = new System.Windows.Forms.Panel();
            this.lbl_tutar_baslik = new System.Windows.Forms.Label();
            this.lbl_tahmini_tutar = new System.Windows.Forms.Label();
            this.btn_ekle = new System.Windows.Forms.Button();
            this.btn_guncelle = new System.Windows.Forms.Button();
            this.btn_temizle = new System.Windows.Forms.Button();
            this.btn_yenile = new System.Windows.Forms.Button();
            this.btn_sil = new System.Windows.Forms.Button();

            this.pnl_kpi.SuspendLayout();
            this.flp_kpi.SuspendLayout();
            this.pnl_kpi_oturum.SuspendLayout();
            this.pnl_kpi_ciro.SuspendLayout();
            this.pnl_kpi_saat.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.pnl_grid_wrapper.SuspendLayout();
            this.pnl_grid_card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_oturumlar)).BeginInit();
            this.pnl_grid_header.SuspendLayout();
            this.pnl_form_card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_sure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_adet)).BeginInit();
            this.pnl_tutar_box.SuspendLayout();
            this.SuspendLayout();

            // pnl_kpi
            this.pnl_kpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_kpi.Height = 96;
            this.pnl_kpi.Padding = new System.Windows.Forms.Padding(20, 14, 20, 6);
            this.pnl_kpi.Controls.Add(this.flp_kpi);

            this.flp_kpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flp_kpi.WrapContents = false;
            this.flp_kpi.Controls.Add(this.pnl_kpi_oturum);
            this.flp_kpi.Controls.Add(this.pnl_kpi_ciro);
            this.flp_kpi.Controls.Add(this.pnl_kpi_saat);

            // KPI 1
            this.pnl_kpi_oturum.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_oturum.Size = new System.Drawing.Size(210, 72);
            this.pnl_kpi_oturum.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnl_kpi_oturum.Controls.Add(this.lbl_kpi_oturum_deger);
            this.pnl_kpi_oturum.Controls.Add(this.lbl_kpi_oturum_baslik);
            this.pnl_kpi_oturum.Controls.Add(this.pnl_kpi_oturum_bar);

            this.pnl_kpi_oturum_bar.BackColor = System.Drawing.Color.FromArgb(108, 92, 231);
            this.pnl_kpi_oturum_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_oturum_bar.Width = 5;

            this.lbl_kpi_oturum_baslik.AutoSize = true;
            this.lbl_kpi_oturum_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_oturum_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_oturum_baslik.Location = new System.Drawing.Point(18, 12);
            this.lbl_kpi_oturum_baslik.Text = "TOPLAM OTURUM";

            this.lbl_kpi_oturum_deger.AutoSize = true;
            this.lbl_kpi_oturum_deger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_oturum_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_oturum_deger.Location = new System.Drawing.Point(18, 32);
            this.lbl_kpi_oturum_deger.Text = "0";

            // KPI 2
            this.pnl_kpi_ciro.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_ciro.Size = new System.Drawing.Size(250, 72);
            this.pnl_kpi_ciro.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnl_kpi_ciro.Controls.Add(this.lbl_kpi_ciro_deger);
            this.pnl_kpi_ciro.Controls.Add(this.lbl_kpi_ciro_baslik);
            this.pnl_kpi_ciro.Controls.Add(this.pnl_kpi_ciro_bar);

            this.pnl_kpi_ciro_bar.BackColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.pnl_kpi_ciro_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_ciro_bar.Width = 5;

            this.lbl_kpi_ciro_baslik.AutoSize = true;
            this.lbl_kpi_ciro_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_ciro_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_ciro_baslik.Location = new System.Drawing.Point(18, 12);
            this.lbl_kpi_ciro_baslik.Text = "TOPLAM CİRO";

            this.lbl_kpi_ciro_deger.AutoSize = true;
            this.lbl_kpi_ciro_deger.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_ciro_deger.ForeColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.lbl_kpi_ciro_deger.Location = new System.Drawing.Point(18, 33);
            this.lbl_kpi_ciro_deger.Text = "0,00 TL";

            // KPI 3
            this.pnl_kpi_saat.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_kpi_saat.Size = new System.Drawing.Size(220, 72);
            this.pnl_kpi_saat.Margin = new System.Windows.Forms.Padding(0);
            this.pnl_kpi_saat.Controls.Add(this.lbl_kpi_saat_deger);
            this.pnl_kpi_saat.Controls.Add(this.lbl_kpi_saat_baslik);
            this.pnl_kpi_saat.Controls.Add(this.pnl_kpi_saat_bar);

            this.pnl_kpi_saat_bar.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnl_kpi_saat_bar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_kpi_saat_bar.Width = 5;

            this.lbl_kpi_saat_baslik.AutoSize = true;
            this.lbl_kpi_saat_baslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_saat_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_kpi_saat_baslik.Location = new System.Drawing.Point(18, 12);
            this.lbl_kpi_saat_baslik.Text = "TOPLAM OYUN SAATİ";

            this.lbl_kpi_saat_deger.AutoSize = true;
            this.lbl_kpi_saat_deger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lbl_kpi_saat_deger.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_kpi_saat_deger.Location = new System.Drawing.Point(18, 32);
            this.lbl_kpi_saat_deger.Text = "0 Saat";

            // pnl_body
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Padding = new System.Windows.Forms.Padding(20, 10, 20, 20);
            this.pnl_body.Controls.Add(this.pnl_grid_wrapper);
            this.pnl_body.Controls.Add(this.pnl_form_card);

            // pnl_form_card
            this.pnl_form_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_form_card.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_form_card.Width = 345;
            this.pnl_form_card.Controls.Add(this.btn_sil);
            this.pnl_form_card.Controls.Add(this.btn_yenile);
            this.pnl_form_card.Controls.Add(this.btn_temizle);
            this.pnl_form_card.Controls.Add(this.btn_guncelle);
            this.pnl_form_card.Controls.Add(this.btn_ekle);
            this.pnl_form_card.Controls.Add(this.pnl_tutar_box);
            this.pnl_form_card.Controls.Add(this.nud_adet);
            this.pnl_form_card.Controls.Add(this.lbl_adet);
            this.pnl_form_card.Controls.Add(this.nud_sure);
            this.pnl_form_card.Controls.Add(this.lbl_sure);
            this.pnl_form_card.Controls.Add(this.cmb_urun);
            this.pnl_form_card.Controls.Add(this.lbl_urun);
            this.pnl_form_card.Controls.Add(this.cmb_masa);
            this.pnl_form_card.Controls.Add(this.lbl_masa);
            this.pnl_form_card.Controls.Add(this.cmb_musteri);
            this.pnl_form_card.Controls.Add(this.lbl_musteri);
            this.pnl_form_card.Controls.Add(this.lbl_secili_bilgi);
            this.pnl_form_card.Controls.Add(this.lbl_form_baslik);
            this.pnl_form_card.Controls.Add(this.pnl_form_accent);

            this.pnl_form_accent.BackColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.pnl_form_accent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_form_accent.Height = 4;

            this.lbl_form_baslik.AutoSize = true;
            this.lbl_form_baslik.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lbl_form_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_form_baslik.Location = new System.Drawing.Point(20, 16);
            this.lbl_form_baslik.Text = "Oturum & Satış Kaydı";

            this.lbl_secili_bilgi.AutoSize = true;
            this.lbl_secili_bilgi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_secili_bilgi.ForeColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.lbl_secili_bilgi.Location = new System.Drawing.Point(21, 41);
            this.lbl_secili_bilgi.Text = "● Yeni Oturum Modu";

            this.lbl_musteri.AutoSize = true;
            this.lbl_musteri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_musteri.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_musteri.Location = new System.Drawing.Point(20, 68);
            this.lbl_musteri.Text = "Müşteri";

            this.cmb_musteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_musteri.Location = new System.Drawing.Point(20, 89);
            this.cmb_musteri.Name = "cmb_musteri";
            this.cmb_musteri.Size = new System.Drawing.Size(305, 28);
            this.cmb_musteri.TabIndex = 0;

            this.lbl_masa.AutoSize = true;
            this.lbl_masa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_masa.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_masa.Location = new System.Drawing.Point(20, 124);
            this.lbl_masa.Text = "Masa & Oyun Türü";

            this.cmb_masa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_masa.Location = new System.Drawing.Point(20, 145);
            this.cmb_masa.Name = "cmb_masa";
            this.cmb_masa.Size = new System.Drawing.Size(305, 28);
            this.cmb_masa.TabIndex = 1;
            this.cmb_masa.SelectedIndexChanged += new System.EventHandler(this.HesaplamaDegisti);

            this.lbl_urun.AutoSize = true;
            this.lbl_urun.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_urun.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_urun.Location = new System.Drawing.Point(20, 180);
            this.lbl_urun.Text = "Kafe Ürünü (Stok Trigger Aktif)";

            this.cmb_urun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_urun.Location = new System.Drawing.Point(20, 201);
            this.cmb_urun.Name = "cmb_urun";
            this.cmb_urun.Size = new System.Drawing.Size(305, 28);
            this.cmb_urun.TabIndex = 2;
            this.cmb_urun.SelectedIndexChanged += new System.EventHandler(this.HesaplamaDegisti);

            this.lbl_sure.AutoSize = true;
            this.lbl_sure.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_sure.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_sure.Location = new System.Drawing.Point(20, 236);
            this.lbl_sure.Text = "Oyun Süresi (Saat)";

            this.nud_sure.Location = new System.Drawing.Point(20, 257);
            this.nud_sure.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
            this.nud_sure.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nud_sure.Name = "nud_sure";
            this.nud_sure.Size = new System.Drawing.Size(145, 28);
            this.nud_sure.TabIndex = 3;
            this.nud_sure.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.nud_sure.ValueChanged += new System.EventHandler(this.HesaplamaDegisti);

            this.lbl_adet.AutoSize = true;
            this.lbl_adet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_adet.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_adet.Location = new System.Drawing.Point(180, 236);
            this.lbl_adet.Text = "Ürün Adedi";

            this.nud_adet.Location = new System.Drawing.Point(180, 257);
            this.nud_adet.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nud_adet.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nud_adet.Name = "nud_adet";
            this.nud_adet.Size = new System.Drawing.Size(145, 28);
            this.nud_adet.TabIndex = 4;
            this.nud_adet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nud_adet.ValueChanged += new System.EventHandler(this.HesaplamaDegisti);

            // Tahmini Tutar Kutusu
            this.pnl_tutar_box.BackColor = System.Drawing.Color.FromArgb(20, 38, 46);
            this.pnl_tutar_box.Location = new System.Drawing.Point(20, 296);
            this.pnl_tutar_box.Size = new System.Drawing.Size(305, 52);
            this.pnl_tutar_box.Controls.Add(this.lbl_tahmini_tutar);
            this.pnl_tutar_box.Controls.Add(this.lbl_tutar_baslik);

            this.lbl_tutar_baslik.AutoSize = true;
            this.lbl_tutar_baslik.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lbl_tutar_baslik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_tutar_baslik.Location = new System.Drawing.Point(12, 6);
            this.lbl_tutar_baslik.Text = "TAHMİNİ TOPLAM TUTAR (SP OTOMATİK HESAPLAR)";

            this.lbl_tahmini_tutar.AutoSize = true;
            this.lbl_tahmini_tutar.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_tahmini_tutar.ForeColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.lbl_tahmini_tutar.Location = new System.Drawing.Point(12, 22);
            this.lbl_tahmini_tutar.Text = "0,00 TL";

            // Buttons
            this.btn_ekle.Location = new System.Drawing.Point(20, 360);
            this.btn_ekle.Name = "btn_ekle";
            this.btn_ekle.Size = new System.Drawing.Size(148, 36);
            this.btn_ekle.TabIndex = 5;
            this.btn_ekle.Text = "OTURUM KAYDET";
            this.btn_ekle.Click += new System.EventHandler(this.btn_ekle_Click);

            this.btn_guncelle.Location = new System.Drawing.Point(177, 360);
            this.btn_guncelle.Name = "btn_guncelle";
            this.btn_guncelle.Size = new System.Drawing.Size(148, 36);
            this.btn_guncelle.TabIndex = 6;
            this.btn_guncelle.Text = "GÜNCELLE";
            this.btn_guncelle.Click += new System.EventHandler(this.btn_guncelle_Click);

            this.btn_temizle.Location = new System.Drawing.Point(20, 404);
            this.btn_temizle.Name = "btn_temizle";
            this.btn_temizle.Size = new System.Drawing.Size(148, 34);
            this.btn_temizle.TabIndex = 7;
            this.btn_temizle.Text = "TEMİZLE";
            this.btn_temizle.Click += new System.EventHandler(this.btn_temizle_Click);

            this.btn_yenile.Location = new System.Drawing.Point(177, 404);
            this.btn_yenile.Name = "btn_yenile";
            this.btn_yenile.Size = new System.Drawing.Size(148, 34);
            this.btn_yenile.TabIndex = 8;
            this.btn_yenile.Text = "LİSTEYİ YENİLE";
            this.btn_yenile.Click += new System.EventHandler(this.btn_yenile_Click);

            this.btn_sil.Location = new System.Drawing.Point(20, 446);
            this.btn_sil.Name = "btn_sil";
            this.btn_sil.Size = new System.Drawing.Size(305, 36);
            this.btn_sil.TabIndex = 9;
            this.btn_sil.Text = "SEÇİLİ OTURUMU SİL (STOK İADELİ)";
            this.btn_sil.Click += new System.EventHandler(this.btn_sil_Click);

            // pnl_grid_wrapper
            this.pnl_grid_wrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_grid_wrapper.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.pnl_grid_wrapper.Controls.Add(this.pnl_grid_card);

            // pnl_grid_card
            this.pnl_grid_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_grid_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_grid_card.Padding = new System.Windows.Forms.Padding(16);
            this.pnl_grid_card.Controls.Add(this.dgv_oturumlar);
            this.pnl_grid_card.Controls.Add(this.pnl_grid_header);

            // pnl_grid_header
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
            this.lbl_liste_baslik.Text = "Oturum & Satış Geçmişi";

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
            this.txt_arama.Size = new System.Drawing.Size(210, 28);
            this.txt_arama.TabIndex = 10;
            this.txt_arama.TextChanged += new System.EventHandler(this.txt_arama_TextChanged);

            // dgv_oturumlar
            this.dgv_oturumlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_oturumlar.Name = "dgv_oturumlar";
            this.dgv_oturumlar.TabIndex = 11;
            this.dgv_oturumlar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_oturumlar_CellClick);

            // UcOturumlar
            this.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_kpi);
            this.Name = "UcOturumlar";
            this.Size = new System.Drawing.Size(960, 620);
            this.Load += new System.EventHandler(this.UcOturumlar_Load);

            this.pnl_kpi.ResumeLayout(false);
            this.flp_kpi.ResumeLayout(false);
            this.pnl_kpi_oturum.ResumeLayout(false);
            this.pnl_kpi_oturum.PerformLayout();
            this.pnl_kpi_ciro.ResumeLayout(false);
            this.pnl_kpi_ciro.PerformLayout();
            this.pnl_kpi_saat.ResumeLayout(false);
            this.pnl_kpi_saat.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_grid_wrapper.ResumeLayout(false);
            this.pnl_grid_card.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_oturumlar)).EndInit();
            this.pnl_grid_header.ResumeLayout(false);
            this.pnl_grid_header.PerformLayout();
            this.pnl_form_card.ResumeLayout(false);
            this.pnl_form_card.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_sure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_adet)).EndInit();
            this.pnl_tutar_box.ResumeLayout(false);
            this.pnl_tutar_box.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnl_kpi;
        private System.Windows.Forms.FlowLayoutPanel flp_kpi;
        private System.Windows.Forms.Panel pnl_kpi_oturum;
        private System.Windows.Forms.Panel pnl_kpi_oturum_bar;
        private System.Windows.Forms.Label lbl_kpi_oturum_baslik;
        private System.Windows.Forms.Label lbl_kpi_oturum_deger;
        private System.Windows.Forms.Panel pnl_kpi_ciro;
        private System.Windows.Forms.Panel pnl_kpi_ciro_bar;
        private System.Windows.Forms.Label lbl_kpi_ciro_baslik;
        private System.Windows.Forms.Label lbl_kpi_ciro_deger;
        private System.Windows.Forms.Panel pnl_kpi_saat;
        private System.Windows.Forms.Panel pnl_kpi_saat_bar;
        private System.Windows.Forms.Label lbl_kpi_saat_baslik;
        private System.Windows.Forms.Label lbl_kpi_saat_deger;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Panel pnl_form_card;
        private System.Windows.Forms.Panel pnl_form_accent;
        private System.Windows.Forms.Label lbl_form_baslik;
        private System.Windows.Forms.Label lbl_secili_bilgi;
        private System.Windows.Forms.Label lbl_musteri;
        private System.Windows.Forms.ComboBox cmb_musteri;
        private System.Windows.Forms.Label lbl_masa;
        private System.Windows.Forms.ComboBox cmb_masa;
        private System.Windows.Forms.Label lbl_urun;
        private System.Windows.Forms.ComboBox cmb_urun;
        private System.Windows.Forms.Label lbl_sure;
        private System.Windows.Forms.NumericUpDown nud_sure;
        private System.Windows.Forms.Label lbl_adet;
        private System.Windows.Forms.NumericUpDown nud_adet;
        private System.Windows.Forms.Panel pnl_tutar_box;
        private System.Windows.Forms.Label lbl_tutar_baslik;
        private System.Windows.Forms.Label lbl_tahmini_tutar;
        private System.Windows.Forms.Button btn_ekle;
        private System.Windows.Forms.Button btn_guncelle;
        private System.Windows.Forms.Button btn_temizle;
        private System.Windows.Forms.Button btn_yenile;
        private System.Windows.Forms.Button btn_sil;
        private System.Windows.Forms.Panel pnl_grid_wrapper;
        private System.Windows.Forms.Panel pnl_grid_card;
        private System.Windows.Forms.Panel pnl_grid_header;
        private System.Windows.Forms.Label lbl_liste_baslik;
        private System.Windows.Forms.Label lbl_kayit_sayisi;
        private System.Windows.Forms.Label lbl_arama;
        private System.Windows.Forms.TextBox txt_arama;
        private System.Windows.Forms.DataGridView dgv_oturumlar;
    }
}
