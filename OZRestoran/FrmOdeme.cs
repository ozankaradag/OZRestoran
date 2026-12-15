namespace OZRestoran
{
    public partial class FrmOdeme : Form
    {
        private readonly int _siparisId;
        private readonly string _masaAdi = "";
        private readonly decimal _tutar;

        public string SecilenOdemeYontemi { get; private set; } = "";

        public FrmOdeme()
        {
            InitializeComponent();
        }

        public FrmOdeme(int siparisId, string masaAdi, decimal tutar) : this()
        {
            _siparisId = siparisId;
            _masaAdi = masaAdi;
            _tutar = tutar;
        }

        private void FrmOdeme_Load(object sender, EventArgs e)
        {
            lblSiparisBilgi.Text = $"Sipariş #{_siparisId}  •  {_masaAdi}";
            lblTutar.Text = $"{_tutar:N2} ₺";
        }

        private void btnNakit_Click(object sender, EventArgs e)
        {
            SecilenOdemeYontemi = "Nakit";
            MessageBox.Show($"Sipariş #{_siparisId} için {_tutar:N2} ₺ nakit ödeme tamamlandı.", "Ödeme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnKart_Click(object sender, EventArgs e)
        {
            lblYonlendirme.Visible = false;
            pnlKart.Visible = true;
            txtKartSahibi.Focus();
        }

        private void btnKartOnayla_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKartSahibi.Text) ||
                !mtxtKartNo.MaskCompleted ||
                !mtxtSonKullanma.MaskCompleted ||
                !mtxtCvv.MaskCompleted)
            {
                MessageBox.Show("Lütfen tüm kart bilgilerini eksiksiz girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(mtxtSonKullanma.Text[..2], out int ay) || ay < 1 || ay > 12)
            {
                MessageBox.Show("Son kullanma ay değeri 01 ile 12 arasında olmalıdır.", "Geçersiz Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SecilenOdemeYontemi = "Kredi Kartı";
            MessageBox.Show($"Sipariş #{_siparisId} için {_tutar:N2} ₺ kredi kartı ödemesi onaylandı.", "Ödeme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
