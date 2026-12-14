using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Windows.Forms;

namespace OyunKafeOtomasyon
{
    public partial class Form1 : Form
    {
        private string connectionString;

        public Form1()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["OyunKafeConnectionString"].ConnectionString;
        }

        private void btn_baglan_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    if (baglanti.State == ConnectionState.Open)
                    {
                        MessageBox.Show("Oyun Kafe Veritabanı Bağlantısı Başarılı! 1 saniye sonra yönlendiriliyorsunuz.",
                            "Bağlantı AÇIK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                Thread.Sleep(1000);
                Form_AnaMenu anaMenu = new Form_AnaMenu();
                this.Hide();
                anaMenu.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı Hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}