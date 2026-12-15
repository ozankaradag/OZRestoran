using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmGiris : Form
    {
        public string GirisYapanKullanici { get; private set; } = "";

        public FrmGiris()
        {
            InitializeComponent();
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlCommand cmd = new SqlCommand("SELECT KullaniciAdi FROM Kullanicilar WHERE KullaniciAdi=@k AND Sifre=@s", baglanti);
            cmd.Parameters.AddWithValue("@k", txtKullaniciAdi.Text.Trim());
            cmd.Parameters.AddWithValue("@s", txtSifre.Text);

            using SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                GirisYapanKullanici = dr.GetString(0);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
