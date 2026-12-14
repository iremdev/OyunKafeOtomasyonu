
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OyunKafeOtomasyon
{
    public partial class Form_AnaMenu : Form
    {
        private string connectionString;

        public Form_AnaMenu()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["OyunKafeConnectionString"].ConnectionString;
        }

        private void Form_AnaMenu_Load(object sender, EventArgs e)
        {
            MusterileriListele();
        }

        private void MusterileriListele()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_Musteri_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    conn.Open();
                    da.Fill(dt);
                    dgv_musteriler.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void btn_m_listele_Click(object sender, EventArgs e)
        {
            MusterileriListele();
        }

        private void btn_m_ekle_Click(object sender, EventArgs e)
        {
            try
            {
                string tel = "0" + msk_m_tel.Text.Replace("(", "").Replace(")", "").Replace("_", "").Replace(" ", "");
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_Musteri_Insert", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@musteri_ad", txt_m_ad.Text);
                    cmd.Parameters.AddWithValue("@musteri_soyad", txt_m_soyad.Text);
                    cmd.Parameters.AddWithValue("@telefon", tel);
                    cmd.Parameters.AddWithValue("@uyelik_tipi", cmb_m_uyelik.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Müşteri başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txt_m_ad.Clear();
                txt_m_soyad.Clear();
                msk_m_tel.Clear();
                cmb_m_uyelik.SelectedIndex = -1;
                MusterileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message);
            }
        }

        private void btn_m_guncelle_baslat_Click(object sender, EventArgs e)
        {
            if (dgv_musteriler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz satırı seçiniz.");
                return;
            }

            DataGridViewRow row = dgv_musteriler.SelectedRows[0];
            txt_m_ad.Text = row.Cells[1].Value.ToString();
            txt_m_soyad.Text = row.Cells[2].Value.ToString();

            string tel = row.Cells[3].Value.ToString();
            if (tel.StartsWith("0")) tel = tel.Remove(0, 1);
            msk_m_tel.Text = tel;

            cmb_m_uyelik.SelectedIndex = cmb_m_uyelik.FindStringExact(row.Cells[4].Value.ToString());
        }

        private void btn_m_guncelle_Click(object sender, EventArgs e)
        {
            if (dgv_musteriler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen önce tablodan bir kayıt seçip 'Güncelleme Başlat' butonuna basınız.");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dgv_musteriler.SelectedRows[0].Cells[0].Value);
                string tel = msk_m_tel.Text.Replace("(", "").Replace(")", "").Replace("_", "").Replace(" ", "");
                if (!tel.StartsWith("0")) tel = "0" + tel;

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_Musteri_Update", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@musteri_id", id);
                    cmd.Parameters.AddWithValue("@musteri_ad", txt_m_ad.Text);
                    cmd.Parameters.AddWithValue("@musteri_soyad", txt_m_soyad.Text);
                    cmd.Parameters.AddWithValue("@telefon", tel);
                    cmd.Parameters.AddWithValue("@uyelik_tipi", cmb_m_uyelik.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Müşteri bilgileri güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txt_m_ad.Clear();
                txt_m_soyad.Clear();
                msk_m_tel.Clear();
                cmb_m_uyelik.SelectedIndex = -1;
                MusterileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btn_m_sil_Click(object sender, EventArgs e)
        {
            if (dgv_musteriler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz satırı seçiniz.");
                return;
            }

            if (MessageBox.Show("Bu müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dgv_musteriler.SelectedRows[0].Cells[0].Value);
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand("sp_Musteri_Delete", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@musteri_id", id);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Müşteri kaydı silindi.");
                    }
                    MusterileriListele();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme hatası: " + ex.Message);
                }
            }
        }
    }
}