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

        // "Şifreyi göster" kutusu işaretlenince şifre karakterlerini görünür/gizli yapar
        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        // Giriş Yap butonuna basınca kullanıcı adı ve şifreyi veritabanından doğrular
        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            // Alanlardan biri boş bırakıldıysa veritabanına gitmeden uyarı verir
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SqlConnection baglanti = Veritabani.BaglantiAc(); // SQL Server bağlantısını açar
            using SqlCommand cmd = new SqlCommand("SELECT KullaniciAdi FROM Kullanicilar WHERE KullaniciAdi=@k AND Sifre=@s", baglanti);
            cmd.Parameters.AddWithValue("@k", txtKullaniciAdi.Text.Trim()); // SQL Injection önlemek için kullanıcı adını parametre olarak ekler
            cmd.Parameters.AddWithValue("@s", txtSifre.Text); // Şifreyi parametre olarak ekler

            using SqlDataReader dr = cmd.ExecuteReader(); // Sorguyu çalıştırıp eşleşen kayıt var mı okur
            if (dr.Read())
            {
                GirisYapanKullanici = dr.GetString(0); // Giriş yapan kullanıcının adını kaydeder
                DialogResult = DialogResult.OK; // Üst forma girişin başarılı olduğunu bildirir
                Close(); // Giriş penceresini kapatır
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error); // Yanlış bilgide hata gösterir
            }
        }

        // İptal butonuna basınca giriş yapmadan pencereyi kapatır
        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
