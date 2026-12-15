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
            picHero = new PictureBox();
            pnlSag = new Panel();
            btnYetkiliGiris = new Button();
            btnCikis = new Button();
            btnMusteriSiparis = new Button();
            lblSlogan = new Label();
            lblMarka = new Label();
            picLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picHero).BeginInit();
            pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // picHero
            // 
            picHero.BackColor = Color.FromArgb(29, 25, 22);
            picHero.Dock = DockStyle.Left;
            picHero.Location = new Point(0, 0);
            picHero.Name = "picHero";
            picHero.Size = new Size(500, 580);
            picHero.SizeMode = PictureBoxSizeMode.StretchImage;
            picHero.TabIndex = 0;
            picHero.TabStop = false;
            // 
            // pnlSag
            // 
            pnlSag.BackColor = Color.FromArgb(29, 25, 22);
            pnlSag.Controls.Add(btnYetkiliGiris);
            pnlSag.Controls.Add(btnCikis);
            pnlSag.Controls.Add(btnMusteriSiparis);
            pnlSag.Controls.Add(lblSlogan);
            pnlSag.Controls.Add(lblMarka);
            pnlSag.Controls.Add(picLogo);
            pnlSag.Dock = DockStyle.Fill;
            pnlSag.Location = new Point(500, 0);
            pnlSag.Name = "pnlSag";
            pnlSag.Size = new Size(440, 580);
            pnlSag.TabIndex = 1;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.FromArgb(29, 25, 22);
            picLogo.Location = new Point(172, 108);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(96, 96);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblMarka
            // 
            lblMarka.Font = new Font("Georgia", 22F, FontStyle.Bold);
            lblMarka.ForeColor = Color.FromArgb(245, 236, 222);
            lblMarka.Location = new Point(24, 224);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(392, 42);
            lblMarka.TabIndex = 1;
            lblMarka.Text = "OZ RESTAURANT";
            lblMarka.TextAlign = ContentAlignment.MiddleCenter;
            lblMarka.UseMnemonic = false;
            // 
            // lblSlogan
            // 
            lblSlogan.Font = new Font("Segoe UI", 10.5F);
            lblSlogan.ForeColor = Color.FromArgb(200, 174, 140);
            lblSlogan.Location = new Point(24, 270);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new Size(392, 26);
            lblSlogan.TabIndex = 2;
            lblSlogan.Text = "Hoş Geldiniz  •  Menümüzü Keşfedin";
            lblSlogan.TextAlign = ContentAlignment.MiddleCenter;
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
            btnMusteriSiparis.Location = new Point(44, 336);
            btnMusteriSiparis.Name = "btnMusteriSiparis";
            btnMusteriSiparis.Size = new Size(352, 58);
            btnMusteriSiparis.TabIndex = 3;
            btnMusteriSiparis.Text = "MENÜYÜ GÖR VE SİPARİŞ VER  →";
            btnMusteriSiparis.UseVisualStyleBackColor = false;
            btnMusteriSiparis.Click += btnMusteriSiparis_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(29, 25, 22);
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.FlatAppearance.BorderColor = Color.FromArgb(72, 62, 54);
            btnCikis.FlatAppearance.BorderSize = 1;
            btnCikis.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 40, 35);
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 8.5F);
            btnCikis.ForeColor = Color.FromArgb(156, 142, 128);
            btnCikis.Location = new Point(24, 526);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(88, 32);
            btnCikis.TabIndex = 4;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // btnYetkiliGiris
            // 
            btnYetkiliGiris.BackColor = Color.FromArgb(29, 25, 22);
            btnYetkiliGiris.Cursor = Cursors.Hand;
            btnYetkiliGiris.FlatAppearance.BorderColor = Color.FromArgb(72, 62, 54);
            btnYetkiliGiris.FlatAppearance.BorderSize = 1;
            btnYetkiliGiris.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 40, 35);
            btnYetkiliGiris.FlatStyle = FlatStyle.Flat;
            btnYetkiliGiris.Font = new Font("Segoe UI", 8.5F);
            btnYetkiliGiris.ForeColor = Color.FromArgb(156, 142, 128);
            btnYetkiliGiris.Location = new Point(296, 526);
            btnYetkiliGiris.Name = "btnYetkiliGiris";
            btnYetkiliGiris.Size = new Size(120, 32);
            btnYetkiliGiris.TabIndex = 5;
            btnYetkiliGiris.Text = "Yetkili Girişi";
            btnYetkiliGiris.UseVisualStyleBackColor = false;
            btnYetkiliGiris.Click += btnYetkiliGiris_Click;
            // 
            // FrmHosgeldiniz
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(29, 25, 22);
            ClientSize = new Size(940, 580);
            Controls.Add(pnlSag);
            Controls.Add(picHero);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmHosgeldiniz";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OZ RESTAURANT";
            Load += FrmHosgeldiniz_Load;
            ((System.ComponentModel.ISupportInitialize)picHero).EndInit();
            pnlSag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picHero;
        private Panel pnlSag;
        private PictureBox picLogo;
        private Label lblMarka;
        private Label lblSlogan;
        private Button btnMusteriSiparis;
        private Button btnCikis;
        private Button btnYetkiliGiris;
    }
}
