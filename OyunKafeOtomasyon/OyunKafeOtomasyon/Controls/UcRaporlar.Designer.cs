namespace OyunKafeOtomasyon.Controls
{
    partial class UcRaporlar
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
            this.pnl_body = new System.Windows.Forms.Panel();
            this.pnl_sonuc_wrapper = new System.Windows.Forms.Panel();
            this.pnl_sonuc_card = new System.Windows.Forms.Panel();
            this.dgv_rapor = new System.Windows.Forms.DataGridView();
            this.tlp_grafikler = new System.Windows.Forms.TableLayoutPanel();
            this.pnl_grafik_oyun = new System.Windows.Forms.Panel();
            this.pnl_grafik_urun = new System.Windows.Forms.Panel();
            this.pnl_sonuc_header = new System.Windows.Forms.Panel();
            this.lbl_rapor_baslik = new System.Windows.Forms.Label();
            this.lbl_rapor_sp = new System.Windows.Forms.Label();
            this.lbl_satir_sayisi = new System.Windows.Forms.Label();
            this.btn_grafik_goster = new System.Windows.Forms.Button();
            this.pnl_menu_card = new System.Windows.Forms.Panel();
            this.pnl_menu_accent = new System.Windows.Forms.Panel();
            this.lbl_menu_baslik = new System.Windows.Forms.Label();
            this.lbl_menu_alt = new System.Windows.Forms.Label();
            this.btn_r_en_pahali = new System.Windows.Forms.Button();
            this.btn_r_en_cok_urun_musteri = new System.Windows.Forms.Button();
            this.btn_r_en_cok_oyun = new System.Windows.Forms.Button();
            this.btn_r_en_yuksek_harcama = new System.Windows.Forms.Button();
            this.btn_r_en_cok_satilan = new System.Windows.Forms.Button();
            this.btn_r_kritik_stok = new System.Windows.Forms.Button();
            this.btn_r_uyelik_analiz = new System.Windows.Forms.Button();
            this.btn_r_kategori_analiz = new System.Windows.Forms.Button();
            this.lbl_esik = new System.Windows.Forms.Label();
            this.nud_kritik_esik = new System.Windows.Forms.NumericUpDown();
            this.btn_yenile = new System.Windows.Forms.Button();

            this.pnl_body.SuspendLayout();
            this.pnl_sonuc_wrapper.SuspendLayout();
            this.pnl_sonuc_card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_rapor)).BeginInit();
            this.tlp_grafikler.SuspendLayout();
            this.pnl_sonuc_header.SuspendLayout();
            this.pnl_menu_card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_kritik_esik)).BeginInit();
            this.SuspendLayout();

            // pnl_body
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Padding = new System.Windows.Forms.Padding(20);
            this.pnl_body.Controls.Add(this.pnl_sonuc_wrapper);
            this.pnl_body.Controls.Add(this.pnl_menu_card);

            // pnl_menu_card (Sol Rapor Secici)
            this.pnl_menu_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_menu_card.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_menu_card.Width = 315;
            this.pnl_menu_card.Controls.Add(this.btn_yenile);
            this.pnl_menu_card.Controls.Add(this.nud_kritik_esik);
            this.pnl_menu_card.Controls.Add(this.lbl_esik);
            this.pnl_menu_card.Controls.Add(this.btn_r_kategori_analiz);
            this.pnl_menu_card.Controls.Add(this.btn_r_uyelik_analiz);
            this.pnl_menu_card.Controls.Add(this.btn_r_kritik_stok);
            this.pnl_menu_card.Controls.Add(this.btn_r_en_cok_satilan);
            this.pnl_menu_card.Controls.Add(this.btn_r_en_yuksek_harcama);
            this.pnl_menu_card.Controls.Add(this.btn_r_en_cok_oyun);
            this.pnl_menu_card.Controls.Add(this.btn_r_en_cok_urun_musteri);
            this.pnl_menu_card.Controls.Add(this.btn_r_en_pahali);
            this.pnl_menu_card.Controls.Add(this.lbl_menu_alt);
            this.pnl_menu_card.Controls.Add(this.lbl_menu_baslik);
            this.pnl_menu_card.Controls.Add(this.pnl_menu_accent);

            this.pnl_menu_accent.BackColor = System.Drawing.Color.FromArgb(108, 92, 231);
            this.pnl_menu_accent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_menu_accent.Height = 4;

            this.lbl_menu_baslik.AutoSize = true;
            this.lbl_menu_baslik.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lbl_menu_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_menu_baslik.Location = new System.Drawing.Point(18, 16);
            this.lbl_menu_baslik.Text = "Özel Analiz Sorguları";

            this.lbl_menu_alt.AutoSize = true;
            this.lbl_menu_alt.Font = new System.Drawing.Font("Segoe UI", 8.3F, System.Drawing.FontStyle.Regular);
            this.lbl_menu_alt.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_menu_alt.Location = new System.Drawing.Point(19, 42);
            this.lbl_menu_alt.Text = "Rapor seçin (Stored Procedure ile çalışır)";

            // Report buttons
            this.btn_r_en_pahali.Location = new System.Drawing.Point(18, 72);
            this.btn_r_en_pahali.Size = new System.Drawing.Size(279, 36);
            this.btn_r_en_pahali.Text = "💎  En Pahalı Kafe Ürünü";
            this.btn_r_en_pahali.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_r_en_pahali.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btn_r_en_pahali.Click += new System.EventHandler(this.btn_r_en_pahali_Click);

            this.btn_r_en_cok_urun_musteri.Location = new System.Drawing.Point(18, 114);
            this.btn_r_en_cok_urun_musteri.Size = new System.Drawing.Size(279, 36);
            this.btn_r_en_cok_urun_musteri.Text = "🛒  En Çok Ürün Alan Müşteriler";
            this.btn_r_en_cok_urun_musteri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_r_en_cok_urun_musteri.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btn_r_en_cok_urun_musteri.Click += new System.EventHandler(this.btn_r_en_cok_urun_musteri_Click);

            this.btn_r_en_cok_oyun.Location = new System.Drawing.Point(18, 156);
            this.btn_r_en_cok_oyun.Size = new System.Drawing.Size(279, 36);
            this.btn_r_en_cok_oyun.Text = "🎮  En Çok Oynanan Oyun Türleri";
            this.btn_r_en_cok_oyun.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_r_en_cok_oyun.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btn_r_en_cok_oyun.Click += new System.EventHandler(this.btn_r_en_cok_oyun_Click);

            this.btn_r_en_yuksek_harcama.Location = new System.Drawing.Point(18, 198);
            this.btn_r_en_yuksek_harcama.Size = new System.Drawing.Size(279, 36);
            this.btn_r_en_yuksek_harcama.Text = "💰  En Yüksek Harcama Yapanlar";
            this.btn_r_en_yuksek_harcama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_r_en_yuksek_harcama.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btn_r_en_yuksek_harcama.Click += new System.EventHandler(this.btn_r_en_yuksek_harcama_Click);

            this.btn_r_en_cok_satilan.Location = new System.Drawing.Point(18, 240);
            this.btn_r_en_cok_satilan.Size = new System.Drawing.Size(279, 36);
            this.btn_r_en_cok_satilan.Text = "🔥  En Çok Satılan Kafe Ürünleri";
            this.btn_r_en_cok_satilan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_r_en_cok_satilan.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btn_r_en_cok_satilan.Click += new System.EventHandler(this.btn_r_en_cok_satilan_Click);

            this.btn_r_kritik_stok.Location = new System.Drawing.Point(18, 282);
            this.btn_r_kritik_stok.Size = new System.Drawing.Size(279, 36);
            this.btn_r_kritik_stok.Text = "⚠️  Kritik Stoklu Ürünler";
            this.btn_r_kritik_stok.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_r_kritik_stok.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btn_r_kritik_stok.Click += new System.EventHandler(this.btn_r_kritik_stok_Click);

            this.btn_r_uyelik_analiz.Location = new System.Drawing.Point(18, 324);
            this.btn_r_uyelik_analiz.Size = new System.Drawing.Size(279, 36);
            this.btn_r_uyelik_analiz.Text = "👑  Üyelik Tipi Gelir Analizi";
            this.btn_r_uyelik_analiz.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_r_uyelik_analiz.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btn_r_uyelik_analiz.Click += new System.EventHandler(this.btn_r_uyelik_analiz_Click);

            this.btn_r_kategori_analiz.Location = new System.Drawing.Point(18, 366);
            this.btn_r_kategori_analiz.Size = new System.Drawing.Size(279, 36);
            this.btn_r_kategori_analiz.Text = "📊  Kategori Bazlı Fiyat Analizi";
            this.btn_r_kategori_analiz.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_r_kategori_analiz.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btn_r_kategori_analiz.Click += new System.EventHandler(this.btn_r_kategori_analiz_Click);

            this.lbl_esik.AutoSize = true;
            this.lbl_esik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lbl_esik.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_esik.Location = new System.Drawing.Point(18, 420);
            this.lbl_esik.Text = "Kritik Stok Eşiği (@esik):";

            this.nud_kritik_esik.Location = new System.Drawing.Point(185, 416);
            this.nud_kritik_esik.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.nud_kritik_esik.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nud_kritik_esik.Size = new System.Drawing.Size(112, 28);
            this.nud_kritik_esik.Value = new decimal(new int[] { 30, 0, 0, 0 });

            this.btn_yenile.Location = new System.Drawing.Point(18, 456);
            this.btn_yenile.Size = new System.Drawing.Size(279, 38);
            this.btn_yenile.Text = "SEÇİLİ RAPORU YENİDEN ÇALIŞTIR";
            this.btn_yenile.Click += new System.EventHandler(this.btn_yenile_Click);

            // pnl_sonuc_wrapper
            this.pnl_sonuc_wrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_sonuc_wrapper.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.pnl_sonuc_wrapper.Controls.Add(this.pnl_sonuc_card);

            // pnl_sonuc_card
            this.pnl_sonuc_card.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_sonuc_card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_sonuc_card.Padding = new System.Windows.Forms.Padding(16);
            this.pnl_sonuc_card.Controls.Add(this.dgv_rapor);
            this.pnl_sonuc_card.Controls.Add(this.tlp_grafikler);
            this.pnl_sonuc_card.Controls.Add(this.pnl_sonuc_header);

            // tlp_grafikler (Yan Yana 2 GDI+ Cubuk Grafik)
            this.tlp_grafikler.ColumnCount = 2;
            this.tlp_grafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_grafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlp_grafikler.RowCount = 1;
            this.tlp_grafikler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlp_grafikler.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlp_grafikler.Height = 232;
            this.tlp_grafikler.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.tlp_grafikler.Controls.Add(this.pnl_grafik_oyun, 0, 0);
            this.tlp_grafikler.Controls.Add(this.pnl_grafik_urun, 1, 0);

            this.pnl_grafik_oyun.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_grafik_oyun.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_grafik_oyun.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnl_grafik_oyun.Name = "pnl_grafik_oyun";
            this.pnl_grafik_oyun.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_grafik_oyun_Paint);

            this.pnl_grafik_urun.BackColor = System.Drawing.Color.FromArgb(27, 34, 50);
            this.pnl_grafik_urun.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_grafik_urun.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnl_grafik_urun.Name = "pnl_grafik_urun";
            this.pnl_grafik_urun.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_grafik_urun_Paint);

            // pnl_sonuc_header
            this.pnl_sonuc_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_sonuc_header.Height = 64;
            this.pnl_sonuc_header.Controls.Add(this.btn_grafik_goster);
            this.pnl_sonuc_header.Controls.Add(this.lbl_satir_sayisi);
            this.pnl_sonuc_header.Controls.Add(this.lbl_rapor_sp);
            this.pnl_sonuc_header.Controls.Add(this.lbl_rapor_baslik);

            this.btn_grafik_goster.Location = new System.Drawing.Point(400, 10);
            this.btn_grafik_goster.Name = "btn_grafik_goster";
            this.btn_grafik_goster.Size = new System.Drawing.Size(145, 30);
            this.btn_grafik_goster.Text = "📊 Grafikleri Gizle";
            this.btn_grafik_goster.Click += new System.EventHandler(this.btn_grafik_goster_Click);

            this.lbl_rapor_baslik.AutoSize = true;
            this.lbl_rapor_baslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lbl_rapor_baslik.ForeColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.lbl_rapor_baslik.Location = new System.Drawing.Point(0, 4);
            this.lbl_rapor_baslik.Text = "Rapor Sonuçları";

            this.lbl_rapor_sp.AutoSize = true;
            this.lbl_rapor_sp.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_rapor_sp.ForeColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.lbl_rapor_sp.Location = new System.Drawing.Point(2, 34);
            this.lbl_rapor_sp.Text = "EXEC dbo.sp_Rapor_EnPahaliUrun";

            this.lbl_satir_sayisi.AutoSize = true;
            this.lbl_satir_sayisi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lbl_satir_sayisi.ForeColor = System.Drawing.Color.FromArgb(164, 176, 190);
            this.lbl_satir_sayisi.Location = new System.Drawing.Point(400, 12);
            this.lbl_satir_sayisi.Text = "0 sonuç";

            // dgv_rapor
            this.dgv_rapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_rapor.Name = "dgv_rapor";
            this.dgv_rapor.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgv_rapor_CellFormatting);

            // UcRaporlar
            this.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
            this.Controls.Add(this.pnl_body);
            this.Name = "UcRaporlar";
            this.Size = new System.Drawing.Size(960, 620);
            this.Load += new System.EventHandler(this.UcRaporlar_Load);

            this.pnl_body.ResumeLayout(false);
            this.pnl_sonuc_wrapper.ResumeLayout(false);
            this.pnl_sonuc_card.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_rapor)).EndInit();
            this.tlp_grafikler.ResumeLayout(false);
            this.pnl_sonuc_header.ResumeLayout(false);
            this.pnl_sonuc_header.PerformLayout();
            this.pnl_menu_card.ResumeLayout(false);
            this.pnl_menu_card.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_kritik_esik)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Panel pnl_menu_card;
        private System.Windows.Forms.Panel pnl_menu_accent;
        private System.Windows.Forms.Label lbl_menu_baslik;
        private System.Windows.Forms.Label lbl_menu_alt;
        private System.Windows.Forms.Button btn_r_en_pahali;
        private System.Windows.Forms.Button btn_r_en_cok_urun_musteri;
        private System.Windows.Forms.Button btn_r_en_cok_oyun;
        private System.Windows.Forms.Button btn_r_en_yuksek_harcama;
        private System.Windows.Forms.Button btn_r_en_cok_satilan;
        private System.Windows.Forms.Button btn_r_kritik_stok;
        private System.Windows.Forms.Button btn_r_uyelik_analiz;
        private System.Windows.Forms.Button btn_r_kategori_analiz;
        private System.Windows.Forms.Label lbl_esik;
        private System.Windows.Forms.NumericUpDown nud_kritik_esik;
        private System.Windows.Forms.Button btn_yenile;
        private System.Windows.Forms.Panel pnl_sonuc_wrapper;
        private System.Windows.Forms.Panel pnl_sonuc_card;
        private System.Windows.Forms.Panel pnl_sonuc_header;
        private System.Windows.Forms.Label lbl_rapor_baslik;
        private System.Windows.Forms.Label lbl_rapor_sp;
        private System.Windows.Forms.Label lbl_satir_sayisi;
        private System.Windows.Forms.Button btn_grafik_goster;
        private System.Windows.Forms.TableLayoutPanel tlp_grafikler;
        private System.Windows.Forms.Panel pnl_grafik_oyun;
        private System.Windows.Forms.Panel pnl_grafik_urun;
        private System.Windows.Forms.DataGridView dgv_rapor;
    }
}
