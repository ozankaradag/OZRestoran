namespace OZRestoran
{
    public partial class FrmOdeme : Form
    {
        private readonly int _siparisId; // Ödemesi alınan siparişin numarasını tutar
        private readonly string _masaAdi = ""; // Siparişin ait olduğu masa adını tutar
        private readonly decimal _tutar; // Ödenecek toplam tutarı tutar

        public string SecilenOdemeYontemi { get; private set; } = ""; // Seçilen yöntemi (Nakit / Kredi Kartı) üst forma döndürür

        public FrmOdeme()
        {
            InitializeComponent(); // Ödeme penceresindeki kart ve buton kontrollerini oluşturur
        }

        // Ödeme alınacak siparişin numarasını, masasını ve tutarını alarak pencereyi başlatır
        public FrmOdeme(int siparisId, string masaAdi, decimal tutar) : this()
        {
            _siparisId = siparisId;
            _masaAdi = masaAdi;
            _tutar = tutar;
        }

        // Pencere açılırken üst özette sipariş numarası, masa adı ve tutarı gösterir
        private void FrmOdeme_Load(object sender, EventArgs e)
        {
            lblSiparisBilgi.Text = $"Sipariş #{_siparisId}  •  {_masaAdi}";
            lblTutar.Text = $"{_tutar:N2} ₺";
        }

        // Nakit seçilince ek alan sormadan ödemeyi hemen tamamlayıp formu kapatır
        private void btnNakit_Click(object sender, EventArgs e)
        {
            SecilenOdemeYontemi = "Nakit";
            MessageBox.Show($"Sipariş #{_siparisId} için {_tutar:N2} ₺ nakit ödeme tamamlandı.", "Ödeme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        // POS / Kredi Kartı seçilince alttaki kart bilgileri panelini görünür yapar
        private void btnKart_Click(object sender, EventArgs e)
        {
            lblYonlendirme.Visible = false;
            pnlKart.Visible = true;
            txtKartSahibi.Focus(); // İmleci doğrudan kart sahibi isim kutusuna odaklar
        }

        // Kart bilgilerini doğrulayıp kredi kartı ödemesini onaylar
        private void btnKartOnayla_Click(object sender, EventArgs e)
        {
            // İsim, 16 haneli kart numarası, AA/YY ve 3 haneli CVV eksiksiz girilmiş mi kontrol eder
            if (string.IsNullOrWhiteSpace(txtKartSahibi.Text) ||
                !mtxtKartNo.MaskCompleted ||
                !mtxtSonKullanma.MaskCompleted ||
                !mtxtCvv.MaskCompleted)
            {
                MessageBox.Show("Lütfen tüm kart bilgilerini eksiksiz girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Son kullanma tarihindeki ay kısmının 01 ile 12 arasında olmasını denetler
            if (!int.TryParse(mtxtSonKullanma.Text[..2], out int ay) || ay < 1 || ay > 12)
            {
                MessageBox.Show("Son kullanma ay değeri 01 ile 12 arasında olmalıdır.", "Geçersiz Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kart numarası ve CVV veritabanına kaydedilmez, yalnızca ödeme yöntemi yazılır
            SecilenOdemeYontemi = "Kredi Kartı";
            MessageBox.Show($"Sipariş #{_siparisId} için {_tutar:N2} ₺ kredi kartı ödemesi onaylandı.", "Ödeme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        // İptal butonuna basınca ödeme almadan pencereyi kapatır
        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
