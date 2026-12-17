using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ThemeHelper.StyleButton(btn_baglan, ButtonVariant.Primary);
            btn_baglan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        }

        private async void btn_baglan_Click(object sender, EventArgs e)
        {
            btn_baglan.Enabled = false;
            btn_baglan.Text = "BAĞLANILIYOR...";
            lbl_durum.ForeColor = ThemeHelper.TextSecondary;
            lbl_durum.Text = "● OyunKafeDB sunucusuna bağlanılıyor...";

            string hataMesaji = string.Empty;
            bool baglandi = await Task.Run(() => DbHelper.TestConnection(out hataMesaji));

            if (!baglandi)
            {
                lbl_durum.ForeColor = ThemeHelper.AccentDanger;
                lbl_durum.Text = "✖ Bağlantı başarısız. Lütfen SQL Server durumunu kontrol edin.";
                MessageBox.Show("Bağlantı Hatası:\n" + hataMesaji, "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btn_baglan.Enabled = true;
                btn_baglan.Text = "TEKRAR DENE";
                return;
            }

            lbl_durum.ForeColor = ThemeHelper.AccentMint;
            lbl_durum.Text = "✔ OyunKafeDB bağlantısı başarılı! Yönetim paneline yönlendiriliyorsunuz...";

            await Task.Delay(500);

            using (Form_AnaMenu anaMenu = new Form_AnaMenu())
            {
                this.Hide();
                anaMenu.ShowDialog();
            }

            this.Close();
        }
    }
}
