using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmHosgeldiniz : Form
    {
        public FrmHosgeldiniz()
        {
            InitializeComponent();
        }

        private void FrmHosgeldiniz_Load(object sender, EventArgs e)
        {
            string heroYol = Path.Combine(Application.StartupPath, "Assets", "Images", "login_hero.png");
            string logoYol = Path.Combine(Application.StartupPath, "Assets", "Images", "logo.png");

            if (File.Exists(heroYol)) picHero.Image = Image.FromFile(heroYol);
            if (File.Exists(logoYol)) picLogo.Image = Image.FromFile(logoYol);
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void btnMusteriSiparis_Click(object sender, EventArgs e)
        {
            this.Hide();
            using FrmMenu menuForm = new FrmMenu();
            menuForm.ShowDialog();
            this.Show();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlCommand cmd = new SqlCommand("SELECT AdSoyad, Rol FROM Kullanicilar WHERE KullaniciAdi=@k AND Sifre=@s", baglanti);
            cmd.Parameters.AddWithValue("@k", txtKullaniciAdi.Text.Trim());
            cmd.Parameters.AddWithValue("@s", txtSifre.Text);

            using SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string adSoyad = dr.GetString(0);
                string rol = dr.GetString(1);
                txtSifre.Clear();

                this.Hide();
                using FrmSiparisDetay detayForm = new FrmSiparisDetay(rol, adSoyad);
                detayForm.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }
    }
}
