using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmMasalar : Form
    {
        public FrmMasalar()
        {
            InitializeComponent(); // 10 masa kartını ve üst/alt kontrolleri oluşturur
        }

        // Form açılırken masaların güncel Boş/Dolu durumunu yükler
        private void FrmMasalar_Load(object sender, EventArgs e)
        {
            MasalariYukle();
        }

        // Hazırlanıyor durumundaki siparişlere bakarak 10 masayı yeşil (BOŞ) veya kırmızı (DOLU) boyar
        private void MasalariYukle()
        {
            Dictionary<string, decimal> doluMasalar = new Dictionary<string, decimal>(); // Masa adına göre açık hesap toplamını tutar

            // Aktif siparişi olan masaları ve toplam hesaplarını veritabanından çeker
            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT MasaAdi, SUM(ToplamTutar) FROM Siparisler WHERE Durum = N'Hazırlanıyor' GROUP BY MasaAdi",
                baglanti))
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                    doluMasalar[dr.GetString(0)] = dr.GetDecimal(1); // Masa adını ve toplam tutarını sözlüğe ekler
            }

            Button[] masaButonlari =
            {
                btnMasa1, btnMasa2, btnMasa3, btnMasa4, btnMasa5,
                btnMasa6, btnMasa7, btnMasa8, btnMasa9, btnMasa10
            };

            int doluSayisi = 0;
            for (int i = 0; i < masaButonlari.Length; i++)
            {
                string masaAdi = $"Masa {i + 1}";
                Button btn = masaButonlari[i];
                btn.Tag = masaAdi; // Tıklandığında hangi masa olduğunu bilmek için Tag özelliğine adını yazar

                if (doluMasalar.TryGetValue(masaAdi, out decimal tutar)) // Masada aktif sipariş varsa kırmızı DOLU kartı yapar
                {
                    doluSayisi++;
                    btn.BackColor = Color.FromArgb(180, 48, 44);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(148, 36, 32);
                    btn.ForeColor = Color.White;
                    btn.Text = $"{masaAdi}\r\n\r\nDOLU\r\n{tutar:N2} ₺";
                }
                else // Aktif sipariş yoksa yeşil BOŞ kartı yapar
                {
                    btn.BackColor = Color.FromArgb(46, 125, 75);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 102, 60);
                    btn.ForeColor = Color.White;
                    btn.Text = $"{masaAdi}\r\n\r\nBOŞ";
                }
            }

            int bosSayisi = masaButonlari.Length - doluSayisi;
            lblOzet.Text = $"Boş: {bosSayisi}   •   Dolu: {doluSayisi}"; // Üst sağdaki boş/dolu sayacını günceller
        }

        // Herhangi bir masa kartına tıklayınca o masa seçili olarak sipariş ekranını açar
        private void MasaButonu_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not string masaAdi)
                return;

            using FrmSiparis siparisForm = new FrmSiparis(masaAdi); // Masayı kurucu metotla sipariş formuna gönderir
            siparisForm.ShowDialog();
            MasalariYukle(); // Sipariş eklendiyse haritadaki renkleri günceller
        }

        // Yenile butonuna basınca masa durumlarını tekrar sorgular
        private void btnYenile_Click(object sender, EventArgs e)
        {
            MasalariYukle();
        }

        // Geri butonuna basınca masa haritasını kapatır
        private void btnGeri_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
