using System;
using System.Drawing;
using System.Windows.Forms;
using OyunKafeOtomasyon.Controls;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon
{
    public partial class Form_AnaMenu : Form
    {
        private Button[] _navButonlari;
        private UcMusteriler _ucMusteriler;

        public Form_AnaMenu()
        {
            InitializeComponent();
            SidebarStilleriniHazirla();
        }

        private void SidebarStilleriniHazirla()
        {
            _navButonlari = new Button[]
            {
                btn_nav_dashboard,
                btn_nav_musteriler,
                btn_nav_oyunturleri,
                btn_nav_masalar,
                btn_nav_urunler,
                btn_nav_oturumlar,
                btn_nav_raporlar,
                btn_nav_loglar
            };

            for (int i = 0; i < _navButonlari.Length; i++)
            {
                ThemeHelper.StyleSidebarButton(_navButonlari[i], false);
            }

            ThemeHelper.StyleSidebarButton(btn_nav_cikis, false);
            btn_nav_cikis.ForeColor = ThemeHelper.AccentDangerHover;
            btn_nav_cikis.FlatAppearance.MouseOverBackColor = Color.FromArgb(48, 24, 30);
        }

        private void Form_AnaMenu_Load(object sender, EventArgs e)
        {
            SaatiGuncelle();
            tmr_saat.Start();

            // Faz 1 varsayilan acilis modulu: Musteri Yonetimi
            MusterilerSayfasiniAc();
        }

        private void SaatiGuncelle()
        {
            lbl_saat.Text = DateTime.Now.ToString("dd.MM.yyyy • HH:mm:ss");
            HeaderSagHizala();
        }

        private void HeaderSagHizala()
        {
            int sagBosluk = 22;
            lbl_db_durum.Location = new Point(pnl_header.ClientSize.Width - lbl_db_durum.Width - sagBosluk, 14);
            lbl_saat.Location = new Point(pnl_header.ClientSize.Width - lbl_saat.Width - sagBosluk, 36);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (pnl_header != null && lbl_db_durum != null && lbl_saat != null)
            {
                HeaderSagHizala();
            }
        }

        private void tmr_saat_Tick(object sender, EventArgs e)
        {
            SaatiGuncelle();
        }

        private void AktifMenuyuIsaretle(Button aktifBtn)
        {
            for (int i = 0; i < _navButonlari.Length; i++)
            {
                ThemeHelper.StyleSidebarButton(_navButonlari[i], _navButonlari[i] == aktifBtn);
            }

            pnl_active_indicator.Height = aktifBtn.Height;
            pnl_active_indicator.Top = aktifBtn.Top;
            pnl_active_indicator.BringToFront();
        }

        private void SayfaYukle(Control icerik, Button aktifBtn, string baslik, string altBaslik)
        {
            AktifMenuyuIsaretle(aktifBtn);
            lbl_sayfa_baslik.Text = baslik;
            lbl_sayfa_altbaslik.Text = altBaslik;

            pnl_content.SuspendLayout();
            pnl_content.Controls.Clear();
            icerik.Dock = DockStyle.Fill;
            pnl_content.Controls.Add(icerik);
            pnl_content.ResumeLayout();
        }

        private void MusterilerSayfasiniAc()
        {
            if (_ucMusteriler == null)
            {
                _ucMusteriler = new UcMusteriler();
            }
            else
            {
                _ucMusteriler.MusterileriListele();
            }

            SayfaYukle(
                _ucMusteriler,
                btn_nav_musteriler,
                "Müşteri Yönetimi",
                "Stored Procedure tabanlı müşteri kayıt, güncelleme, silme ve üyelik takibi");
        }

        private void btn_nav_dashboard_Click(object sender, EventArgs e)
        {
            Panel placeholder = ThemeHelper.CreatePlaceholderView(
                "Dashboard & Genel Özet",
                "Toplam müşteri, müsait masa, günlük/toplam ciro ve kritik stok KPI kartları Faz 2 SQL rapor prosedürleri sonrası Faz 3'te bu ekranda aktif edilecektir.",
                "Planlanan Aşama • Faz 3 (UcDashboard)");
            SayfaYukle(placeholder, btn_nav_dashboard, "Dashboard", "Oyun kafe genel durum özeti ve anlık metrikler");
        }

        private void btn_nav_musteriler_Click(object sender, EventArgs e)
        {
            MusterilerSayfasiniAc();
        }

        private void btn_nav_oyunturleri_Click(object sender, EventArgs e)
        {
            Panel placeholder = ThemeHelper.CreatePlaceholderView(
                "Oyun Türleri Yönetimi",
                "PC Espor, PlayStation 5 VIP, VR ve Yarış Simülatörü gibi oyun türlerinin saatlik ücret CRUD işlemleri Faz 2 SP'leri ile Faz 3'te eklenecektir.",
                "Planlanan Aşama • Faz 3 (UcOyunTurleri)");
            SayfaYukle(placeholder, btn_nav_oyunturleri, "Oyun Türleri", "Oyun kategorileri ve saatlik ücret tanımları");
        }

        private void btn_nav_masalar_Click(object sender, EventArgs e)
        {
            Panel placeholder = ThemeHelper.CreatePlaceholderView(
                "Masa Yönetimi",
                "Masaların oyun türüne göre tanımlanması ve Müsait/Dolu/Bakımda durumlarının Stored Procedure ile yönetimi Faz 3'te aktif edilecektir.",
                "Planlanan Aşama • Faz 3 (UcMasalar)");
            SayfaYukle(placeholder, btn_nav_masalar, "Masa Yönetimi", "Oyun masaları ve anlık müsaitlik yönetimi");
        }

        private void btn_nav_urunler_Click(object sender, EventArgs e)
        {
            Panel placeholder = ThemeHelper.CreatePlaceholderView(
                "Kafe Ürünleri & Stok Yönetimi",
                "İçecek, sıcak yemek ve atıştırmalık ürünlerinin fiyat/stok CRUD işlemleri ve Trigger tabanlı otomatik stok loglaması Faz 3'te aktif edilecektir.",
                "Planlanan Aşama • Faz 3 (UcKafeUrunleri)");
            SayfaYukle(placeholder, btn_nav_urunler, "Kafe Ürünleri", "Menü ürünleri, fiyat ve stok takibi");
        }

        private void btn_nav_oturumlar_Click(object sender, EventArgs e)
        {
            Panel placeholder = ThemeHelper.CreatePlaceholderView(
                "Oturum & Satış İşlemleri",
                "Müşteri + Masa + Ürün seçimiyle otomatik tutar hesaplayan ve Trigger ile stok düşüp log kaydı oluşturan oturum ekranı Faz 3'te eklenecektir.",
                "Planlanan Aşama • Faz 3 (UcOturumlar)");
            SayfaYukle(placeholder, btn_nav_oturumlar, "Oturum & Satış", "Oyun oturumu açma, ürün satışı ve ciro kaydı");
        }

        private void btn_nav_raporlar_Click(object sender, EventArgs e)
        {
            Panel placeholder = ThemeHelper.CreatePlaceholderView(
                "Raporlar & Özel Analiz Sorguları",
                "En pahalı ürün, en çok ürün satın alan müşteri, en çok oynanan oyun türü ve üyelik bazlı ciro analizleri Faz 3'te tek tıkla çalışacaktır.",
                "Planlanan Aşama • Faz 3 (UcRaporlar)");
            SayfaYukle(placeholder, btn_nav_raporlar, "Raporlar & Analiz", "VTYS özel analiz sorguları ve performans raporları");
        }

        private void btn_nav_loglar_Click(object sender, EventArgs e)
        {
            Panel placeholder = ThemeHelper.CreatePlaceholderView(
                "İşlem Logları (Trigger İzleme)",
                "Table_IslemLog tablosuna Trigger'lar tarafından otomatik kaydedilen satış, stok iade ve ürün güncelleme geçmişi Faz 3'te listelenecektir.",
                "Planlanan Aşama • Faz 3 (UcIslemLog)");
            SayfaYukle(placeholder, btn_nav_loglar, "İşlem Logları", "Trigger tarafından oluşturulan otomatik işlem geçmişi");
        }

        private void btn_nav_cikis_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show(
                "Oyun Kafe Otomasyonu uygulamasından çıkmak istediğinize emin misiniz?",
                "Çıkış Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
