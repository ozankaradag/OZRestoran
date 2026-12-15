using System.Data;
using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent(); // Menü ekranının panel, buton ve tablo kontrollerini oluşturur
        }

        // Menü açılınca logoyu yükler ve başlangıçta Çorbalar kategorisini seçer
        private void FrmMenu_Load(object sender, EventArgs e)
        {
            string logoYol = Path.Combine(Application.StartupPath, "Assets", "Images", "logo.png");
            if (File.Exists(logoYol)) picLogo.Image = Image.FromFile(logoYol); // Üst bardaki küçük logoyu yükler

            KategoriSec(btnKatCorba); // İlk açılışta Çorbalar kategorisini aktif yapar
        }

        // Sol menüdeki 7 kategori butonunun tamamı tıklanınca bu tek metodu çalıştırır
        private void KategoriButonu_Click(object sender, EventArgs e)
        {
            if (sender is Button seciliButon) // Tıklanan kontrol buton ise seçili kategoriye geçer
                KategoriSec(seciliButon);
        }

        // Seçili kategori butonunu altın renkle vurgular, görselini ve ürünlerini getirir
        private void KategoriSec(Button seciliButon)
        {
            // Önce tüm kategori butonlarının rengini varsayılan koyu tona döndürür
            foreach (Control kontrol in pnlKategoriler.Controls)
            {
                if (kontrol is Button btn)
                {
                    btn.BackColor = Color.FromArgb(48, 42, 37);
                    btn.ForeColor = Color.FromArgb(240, 232, 220);
                }
            }

            seciliButon.BackColor = Color.FromArgb(200, 122, 40); // Seçilen kategoriyi altın renkle öne çıkarır
            seciliButon.ForeColor = Color.White;

            string kategori = seciliButon.Text; // Seçilen kategorinin adını buton yazısından alır
            lblKategoriBaslik.Text = kategori; // Sağ üst başlığı kategori adıyla günceller
            KategoriGorseliYukle(kategori); // Kategoriye ait yemek fotoğrafını ekrana koyar
            UrunleriYukle(kategori); // Kategoriye ait yemekleri veritabanından tabloya doldurur
        }

        // Seçilen kategori adına göre ilgili yemek fotoğrafını Assets klasöründen yükler
        private void KategoriGorseliYukle(string kategori)
        {
            string dosya = kategori switch
            {
                "Çorbalar" => "cat_corba.png",
                "Ana Yemekler" => "cat_ana_yemek.png",
                "Izgaralar" => "cat_izgara.png",
                "Atıştırmalıklar" => "cat_atistirmalik.png",
                "Tatlılar" => "cat_tatli.png",
                "Sıcak İçecekler" => "cat_sicak_icecek.png",
                "Soğuk İçecekler" => "cat_soguk_icecek.png",
                _ => "cat_corba.png"
            };

            string yol = Path.Combine(Application.StartupPath, "Assets", "Images", dosya);
            if (!File.Exists(yol)) return; // Fotoğraf yoksa hata vermeden çıkar

            picKategori.Image?.Dispose(); // Önceki görseli bellekten temizler
            picKategori.Image = Image.FromFile(yol); // Yeni kategori görselini ekranda gösterir
        }

        // Seçilen kategoriye ait ürünleri Urunler tablosundan çekip tabloya aktarır
        private void UrunleriYukle(string kategori)
        {
            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT UrunAdi AS [Ürün Adı], Fiyat AS [Fiyat (₺)], Aciklama AS [Açıklama] FROM Urunler WHERE Kategori=@kat ORDER BY Id",
                baglanti);
            da.SelectCommand.Parameters.AddWithValue("@kat", kategori); // Kategori adını güvenli parametre olarak verir

            DataTable dt = new DataTable();
            da.Fill(dt); // Sorgu sonucunu bellek içi tabloya doldurur
            dgvUrunler.DataSource = dt; // Ürün listesini DataGridView'e bağlar

            dgvUrunler.Columns[0].FillWeight = 28; // Ürün Adı sütun genişlik oranı
            dgvUrunler.Columns[1].FillWeight = 16; // Fiyat sütun genişlik oranı
            dgvUrunler.Columns[1].DefaultCellStyle.Format = "N2"; // Fiyatı 2 ondalıklı gösterir
            dgvUrunler.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; // Fiyatı sağa yaslar
            dgvUrunler.Columns[2].FillWeight = 56; // Açıklama sütun genişlik oranı
        }

        // Sağ üstteki SİPARİŞ VER butonuna basınca bağımsız sipariş oluşturma formunu açar
        private void btnSiparisVer_Click(object sender, EventArgs e)
        {
            using FrmSiparis siparisForm = new FrmSiparis();
            siparisForm.ShowDialog();
        }

        // Ana Sayfa butonuna basınca menü formunu kapatıp karşılama ekranına döner
        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
