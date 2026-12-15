using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmMasalar : Form
    {
        public FrmMasalar()
        {
            InitializeComponent();
        }

        private void FrmMasalar_Load(object sender, EventArgs e)
        {
            MasalariYukle();
        }

        private void MasalariYukle()
        {
            Dictionary<string, decimal> doluMasalar = new Dictionary<string, decimal>();

            using (SqlConnection baglanti = Veritabani.BaglantiAc())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT MasaAdi, SUM(ToplamTutar) FROM Siparisler WHERE Durum = N'Hazırlanıyor' GROUP BY MasaAdi",
                baglanti))
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                    doluMasalar[dr.GetString(0)] = dr.GetDecimal(1);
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
                btn.Tag = masaAdi;

                if (doluMasalar.TryGetValue(masaAdi, out decimal tutar))
                {
                    doluSayisi++;
                    btn.BackColor = Color.FromArgb(180, 48, 44);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(148, 36, 32);
                    btn.ForeColor = Color.White;
                    btn.Text = $"{masaAdi}\r\n\r\nDOLU\r\n{tutar:N2} ₺";
                }
                else
                {
                    btn.BackColor = Color.FromArgb(46, 125, 75);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 102, 60);
                    btn.ForeColor = Color.White;
                    btn.Text = $"{masaAdi}\r\n\r\nBOŞ";
                }
            }

            int bosSayisi = masaButonlari.Length - doluSayisi;
            lblOzet.Text = $"Boş: {bosSayisi}   •   Dolu: {doluSayisi}";
        }

        private void MasaButonu_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not string masaAdi)
                return;

            using FrmSiparis siparisForm = new FrmSiparis(masaAdi);
            siparisForm.ShowDialog();
            MasalariYukle();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            MasalariYukle();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
