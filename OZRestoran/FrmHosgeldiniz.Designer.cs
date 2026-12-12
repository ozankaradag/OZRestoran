namespace OZRestoran
{
    partial class FrmHosgeldiniz
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSol = new Panel();
            btnMusteriSiparis = new Button();
            lblMarka = new Label();
            picLogo = new PictureBox();
            picHero = new PictureBox();
            pnlSag = new Panel();
            btnCikis = new Button();
            btnGirisYap = new Button();
            chkSifreGoster = new CheckBox();
            txtSifre = new TextBox();
            lblSifre = new Label();
            txtKullaniciAdi = new TextBox();
            lblKullaniciAdi = new Label();
            lblGirisBaslik = new Label();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHero).BeginInit();
            pnlSag.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSol
            // 
            pnlSol.BackColor = Color.FromArgb(29, 25, 22);
            pnlSol.Controls.Add(btnMusteriSiparis);
            pnlSol.Controls.Add(lblMarka);
            pnlSol.Controls.Add(picLogo);
            pnlSol.Controls.Add(picHero);
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Name = "pnlSol";
            pnlSol.Size = new Size(520, 580);
            pnlSol.TabIndex = 0;
            // 
            // picHero
            // 
            picHero.BackColor = Color.FromArgb(29, 25, 22);
            picHero.Dock = DockStyle.Top;
            picHero.Location = new Point(0, 0);
            picHero.Name = "picHero";
            picHero.Size = new Size(520, 380);
            picHero.SizeMode = PictureBoxSizeMode.StretchImage;
            picHero.TabIndex = 0;
            picHero.TabStop = false;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.FromArgb(29, 25, 22);
            picLogo.Location = new Point(32, 404);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(64, 64);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            // 
            // lblMarka
            // 
            lblMarka.AutoSize = true;
            lblMarka.Font = new Font("Georgia", 19F, FontStyle.Bold);
            lblMarka.ForeColor = Color.FromArgb(245, 236, 222);
            lblMarka.Location = new Point(110, 420);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(274, 31);
            lblMarka.TabIndex = 2;
            lblMarka.Text = "OZ RESTAURANT";
            lblMarka.UseMnemonic = false;
            // 
            // btnMusteriSiparis
            // 
            btnMusteriSiparis.BackColor = Color.FromArgb(200, 122, 40);
            btnMusteriSiparis.Cursor = Cursors.Hand;
            btnMusteriSiparis.FlatAppearance.BorderSize = 0;
            btnMusteriSiparis.FlatAppearance.MouseOverBackColor = Color.FromArgb(170, 100, 28);
            btnMusteriSiparis.FlatStyle = FlatStyle.Flat;
            btnMusteriSiparis.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnMusteriSiparis.ForeColor = Color.White;
            btnMusteriSiparis.Location = new Point(32, 492);
            btnMusteriSiparis.Name = "btnMusteriSiparis";
            btnMusteriSiparis.Size = new Size(456, 56);
            btnMusteriSiparis.TabIndex = 3;
            btnMusteriSiparis.Text = "MENÜYÜ GÖR VE SİPARİŞ VER  →";
            btnMusteriSiparis.UseVisualStyleBackColor = false;
            btnMusteriSiparis.Click += btnMusteriSiparis_Click;
            // 
            // pnlSag
            // 
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(btnCikis);
            pnlSag.Controls.Add(btnGirisYap);
            pnlSag.Controls.Add(chkSifreGoster);
            pnlSag.Controls.Add(txtSifre);
            pnlSag.Controls.Add(lblSifre);
            pnlSag.Controls.Add(txtKullaniciAdi);
            pnlSag.Controls.Add(lblKullaniciAdi);
            pnlSag.Controls.Add(lblGirisBaslik);
            pnlSag.Dock = DockStyle.Fill;
            pnlSag.Location = new Point(520, 0);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new Size(440, 580);
            pnlSag.TabIndex = 1;
            // 
            // lblGirisBaslik
            // 
            lblGirisBaslik.AutoSize = true;
            lblGirisBaslik.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblGirisBaslik.ForeColor = Color.FromArgb(29, 25, 22);
            lblGirisBaslik.Location = new Point(48, 96);
            lblGirisBaslik.Name = "lblGirisBaslik";
            lblGirisBaslik.Size = new Size(276, 31);
            lblGirisBaslik.TabIndex = 0;
            lblGirisBaslik.Text = "Admin & Personel Girişi";
            lblGirisBaslik.UseMnemonic = false;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Color.FromArgb(60, 52, 46);
            lblKullaniciAdi.Location = new Point(50, 166);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(92, 17);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.FromArgb(249, 247, 244);
            txtKullaniciAdi.BorderStyle = BorderStyle.FixedSingle;
            txtKullaniciAdi.Font = new Font("Segoe UI", 11F);
            txtKullaniciAdi.ForeColor = Color.FromArgb(29, 25, 22);
            txtKullaniciAdi.Location = new Point(50, 192);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.PlaceholderText = "Kullanıcı adınız";
            txtKullaniciAdi.Size = new Size(340, 27);
            txtKullaniciAdi.TabIndex = 2;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSifre.ForeColor = Color.FromArgb(60, 52, 46);
            lblSifre.Location = new Point(50, 246);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(41, 17);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.FromArgb(249, 247, 244);
            txtSifre.BorderStyle = BorderStyle.FixedSingle;
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.ForeColor = Color.FromArgb(29, 25, 22);
            txtSifre.Location = new Point(50, 272);
            txtSifre.Name = "txtSifre";
            txtSifre.PlaceholderText = "Şifreniz";
            txtSifre.Size = new Size(340, 27);
            txtSifre.TabIndex = 4;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // chkSifreGoster
            // 
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.Cursor = Cursors.Hand;
            chkSifreGoster.Font = new Font("Segoe UI", 9F);
            chkSifreGoster.ForeColor = Color.FromArgb(105, 95, 86);
            chkSifreGoster.Location = new Point(50, 314);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Size = new Size(105, 19);
            chkSifreGoster.TabIndex = 5;
            chkSifreGoster.Text = "Şifreyi göster";
            chkSifreGoster.UseVisualStyleBackColor = true;
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.FromArgb(29, 25, 22);
            btnGirisYap.Cursor = Cursors.Hand;
            btnGirisYap.FlatAppearance.BorderSize = 0;
            btnGirisYap.FlatAppearance.MouseOverBackColor = Color.FromArgb(58, 48, 40);
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.Location = new Point(50, 366);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(340, 48);
            btnGirisYap.TabIndex = 6;
            btnGirisYap.Text = "Giriş Yap";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.White;
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.FlatAppearance.BorderColor = Color.FromArgb(190, 60, 54);
            btnCikis.FlatAppearance.BorderSize = 1;
            btnCikis.FlatAppearance.MouseOverBackColor = Color.FromArgb(253, 240, 240);
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCikis.ForeColor = Color.FromArgb(190, 60, 54);
            btnCikis.Location = new Point(50, 428);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(340, 42);
            btnCikis.TabIndex = 7;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // FrmHosgeldiniz
            // 
            AcceptButton = btnGirisYap;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(960, 580);
            Controls.Add(pnlSag);
            Controls.Add(pnlSol);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmHosgeldiniz";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OZ RESTAURANT";
            Load += FrmHosgeldiniz_Load;
            pnlSol.ResumeLayout(false);
            pnlSol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHero).EndInit();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSol;
        private PictureBox picHero;
        private PictureBox picLogo;
        private Label lblMarka;
        private Button btnMusteriSiparis;
        private Panel pnlSag;
        private Label lblGirisBaslik;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private CheckBox chkSifreGoster;
        private Button btnGirisYap;
        private Button btnCikis;
    }
}
