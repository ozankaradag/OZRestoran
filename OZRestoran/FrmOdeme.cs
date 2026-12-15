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

        public FrmOdeme(int siparisId, string masaAdi, decimal tutar) : this() // Sipariş bilgilerini alarak ödeme ekranını başlatır
        {
            _siparisId = siparisId;
            _masaAdi = masaAdi;
            _tutar = tutar;
        }

        private void FrmOdeme_Load(object sender, EventArgs e) // Açılışta sipariş numarası, masa adı ve tutarı ekrana yazar
        {
            lblSiparisBilgi.Text = $"Sipariş #{_siparisId}  •  {_masaAdi}";
            lblTutar.Text = $"{_tutar:N2} ₺";
        }

        private void btnNakit_Click(object sender, EventArgs e) // Nakit seçilince ödemeyi hemen tamamlayıp formu kapatır
        {
            SecilenOdemeYontemi = "Nakit";
            MessageBox.Show($"Sipariş #{_siparisId} için {_tutar:N2} ₺ nakit ödeme tamamlandı.", "Ödeme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnKart_Click(object sender, EventArgs e) // Kredi Kartı seçilince kart bilgisi giriş panelini açar
        {
            lblYonlendirme.Visible = false;
            pnlKart.Visible = true;
            txtKartSahibi.Focus(); // İmleci kart sahibi isim kutusuna odaklar
        }

        private void btnKartOnayla_Click(object sender, EventArgs e) // Kart bilgilerini doğrulayıp kredi kartı ödemesini onaylar
        {
            if (string.IsNullOrWhiteSpace(txtKartSahibi.Text) || // İsim, 16 hane, AA/YY ve CVV eksiksiz mi kontrol eder
                !mtxtKartNo.MaskCompleted ||
                !mtxtSonKullanma.MaskCompleted ||
                !mtxtCvv.MaskCompleted)
            {
                MessageBox.Show("Lütfen tüm kart bilgilerini eksiksiz girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(mtxtSonKullanma.Text[..2], out int ay) || ay < 1 || ay > 12) // Ay kısmının 01-12 olmasını denetler
            {
                MessageBox.Show("Son kullanma ay değeri 01 ile 12 arasında olmalıdır.", "Geçersiz Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SecilenOdemeYontemi = "Kredi Kartı"; // Kart no ve CVV saklanmaz, yalnızca ödeme yöntemi döndürülür
            MessageBox.Show($"Sipariş #{_siparisId} için {_tutar:N2} ₺ kredi kartı ödemesi onaylandı.", "Ödeme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnIptal_Click(object sender, EventArgs e) // Ödeme almadan pencereyi kapatır
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
