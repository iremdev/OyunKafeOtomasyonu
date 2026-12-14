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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_musteriler = new System.Windows.Forms.TabPage();
            this.lbl_m_ad = new System.Windows.Forms.Label();
            this.lbl_m_soyad = new System.Windows.Forms.Label();
            this.lbl_m_tel = new System.Windows.Forms.Label();
            this.lbl_m_uyelik = new System.Windows.Forms.Label();
            this.txt_m_ad = new System.Windows.Forms.TextBox();
            this.txt_m_soyad = new System.Windows.Forms.TextBox();
            this.msk_m_tel = new System.Windows.Forms.MaskedTextBox();
            this.cmb_m_uyelik = new System.Windows.Forms.ComboBox();
            this.btn_m_ekle = new System.Windows.Forms.Button();
            this.btn_m_listele = new System.Windows.Forms.Button();
            this.btn_m_guncelle_baslat = new System.Windows.Forms.Button();
            this.btn_m_guncelle = new System.Windows.Forms.Button();
            this.btn_m_sil = new System.Windows.Forms.Button();
            this.dgv_musteriler = new System.Windows.Forms.DataGridView();

            this.tabControl1.SuspendLayout();
            this.tab_musteriler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_musteriler)).BeginInit();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tab_musteriler);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(960, 540);

            // tab_musteriler
            this.tab_musteriler.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tab_musteriler.Controls.Add(this.dgv_musteriler);
            this.tab_musteriler.Controls.Add(this.btn_m_sil);
            this.tab_musteriler.Controls.Add(this.btn_m_guncelle);
            this.tab_musteriler.Controls.Add(this.btn_m_guncelle_baslat);
            this.tab_musteriler.Controls.Add(this.btn_m_listele);
            this.tab_musteriler.Controls.Add(this.btn_m_ekle);
            this.tab_musteriler.Controls.Add(this.cmb_m_uyelik);
            this.tab_musteriler.Controls.Add(this.msk_m_tel);
            this.tab_musteriler.Controls.Add(this.txt_m_soyad);
            this.tab_musteriler.Controls.Add(this.txt_m_ad);
            this.tab_musteriler.Controls.Add(this.lbl_m_uyelik);
            this.tab_musteriler.Controls.Add(this.lbl_m_tel);
            this.tab_musteriler.Controls.Add(this.lbl_m_soyad);
            this.tab_musteriler.Controls.Add(this.lbl_m_ad);
            this.tab_musteriler.Location = new System.Drawing.Point(4, 25);
            this.tab_musteriler.Name = "tab_musteriler";
            this.tab_musteriler.Size = new System.Drawing.Size(952, 511);
            this.tab_musteriler.Text = "Müşteri Yönetimi";

            // Labels
            this.lbl_m_ad.AutoSize = true;
            this.lbl_m_ad.Location = new System.Drawing.Point(25, 30);
            this.lbl_m_ad.Text = "Müşteri Adı:";

            this.lbl_m_soyad.AutoSize = true;
            this.lbl_m_soyad.Location = new System.Drawing.Point(25, 70);
            this.lbl_m_soyad.Text = "Müşteri Soyadı:";

            this.lbl_m_tel.AutoSize = true;
            this.lbl_m_tel.Location = new System.Drawing.Point(25, 110);
            this.lbl_m_tel.Text = "Telefon:";

            this.lbl_m_uyelik.AutoSize = true;
            this.lbl_m_uyelik.Location = new System.Drawing.Point(25, 150);
            this.lbl_m_uyelik.Text = "Üyelik Tipi:";

            // Inputs
            this.txt_m_ad.Location = new System.Drawing.Point(140, 27);
            this.txt_m_ad.Size = new System.Drawing.Size(180, 24);

            this.txt_m_soyad.Location = new System.Drawing.Point(140, 67);
            this.txt_m_soyad.Size = new System.Drawing.Size(180, 24);

            this.msk_m_tel.Location = new System.Drawing.Point(140, 107);
            this.msk_m_tel.Mask = "(999) 999 99 99";
            this.msk_m_tel.Size = new System.Drawing.Size(180, 24);

            this.cmb_m_uyelik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_m_uyelik.Items.AddRange(new object[] { "Standart", "VIP" });
            this.cmb_m_uyelik.Location = new System.Drawing.Point(140, 147);
            this.cmb_m_uyelik.Size = new System.Drawing.Size(180, 24);

            // Buttons
            this.btn_m_ekle.Location = new System.Drawing.Point(25, 200);
            this.btn_m_ekle.Size = new System.Drawing.Size(140, 35);
            this.btn_m_ekle.Text = "KAYDET";
            this.btn_m_ekle.Click += new System.EventHandler(this.btn_m_ekle_Click);

            this.btn_m_listele.Location = new System.Drawing.Point(180, 200);
            this.btn_m_listele.Size = new System.Drawing.Size(140, 35);
            this.btn_m_listele.Text = "LİSTELE";
            this.btn_m_listele.Click += new System.EventHandler(this.btn_m_listele_Click);

            this.btn_m_guncelle_baslat.Location = new System.Drawing.Point(25, 245);
            this.btn_m_guncelle_baslat.Size = new System.Drawing.Size(140, 35);
            this.btn_m_guncelle_baslat.Text = "Güncelleme Başlat";
            this.btn_m_guncelle_baslat.Click += new System.EventHandler(this.btn_m_guncelle_baslat_Click);

            this.btn_m_guncelle.Location = new System.Drawing.Point(180, 245);
            this.btn_m_guncelle.Size = new System.Drawing.Size(140, 35);
            this.btn_m_guncelle.Text = "GÜNCELLE";
            this.btn_m_guncelle.Click += new System.EventHandler(this.btn_m_guncelle_Click);

            this.btn_m_sil.Location = new System.Drawing.Point(25, 290);
            this.btn_m_sil.Size = new System.Drawing.Size(295, 35);
            this.btn_m_sil.Text = "SEÇİLİ MÜŞTERİYİ SİL";
            this.btn_m_sil.Click += new System.EventHandler(this.btn_m_sil_Click);

            // DataGridView
            this.dgv_musteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_musteriler.BackgroundColor = System.Drawing.Color.White;
            this.dgv_musteriler.Location = new System.Drawing.Point(345, 27);
            this.dgv_musteriler.ReadOnly = true;
            this.dgv_musteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_musteriler.Size = new System.Drawing.Size(585, 450);

            // Form_AnaMenu
            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form_AnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oyun Kafe Otomasyonu - Yönetim Paneli";
            this.Load += new System.EventHandler(this.Form_AnaMenu_Load);

            this.tabControl1.ResumeLayout(false);
            this.tab_musteriler.ResumeLayout(false);
            this.tab_musteriler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_musteriler)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_musteriler;
        private System.Windows.Forms.Label lbl_m_ad;
        private System.Windows.Forms.Label lbl_m_soyad;
        private System.Windows.Forms.Label lbl_m_tel;
        private System.Windows.Forms.Label lbl_m_uyelik;
        private System.Windows.Forms.TextBox txt_m_ad;
        private System.Windows.Forms.TextBox txt_m_soyad;
        private System.Windows.Forms.MaskedTextBox msk_m_tel;
        private System.Windows.Forms.ComboBox cmb_m_uyelik;
        private System.Windows.Forms.Button btn_m_ekle;
        private System.Windows.Forms.Button btn_m_listele;
        private System.Windows.Forms.Button btn_m_guncelle_baslat;
        private System.Windows.Forms.Button btn_m_guncelle;
        private System.Windows.Forms.Button btn_m_sil;
        private System.Windows.Forms.DataGridView dgv_musteriler;
    }
}