namespace OyunKafeOtomasyon
{
    partial class Form1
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
            this.pnl_card = new System.Windows.Forms.Panel();
            this.pnl_accent = new System.Windows.Forms.Panel();
            this.lbl_ikon = new System.Windows.Forms.Label();
            this.lbl_baslik = new System.Windows.Forms.Label();
            this.lbl_altbaslik = new System.Windows.Forms.Label();
            this.btn_baglan = new System.Windows.Forms.Button();
            this.lbl_durum = new System.Windows.Forms.Label();
            this.lbl_footer = new System.Windows.Forms.Label();
            this.pnl_card.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_card
            // 
            this.pnl_card.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(34)))), ((int)(((byte)(50)))));
            this.pnl_card.Controls.Add(this.lbl_durum);
            this.pnl_card.Controls.Add(this.btn_baglan);
            this.pnl_card.Controls.Add(this.lbl_altbaslik);
            this.pnl_card.Controls.Add(this.lbl_baslik);
            this.pnl_card.Controls.Add(this.lbl_ikon);
            this.pnl_card.Controls.Add(this.pnl_accent);
            this.pnl_card.Location = new System.Drawing.Point(85, 42);
            this.pnl_card.Name = "pnl_card";
            this.pnl_card.Size = new System.Drawing.Size(550, 290);
            this.pnl_card.TabIndex = 0;
            // 
            // pnl_accent
            // 
            this.pnl_accent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(184)))), ((int)(((byte)(148)))));
            this.pnl_accent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_accent.Location = new System.Drawing.Point(0, 0);
            this.pnl_accent.Name = "pnl_accent";
            this.pnl_accent.Size = new System.Drawing.Size(550, 5);
            this.pnl_accent.TabIndex = 0;
            // 
            // lbl_ikon
            // 
            this.lbl_ikon.Font = new System.Drawing.Font("Segoe UI Emoji", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ikon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(184)))), ((int)(((byte)(148)))));
            this.lbl_ikon.Location = new System.Drawing.Point(20, 26);
            this.lbl_ikon.Name = "lbl_ikon";
            this.lbl_ikon.Size = new System.Drawing.Size(510, 54);
            this.lbl_ikon.TabIndex = 1;
            this.lbl_ikon.Text = "🎮";
            this.lbl_ikon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_baslik
            // 
            this.lbl_baslik.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_baslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.lbl_baslik.Location = new System.Drawing.Point(20, 84);
            this.lbl_baslik.Name = "lbl_baslik";
            this.lbl_baslik.Size = new System.Drawing.Size(510, 36);
            this.lbl_baslik.TabIndex = 2;
            this.lbl_baslik.Text = "OYUN KAFE OTOMASYONU";
            this.lbl_baslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_altbaslik
            // 
            this.lbl_altbaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_altbaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(164)))), ((int)(((byte)(176)))), ((int)(((byte)(190)))));
            this.lbl_altbaslik.Location = new System.Drawing.Point(20, 122);
            this.lbl_altbaslik.Name = "lbl_altbaslik";
            this.lbl_altbaslik.Size = new System.Drawing.Size(510, 26);
            this.lbl_altbaslik.TabIndex = 3;
            this.lbl_altbaslik.Text = "Müşteri, Masa, Kafe ve Oturum Yönetim Paneli";
            this.lbl_altbaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_baglan
            // 
            this.btn_baglan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(184)))), ((int)(((byte)(148)))));
            this.btn_baglan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_baglan.FlatAppearance.BorderSize = 0;
            this.btn_baglan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(210)))), ((int)(((byte)(167)))));
            this.btn_baglan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_baglan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_baglan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(22)))), ((int)(((byte)(33)))));
            this.btn_baglan.Location = new System.Drawing.Point(165, 174);
            this.btn_baglan.Name = "btn_baglan";
            this.btn_baglan.Size = new System.Drawing.Size(220, 46);
            this.btn_baglan.TabIndex = 0;
            this.btn_baglan.Text = "SİSTEME BAĞLAN";
            this.btn_baglan.UseVisualStyleBackColor = false;
            this.btn_baglan.Click += new System.EventHandler(this.btn_baglan_Click);
            // 
            // lbl_durum
            // 
            this.lbl_durum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_durum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(164)))), ((int)(((byte)(176)))), ((int)(((byte)(190)))));
            this.lbl_durum.Location = new System.Drawing.Point(20, 236);
            this.lbl_durum.Name = "lbl_durum";
            this.lbl_durum.Size = new System.Drawing.Size(510, 28);
            this.lbl_durum.TabIndex = 4;
            this.lbl_durum.Text = "● OyunKafeDB veritabanı bağlantısı için butona tıklayın";
            this.lbl_durum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_footer
            // 
            this.lbl_footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lbl_footer.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_footer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(112)))), ((int)(((byte)(132)))));
            this.lbl_footer.Location = new System.Drawing.Point(0, 352);
            this.lbl_footer.Name = "lbl_footer";
            this.lbl_footer.Size = new System.Drawing.Size(720, 32);
            this.lbl_footer.TabIndex = 1;
            this.lbl_footer.Text = "VTYS Final Projesi • SQL Server & Stored Procedure Tabanlı Otomasyon";
            this.lbl_footer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AcceptButton = this.btn_baglan;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(22)))), ((int)(((byte)(33)))));
            this.ClientSize = new System.Drawing.Size(720, 384);
            this.Controls.Add(this.pnl_card);
            this.Controls.Add(this.lbl_footer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oyun Kafe Otomasyonu — Giriş";
            this.pnl_card.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnl_card;
        private System.Windows.Forms.Panel pnl_accent;
        private System.Windows.Forms.Label lbl_ikon;
        private System.Windows.Forms.Label lbl_baslik;
        private System.Windows.Forms.Label lbl_altbaslik;
        private System.Windows.Forms.Button btn_baglan;
        private System.Windows.Forms.Label lbl_durum;
        private System.Windows.Forms.Label lbl_footer;
    }
}
