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

            string qrYolu = Path.Combine(Application.StartupPath, "Assets", "Images", "odeme_qr.png");
            if (File.Exists(qrYolu))
                picQr.Image = Image.FromFile(qrYolu);
        }

        private void btnNakit_Click(object sender, EventArgs e)
        {
            SecilenOdemeYontemi = "Nakit";
            MessageBox.Show($"Sipariş #{_siparisId} için {_tutar:N2} ₺ nakit ödeme tamamlandı.", "Ödeme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnPosQr_Click(object sender, EventArgs e)
        {
            lblYonlendirme.Visible = false;
            pnlQr.Visible = true;
        }

        private void btnQrOnayla_Click(object sender, EventArgs e)
        {
            SecilenOdemeYontemi = "POS / QR";
            MessageBox.Show($"Sipariş #{_siparisId} için {_tutar:N2} ₺ POS / QR ödemesi onaylandı.", "Ödeme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
