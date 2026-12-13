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
            this.lbl_baslik = new System.Windows.Forms.Label();
            this.btn_baglan = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lbl_baslik
            this.lbl_baslik.AutoSize = true;
            this.lbl_baslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_baslik.Location = new System.Drawing.Point(165, 110);
            this.lbl_baslik.Name = "lbl_baslik";
            this.lbl_baslik.Size = new System.Drawing.Size(340, 21);
            this.lbl_baslik.Text = "OYUN KAFE OTOMASYON SİSTEMİNE HOŞ GELDİNİZ";

            // btn_baglan
            this.btn_baglan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_baglan.Location = new System.Drawing.Point(250, 165);
            this.btn_baglan.Name = "btn_baglan";
            this.btn_baglan.Size = new System.Drawing.Size(170, 45);
            this.btn_baglan.Text = "SİSTEME BAĞLAN";
            this.btn_baglan.UseVisualStyleBackColor = true;
            this.btn_baglan.Click += new System.EventHandler(this.btn_baglan_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(680, 340);
            this.Controls.Add(this.btn_baglan);
            this.Controls.Add(this.lbl_baslik);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oyun Kafe Otomasyonu - Giriş";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lbl_baslik;
        private System.Windows.Forms.Button btn_baglan;
    }
}