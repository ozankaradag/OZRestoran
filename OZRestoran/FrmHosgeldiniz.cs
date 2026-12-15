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

        private void btnMusteriSiparis_Click(object sender, EventArgs e)
        {
            this.Hide();
            using FrmMenu menuForm = new FrmMenu();
            menuForm.ShowDialog();
            this.Show();
        }

        private void btnYetkiliGiris_Click(object sender, EventArgs e)
        {
            using FrmGiris girisForm = new FrmGiris();
            if (girisForm.ShowDialog() == DialogResult.OK)
            {
                this.Hide();
                using FrmSiparisDetay detayForm = new FrmSiparisDetay(girisForm.GirisYapanKullanici);
                detayForm.ShowDialog();
                this.Show();
            }
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }
    }
}
