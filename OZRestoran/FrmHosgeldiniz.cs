namespace OZRestoran
{
    public partial class FrmHosgeldiniz : Form
    {
        public FrmHosgeldiniz()
        {
            InitializeComponent(); // Form üzerindeki buton ve görsel kontrolleri oluşturur
        }

        private void FrmHosgeldiniz_Load(object sender, EventArgs e) // Açılış ekranı yüklenirken görselleri getirir
        {
            string heroYol = Path.Combine(Application.StartupPath, "Assets", "Images", "login_hero.png"); // Sol kapak fotoğrafı yolu
            string logoYol = Path.Combine(Application.StartupPath, "Assets", "Images", "logo.png"); // Sağdaki OZ logo yolu

            if (File.Exists(heroYol)) picHero.Image = Image.FromFile(heroYol); // Dosya varsa kapak görselini yükler
            if (File.Exists(logoYol)) picLogo.Image = Image.FromFile(logoYol); // Dosya varsa logoyu yükler
        }

        private void btnMusteriSiparis_Click(object sender, EventArgs e) // Müşteri butonuna basınca şifresiz menü ekranını açar
        {
            this.Hide(); // Ana ekranı geçici olarak gizler
            using FrmMenu menuForm = new FrmMenu();
            menuForm.ShowDialog(); // Menü ekranı kapanana kadar bekler
            this.Show(); // Menü kapanınca açılış ekranını tekrar gösterir
        }

        private void btnYetkiliGiris_Click(object sender, EventArgs e) // Köşedeki Yetkili Girişi butonuna basınca giriş penceresini açar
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

        private void btnCikis_Click(object sender, EventArgs e) // Onay sorup uygulamadan tamamen çıkar
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit(); // Evet seçilirse tüm uygulamayı kapatır
        }
    }
}
