namespace OZRestoran
{
    public partial class FrmHosgeldiniz : Form
    {
        public FrmHosgeldiniz()
        {
            InitializeComponent(); // Form üzerindeki buton ve görsel kontrolleri oluşturur
        }

        // Açılış ekranı yüklenirken sol kapak görseli ile restoran logosunu yükler
        private void FrmHosgeldiniz_Load(object sender, EventArgs e)
        {
            string heroYol = Path.Combine(Application.StartupPath, "Assets", "Images", "login_hero.png"); // Sol kapak fotoğrafı yolu
            string logoYol = Path.Combine(Application.StartupPath, "Assets", "Images", "logo.png"); // Sağdaki OZ logo yolu

            if (File.Exists(heroYol)) picHero.Image = Image.FromFile(heroYol); // Dosya varsa kapak görselini yükler
            if (File.Exists(logoYol)) picLogo.Image = Image.FromFile(logoYol); // Dosya varsa logoyu yükler
        }

        // Müşteri butonuna basınca açılış ekranını gizleyip şifresiz menü ekranını açar
        private void btnMusteriSiparis_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ana ekranı geçici olarak gizler
            using FrmMenu menuForm = new FrmMenu();
            menuForm.ShowDialog(); // Menü ekranı kapanana kadar bekler
            this.Show(); // Menü kapanınca açılış ekranını tekrar gösterir
        }

        // Köşedeki Yetkili Girişi butonuna basınca ayrı giriş penceresini açar
        private void btnYetkiliGiris_Click(object sender, EventArgs e)
        {
            using FrmGiris girisForm = new FrmGiris();
            if (girisForm.ShowDialog() == DialogResult.OK) // Giriş başarılıysa sipariş detay ekranına geçer
            {
                this.Hide(); // Ana ekranı gizler
                using FrmSiparisDetay detayForm = new FrmSiparisDetay(girisForm.GirisYapanKullanici);
                detayForm.ShowDialog(); // Yönetim ekranı kapanana kadar bekler
                this.Show(); // Çıkış yapılınca açılış ekranına döner
            }
        }

        // Çıkış butonuna basınca kullanıcıya Evet/Hayır onayı sorup uygulamayı kapatır
        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit(); // Evet seçilirse tüm uygulamayı sonlandırır
        }
    }
}
