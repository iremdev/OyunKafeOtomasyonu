using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using OyunKafeOtomasyon.Controls;
using OyunKafeOtomasyon.Helpers;

namespace OyunKafeOtomasyon
{
    public partial class Form_AnaMenu : Form
    {
        private static readonly Color SidebarNeonPurple = Color.FromArgb(148, 108, 255);

        private Button[] _navButonlari;
        private UcDashboard _ucDashboard;
        private UcMusteriler _ucMusteriler;
        private UcOyunTurleri _ucOyunTurleri;
        private UcMasalar _ucMasalar;
        private UcKafeUrunleri _ucKafeUrunleri;
        private UcOturumlar _ucOturumlar;
        private UcRaporlar _ucRaporlar;
        private UcIslemLog _ucIslemLog;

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

            ThemeHelper.StyleSidebarExitButton(btn_nav_cikis);

            // Aktif secili sekme sol kenar neon mor vurgu cizgisi
            pnl_active_indicator.BackColor = ThemeHelper.BgSidebar;
            pnl_active_indicator.Width = 4;
            pnl_active_indicator.Visible = true;
            ThemeHelper.EnableDoubleBuffering(pnl_active_indicator);
            pnl_active_indicator.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 0, pnl_active_indicator.Width, pnl_active_indicator.Height);
                using (GraphicsPath path = VisualDrawingHelper.CreateRoundedRectPath(r, 2))
                using (SolidBrush br = new SolidBrush(SidebarNeonPurple))
                {
                    e.Graphics.FillPath(br, path);
                }
            };
        }

        private void Form_AnaMenu_Load(object sender, EventArgs e)
        {
            SaatiGuncelle();
            tmr_saat.Start();

            // Varsayilan acilis ekrani: Modern Ana Sayfa (UcDashboard)
            DashboardSayfasiniAc();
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

            pnl_active_indicator.Bounds = new Rectangle(
                3,
                aktifBtn.Top + 9,
                4,
                Math.Max(8, aktifBtn.Height - 18));
            pnl_active_indicator.Visible = true;
            pnl_active_indicator.BringToFront();
            pnl_active_indicator.Invalidate();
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

        private void DashboardSayfasiniAc()
        {
            if (_ucDashboard == null)
            {
                _ucDashboard = new UcDashboard();
                _ucDashboard.TumLoglariGorIstendi += (s, e) => LoglarSayfasiniAc();
                _ucDashboard.MasaYonetimiIstendi += (s, e) => MasalarSayfasiniAc();
            }
            else
            {
                _ucDashboard.VerileriYenile();
            }

            SayfaYukle(
                _ucDashboard,
                btn_nav_dashboard,
                "Ana Sayfa",
                "Oyun kafe genel durum özeti, canlı KPI göstergeleri, gelir grafiği ve son aktiviteler");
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

        private void MasalarSayfasiniAc()
        {
            if (_ucMasalar == null)
            {
                _ucMasalar = new UcMasalar();
            }
            else
            {
                _ucMasalar.VerileriYenile();
            }

            SayfaYukle(
                _ucMasalar,
                btn_nav_masalar,
                "Masa Yönetimi",
                "Oyun masaları, bağlı oyun türleri ve Müsait/Dolu/Bakımda yönetimi");
        }

        private void LoglarSayfasiniAc()
        {
            if (_ucIslemLog == null)
            {
                _ucIslemLog = new UcIslemLog();
            }
            else
            {
                _ucIslemLog.LoglariListele();
            }

            SayfaYukle(
                _ucIslemLog,
                btn_nav_loglar,
                "İşlem Logları",
                "Trigger tarafından Table_IslemLog tablosuna kaydedilen otomatik işlem geçmişi");
        }

        private void btn_nav_dashboard_Click(object sender, EventArgs e)
        {
            DashboardSayfasiniAc();
        }

        private void btn_nav_musteriler_Click(object sender, EventArgs e)
        {
            MusterilerSayfasiniAc();
        }

        private void btn_nav_oyunturleri_Click(object sender, EventArgs e)
        {
            if (_ucOyunTurleri == null)
            {
                _ucOyunTurleri = new UcOyunTurleri();
            }
            else
            {
                _ucOyunTurleri.VerileriListele();
            }

            SayfaYukle(
                _ucOyunTurleri,
                btn_nav_oyunturleri,
                "Oyun Türleri",
                "Oyun kategorileri ve saatlik ücret tanımları (Stored Procedure CRUD)");
        }

        private void btn_nav_masalar_Click(object sender, EventArgs e)
        {
            MasalarSayfasiniAc();
        }

        private void btn_nav_urunler_Click(object sender, EventArgs e)
        {
            if (_ucKafeUrunleri == null)
            {
                _ucKafeUrunleri = new UcKafeUrunleri();
            }
            else
            {
                _ucKafeUrunleri.VerileriListele();
            }

            SayfaYukle(
                _ucKafeUrunleri,
                btn_nav_urunler,
                "Kafe Ürünleri",
                "Menü ürünleri, fiyat ve stok takibi (Trigger otomatik loglama destekli)");
        }

        private void btn_nav_oturumlar_Click(object sender, EventArgs e)
        {
            if (_ucOturumlar == null)
            {
                _ucOturumlar = new UcOturumlar();
            }
            else
            {
                _ucOturumlar.VerileriYenile();
            }

            SayfaYukle(
                _ucOturumlar,
                btn_nav_oturumlar,
                "Oturum & Satış",
                "Oyun oturumu açma, ürün satışı, otomatik tutar hesaplama ve Trigger stok düşümü");
        }

        private void btn_nav_raporlar_Click(object sender, EventArgs e)
        {
            if (_ucRaporlar == null)
            {
                _ucRaporlar = new UcRaporlar();
            }
            else
            {
                _ucRaporlar.AktifRaporuYenile();
            }

            SayfaYukle(
                _ucRaporlar,
                btn_nav_raporlar,
                "Raporlar & Analiz",
                "VTYS özel analiz sorguları (En pahalı ürün, en çok ürün alan müşteri, oyun türleri vb.)");
        }

        private void btn_nav_loglar_Click(object sender, EventArgs e)
        {
            LoglarSayfasiniAc();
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
