using System.Data;
using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {
            string logoYol = Path.Combine(Application.StartupPath, "Assets", "Images", "logo.png");
            if (File.Exists(logoYol)) picLogo.Image = Image.FromFile(logoYol);

            KategoriSec(btnKatCorba);
        }

        private void KategoriButonu_Click(object sender, EventArgs e)
        {
            if (sender is Button seciliButon)
                KategoriSec(seciliButon);
        }

        private void KategoriSec(Button seciliButon)
        {
            foreach (Control kontrol in pnlKategoriler.Controls)
            {
                if (kontrol is Button btn)
                {
                    btn.BackColor = Color.FromArgb(48, 42, 37);
                    btn.ForeColor = Color.FromArgb(240, 232, 220);
                }
            }

            seciliButon.BackColor = Color.FromArgb(200, 122, 40);
            seciliButon.ForeColor = Color.White;

            string kategori = seciliButon.Text;
            lblKategoriBaslik.Text = kategori;
            KategoriGorseliYukle(kategori);
            UrunleriYukle(kategori);
        }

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
            if (!File.Exists(yol)) return;

            picKategori.Image?.Dispose();
            picKategori.Image = Image.FromFile(yol);
        }

        private void UrunleriYukle(string kategori)
        {
            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT UrunAdi AS [Ürün Adı], Fiyat AS [Fiyat (₺)], Aciklama AS [Açıklama] FROM Urunler WHERE Kategori=@kat ORDER BY Id",
                baglanti);
            da.SelectCommand.Parameters.AddWithValue("@kat", kategori);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvUrunler.DataSource = dt;

            dgvUrunler.Columns[0].FillWeight = 28;
            dgvUrunler.Columns[1].FillWeight = 16;
            dgvUrunler.Columns[1].DefaultCellStyle.Format = "N2";
            dgvUrunler.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvUrunler.Columns[2].FillWeight = 56;
        }

        private void btnSiparisVer_Click(object sender, EventArgs e)
        {
            using FrmSiparis siparisForm = new FrmSiparis();
            siparisForm.ShowDialog();
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
