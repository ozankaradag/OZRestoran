using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmMasalar : Form
    {
        public FrmMasalar()
        {
            InitializeComponent(); // 10 masa kartını ve üst/alt kontrolleri oluşturur
        }

        private void FrmMasalar_Load(object sender, EventArgs e) // Açılışta masaların Boş/Dolu durumunu yükler
        {
            MasalariYukle();
        }

        private void MasalariYukle() // Hazırlanıyor siparişlerine bakarak masaları yeşil (BOŞ) veya kırmızı (DOLU) boyar
        {
            Dictionary<string, decimal> doluMasalar = new Dictionary<string, decimal>(); // Masa adına göre açık hesap toplamını tutar

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT MasaAdi, SUM(ToplamTutar) FROM Siparisler WHERE Durum = N'Hazırlanıyor' GROUP BY MasaAdi",
                baglanti))
            using (SqlDataReader dr = cmd.ExecuteReader()) // Aktif siparişi olan masaları veritabanından okur
            {
                while (dr.Read())
                    doluMasalar[dr.GetString(0)] = dr.GetDecimal(1); // Masa adını ve toplam açık tutarı sözlüğe ekler
            }

            Button[] masaButonlari =
            {
                btnMasa1, btnMasa2, btnMasa3, btnMasa4, btnMasa5,
                btnMasa6, btnMasa7, btnMasa8, btnMasa9, btnMasa10
            };

            int doluSayisi = 0; // Kaç masanın dolu olduğunu sayar
            for (int i = 0; i < masaButonlari.Length; i++)
            {
                string masaAdi = $"Masa {i + 1}";
                Button btn = masaButonlari[i];
                btn.Tag = masaAdi; // Tıklanınca hangi masa olduğunu bilmek için Tag içine adını yazar

                if (doluMasalar.TryGetValue(masaAdi, out decimal tutar)) // Aktif sipariş varsa masayı kırmızı DOLU yapar
                {
                    doluSayisi++;
                    btn.BackColor = Color.FromArgb(180, 48, 44);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(148, 36, 32);
                    btn.ForeColor = Color.White;
                    btn.Text = $"{masaAdi}\r\n\r\nDOLU\r\n{tutar:N2} ₺";
                }
                else // Aktif sipariş yoksa masayı yeşil BOŞ yapar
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

        private void MasaButonu_Click(object sender, EventArgs e) // Tıklanan masayı seçili hâlde Sipariş ekranına gönderir
        {
            if (sender is not Button btn || btn.Tag is not string masaAdi)
                return;

            using FrmSiparis siparisForm = new FrmSiparis(masaAdi); // Seçilen masa adıyla sipariş formunu açar
            siparisForm.ShowDialog();
            MasalariYukle(); // Sipariş eklendiyse masa renklerini günceller
        }

        private void btnYenile_Click(object sender, EventArgs e) // Masa durumlarını yeniden sorgular
        {
            MasalariYukle();
        }

        private void btnGeri_Click(object sender, EventArgs e) // Masa haritasını kapatır
        {
            Close();
        }
    }
}
