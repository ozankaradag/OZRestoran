using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmGiris : Form
    {
        public string GirisYapanKullanici { get; private set; } = ""; // Giriş başarılı olunca kullanıcı adını üst forma taşır

        public FrmGiris()
        {
            InitializeComponent(); // Giriş penceresindeki kutuları ve butonları oluşturur
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e) // Kutucuğa göre şifreyi gizler veya gösterir
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void btnGirisYap_Click(object sender, EventArgs e) // Kullanıcı adı ve şifreyi Kullanicilar tablosundan doğrular
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text)) // Boş alan kontrolü yapar
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SqlConnection baglanti = Veritabani.BaglantiAc(); // SQL Server bağlantısını açar
            using SqlCommand cmd = new SqlCommand("SELECT KullaniciAdi FROM Kullanicilar WHERE KullaniciAdi=@k AND Sifre=@s", baglanti);
            cmd.Parameters.AddWithValue("@k", txtKullaniciAdi.Text.Trim()); // SQL Injection önlemek için kullanıcı adını parametre ekler
            cmd.Parameters.AddWithValue("@s", txtSifre.Text); // Şifreyi parametre olarak ekler

            using SqlDataReader dr = cmd.ExecuteReader(); // Sorguyu çalıştırıp eşleşen kayıt var mı okur
            if (dr.Read())
            {
                GirisYapanKullanici = dr.GetString(0); // Giriş yapan kullanıcı adını saklar
                DialogResult = DialogResult.OK; // Üst forma girişin başarılı olduğunu bildirir
                Close(); // Giriş penceresini kapatır
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error); // Hatalı bilgide uyarır
            }
        }

        private void btnIptal_Click(object sender, EventArgs e) // Giriş yapmadan pencereyi kapatır
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
