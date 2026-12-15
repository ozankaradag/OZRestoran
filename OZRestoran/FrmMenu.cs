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

        private void FrmMenu_Load(object sender, EventArgs e) // Menü açılınca logoyu yükler ve Çorbalar'ı açar
        {
            string logoYol = Path.Combine(Application.StartupPath, "Assets", "Images", "logo.png");
            if (File.Exists(logoYol)) picLogo.Image = Image.FromFile(logoYol); // Üst bardaki küçük logoyu yükler

            KategoriSec(btnKatCorba); // İlk açılışta Çorbalar kategorisini aktif yapar
        }

        private void KategoriButonu_Click(object sender, EventArgs e) // Sol taraftaki 7 kategori butonunun ortak tıklama metodu
        {
            if (sender is Button seciliButon) // Tıklanan kontrol buton ise seçili kategoriye geçer
                KategoriSec(seciliButon);
        }

        private void KategoriSec(Button seciliButon) // Seçili butonu altın renkle vurgular, fotoğraf ve ürünleri yükler
        {
            foreach (Control kontrol in pnlKategoriler.Controls) // Önce tüm kategori butonlarını koyu renge döndürür
            {
                if (kontrol is Button btn)
                {
                    btn.BackColor = Color.FromArgb(48, 42, 37);
                    btn.ForeColor = Color.FromArgb(240, 232, 220);
                }
            }

            seciliButon.BackColor = Color.FromArgb(200, 122, 40); // Seçilen kategori butonunu altın renge boyar
            seciliButon.ForeColor = Color.White;

            string kategori = seciliButon.Text; // Kategori adını buton yazısından alır
            lblKategoriBaslik.Text = kategori; // Sağ üst başlığı günceller
            KategoriGorseliYukle(kategori); // Kategoriye ait yemek fotoğrafını yükler
            UrunleriYukle(kategori); // Kategorideki ürünleri veritabanından tabloya doldurur
        }

        private void KategoriGorseliYukle(string kategori) // Kategori adına göre uygun fotoğrafı yükler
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
            if (!File.Exists(yol)) return; // Dosya yoksa hata vermeden çıkar

            picKategori.Image?.Dispose(); // Önceki fotoğrafı bellekten temizler
            picKategori.Image = Image.FromFile(yol); // Yeni kategori görselini ekranda gösterir
        }

        private void UrunleriYukle(string kategori) // Seçilen kategorideki ürünleri Urunler tablosundan çeker
        {
            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT UrunAdi AS [Ürün Adı], Fiyat AS [Fiyat (₺)], Aciklama AS [Açıklama] FROM Urunler WHERE Kategori=@kat ORDER BY Id",
                baglanti);
            da.SelectCommand.Parameters.AddWithValue("@kat", kategori); // Kategori adını güvenli parametre olarak verir

            DataTable dt = new DataTable();
            da.Fill(dt); // Sorgu sonucunu bellek tablosuna doldurur
            dgvUrunler.DataSource = dt; // Tabloyu DataGridView'e bağlar

            dgvUrunler.Columns[0].FillWeight = 28; // Ürün Adı sütun genişlik oranı
            dgvUrunler.Columns[1].FillWeight = 16; // Fiyat sütun genişlik oranı
            dgvUrunler.Columns[1].DefaultCellStyle.Format = "N2"; // Fiyatı 2 ondalıklı gösterir
            dgvUrunler.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; // Fiyatı sağa yaslar
            dgvUrunler.Columns[2].FillWeight = 56; // Açıklama sütun genişlik oranı
        }

        private void btnSiparisVer_Click(object sender, EventArgs e) // Bağımsız sipariş oluşturma formunu açar
        {
            using FrmSiparis siparisForm = new FrmSiparis();
            siparisForm.ShowDialog();
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e) // Menü ekranını kapatıp karşılama ekranına döner
        {
            this.Close();
        }
    }
}
