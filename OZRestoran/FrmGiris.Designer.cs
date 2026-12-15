namespace OZRestoran
{
    partial class FrmGiris
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlUst = new Panel();
            lblBaslik = new Label();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            chkSifreGoster = new CheckBox();
            btnGirisYap = new Button();
            btnIptal = new Button();
            pnlUst.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(29, 25, 22);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(440, 64);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(245, 236, 222);
            lblBaslik.Location = new Point(24, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(320, 24);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "OZ RESTAURANT — YETKİLİ GİRİŞİ";
            lblBaslik.UseMnemonic = false;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Color.FromArgb(40, 34, 30);
            lblKullaniciAdi.Location = new Point(36, 92);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(88, 17);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.FromArgb(247, 247, 247);
            txtKullaniciAdi.BorderStyle = BorderStyle.FixedSingle;
            txtKullaniciAdi.Font = new Font("Segoe UI", 11F);
            txtKullaniciAdi.Location = new Point(36, 114);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.PlaceholderText = "Kullanıcı adınız";
            txtKullaniciAdi.Size = new Size(368, 27);
            txtKullaniciAdi.TabIndex = 2;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSifre.ForeColor = Color.FromArgb(40, 34, 30);
            lblSifre.Location = new Point(36, 162);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(37, 17);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.FromArgb(247, 247, 247);
            txtSifre.BorderStyle = BorderStyle.FixedSingle;
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.Location = new Point(36, 184);
            txtSifre.Name = "txtSifre";
            txtSifre.PlaceholderText = "Şifreniz";
            txtSifre.Size = new Size(368, 27);
            txtSifre.TabIndex = 4;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // chkSifreGoster
            // 
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.Cursor = Cursors.Hand;
            chkSifreGoster.Font = new Font("Segoe UI", 9F);
            chkSifreGoster.ForeColor = Color.FromArgb(100, 92, 84);
            chkSifreGoster.Location = new Point(36, 222);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Size = new Size(99, 19);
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
            btnGirisYap.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 44, 38);
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.Location = new Point(36, 266);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(368, 46);
            btnGirisYap.TabIndex = 6;
            btnGirisYap.Text = "Giriş Yap";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // btnIptal
            // 
            btnIptal.BackColor = Color.White;
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.FlatAppearance.BorderColor = Color.FromArgb(190, 180, 168);
            btnIptal.FlatAppearance.BorderSize = 1;
            btnIptal.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 240, 234);
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIptal.ForeColor = Color.FromArgb(60, 52, 46);
            btnIptal.Location = new Point(36, 324);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(368, 42);
            btnIptal.TabIndex = 7;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // FrmGiris
            // 
            AcceptButton = btnGirisYap;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnIptal;
            ClientSize = new Size(440, 396);
            Controls.Add(btnIptal);
            Controls.Add(btnGirisYap);
            Controls.Add(chkSifreGoster);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterParent;
            Text = "OZ RESTAURANT — Yetkili Girişi";
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private CheckBox chkSifreGoster;
        private Button btnGirisYap;
        private Button btnIptal;
    }
}
