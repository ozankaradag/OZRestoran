namespace OZRestoran
{
    partial class FrmOdeme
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
            pnlOzet = new Panel();
            lblSiparisBilgi = new Label();
            lblTutar = new Label();
            lblSecimBaslik = new Label();
            btnNakit = new Button();
            btnKart = new Button();
            lblYonlendirme = new Label();
            pnlKart = new Panel();
            lblKartSahibi = new Label();
            txtKartSahibi = new TextBox();
            lblKartNo = new Label();
            mtxtKartNo = new MaskedTextBox();
            lblSonKullanma = new Label();
            mtxtSonKullanma = new MaskedTextBox();
            lblCvv = new Label();
            mtxtCvv = new MaskedTextBox();
            btnKartOnayla = new Button();
            btnIptal = new Button();
            pnlUst.SuspendLayout();
            pnlOzet.SuspendLayout();
            pnlKart.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(29, 25, 22);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(540, 64);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Georgia", 13.5F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(22, 19);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(288, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "OZ RESTAURANT — ÖDEME AL";
            lblBaslik.UseMnemonic = false;
            // 
            // pnlOzet
            // 
            pnlOzet.BackColor = Color.White;
            pnlOzet.BorderStyle = BorderStyle.FixedSingle;
            pnlOzet.Controls.Add(lblTutar);
            pnlOzet.Controls.Add(lblSiparisBilgi);
            pnlOzet.Location = new Point(24, 82);
            pnlOzet.Name = "pnlOzet";
            pnlOzet.Size = new Size(492, 86);
            pnlOzet.TabIndex = 1;
            // 
            // lblSiparisBilgi
            // 
            lblSiparisBilgi.AutoSize = true;
            lblSiparisBilgi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSiparisBilgi.ForeColor = Color.FromArgb(90, 80, 72);
            lblSiparisBilgi.Location = new Point(16, 12);
            lblSiparisBilgi.Name = "lblSiparisBilgi";
            lblSiparisBilgi.Size = new Size(135, 19);
            lblSiparisBilgi.TabIndex = 0;
            lblSiparisBilgi.Text = "Sipariş #1  •  Masa 1";
            // 
            // lblTutar
            // 
            lblTutar.AutoSize = true;
            lblTutar.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTutar.ForeColor = Color.FromArgb(200, 122, 40);
            lblTutar.Location = new Point(14, 36);
            lblTutar.Name = "lblTutar";
            lblTutar.Size = new Size(104, 37);
            lblTutar.TabIndex = 1;
            lblTutar.Text = "0,00 ₺";
            // 
            // lblSecimBaslik
            // 
            lblSecimBaslik.AutoSize = true;
            lblSecimBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSecimBaslik.ForeColor = Color.FromArgb(29, 25, 22);
            lblSecimBaslik.Location = new Point(24, 182);
            lblSecimBaslik.Name = "lblSecimBaslik";
            lblSecimBaslik.Size = new Size(146, 19);
            lblSecimBaslik.TabIndex = 2;
            lblSecimBaslik.Text = "Ödeme Yöntemi Seçin";
            // 
            // btnNakit
            // 
            btnNakit.BackColor = Color.FromArgb(46, 125, 75);
            btnNakit.Cursor = Cursors.Hand;
            btnNakit.FlatAppearance.BorderSize = 0;
            btnNakit.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 102, 60);
            btnNakit.FlatStyle = FlatStyle.Flat;
            btnNakit.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNakit.ForeColor = Color.White;
            btnNakit.Location = new Point(24, 208);
            btnNakit.Name = "btnNakit";
            btnNakit.Size = new Size(236, 52);
            btnNakit.TabIndex = 3;
            btnNakit.Text = "NAKİT ÖDEME";
            btnNakit.UseVisualStyleBackColor = false;
            btnNakit.Click += btnNakit_Click;
            // 
            // btnKart
            // 
            btnKart.BackColor = Color.FromArgb(200, 122, 40);
            btnKart.Cursor = Cursors.Hand;
            btnKart.FlatAppearance.BorderSize = 0;
            btnKart.FlatAppearance.MouseOverBackColor = Color.FromArgb(170, 100, 28);
            btnKart.FlatStyle = FlatStyle.Flat;
            btnKart.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnKart.ForeColor = Color.White;
            btnKart.Location = new Point(280, 208);
            btnKart.Name = "btnKart";
            btnKart.Size = new Size(236, 52);
            btnKart.TabIndex = 4;
            btnKart.Text = "POS / KREDİ KARTI";
            btnKart.UseVisualStyleBackColor = false;
            btnKart.Click += btnKart_Click;
            // 
            // lblYonlendirme
            // 
            lblYonlendirme.Font = new Font("Segoe UI", 10F);
            lblYonlendirme.ForeColor = Color.FromArgb(110, 100, 91);
            lblYonlendirme.Location = new Point(24, 290);
            lblYonlendirme.Name = "lblYonlendirme";
            lblYonlendirme.Size = new Size(492, 64);
            lblYonlendirme.TabIndex = 5;
            lblYonlendirme.Text = "Nakit seçiminde ödeme hemen tamamlanır.\r\nPOS / Kredi Kartı seçiminde aşağıda kart bilgileri açılır.";
            lblYonlendirme.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlKart
            // 
            pnlKart.BackColor = Color.White;
            pnlKart.BorderStyle = BorderStyle.FixedSingle;
            pnlKart.Controls.Add(btnKartOnayla);
            pnlKart.Controls.Add(mtxtCvv);
            pnlKart.Controls.Add(lblCvv);
            pnlKart.Controls.Add(mtxtSonKullanma);
            pnlKart.Controls.Add(lblSonKullanma);
            pnlKart.Controls.Add(mtxtKartNo);
            pnlKart.Controls.Add(lblKartNo);
            pnlKart.Controls.Add(txtKartSahibi);
            pnlKart.Controls.Add(lblKartSahibi);
            pnlKart.Location = new Point(24, 274);
            pnlKart.Name = "pnlKart";
            pnlKart.Size = new Size(492, 260);
            pnlKart.TabIndex = 6;
            pnlKart.Visible = false;
            // 
            // lblKartSahibi
            // 
            lblKartSahibi.AutoSize = true;
            lblKartSahibi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKartSahibi.ForeColor = Color.FromArgb(40, 34, 30);
            lblKartSahibi.Location = new Point(20, 14);
            lblKartSahibi.Name = "lblKartSahibi";
            lblKartSahibi.Size = new Size(125, 15);
            lblKartSahibi.TabIndex = 0;
            lblKartSahibi.Text = "Kart Üzerindeki İsim";
            // 
            // txtKartSahibi
            // 
            txtKartSahibi.BackColor = Color.FromArgb(247, 247, 247);
            txtKartSahibi.BorderStyle = BorderStyle.FixedSingle;
            txtKartSahibi.Font = new Font("Segoe UI", 10.5F);
            txtKartSahibi.Location = new Point(20, 34);
            txtKartSahibi.Name = "txtKartSahibi";
            txtKartSahibi.PlaceholderText = "Ad Soyad";
            txtKartSahibi.Size = new Size(450, 27);
            txtKartSahibi.TabIndex = 1;
            // 
            // lblKartNo
            // 
            lblKartNo.AutoSize = true;
            lblKartNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKartNo.ForeColor = Color.FromArgb(40, 34, 30);
            lblKartNo.Location = new Point(20, 72);
            lblKartNo.Name = "lblKartNo";
            lblKartNo.Size = new Size(92, 15);
            lblKartNo.TabIndex = 2;
            lblKartNo.Text = "Kart Numarası";
            // 
            // mtxtKartNo
            // 
            mtxtKartNo.BackColor = Color.FromArgb(247, 247, 247);
            mtxtKartNo.BorderStyle = BorderStyle.FixedSingle;
            mtxtKartNo.Font = new Font("Consolas", 11F);
            mtxtKartNo.Location = new Point(20, 92);
            mtxtKartNo.Mask = "0000 0000 0000 0000";
            mtxtKartNo.Name = "mtxtKartNo";
            mtxtKartNo.Size = new Size(450, 27);
            mtxtKartNo.TabIndex = 3;
            // 
            // lblSonKullanma
            // 
            lblSonKullanma.AutoSize = true;
            lblSonKullanma.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSonKullanma.ForeColor = Color.FromArgb(40, 34, 30);
            lblSonKullanma.Location = new Point(20, 130);
            lblSonKullanma.Name = "lblSonKullanma";
            lblSonKullanma.Size = new Size(135, 15);
            lblSonKullanma.TabIndex = 4;
            lblSonKullanma.Text = "Son Kullanma (AA/YY)";
            // 
            // mtxtSonKullanma
            // 
            mtxtSonKullanma.BackColor = Color.FromArgb(247, 247, 247);
            mtxtSonKullanma.BorderStyle = BorderStyle.FixedSingle;
            mtxtSonKullanma.Font = new Font("Consolas", 11F);
            mtxtSonKullanma.Location = new Point(20, 150);
            mtxtSonKullanma.Mask = "00/00";
            mtxtSonKullanma.Name = "mtxtSonKullanma";
            mtxtSonKullanma.Size = new Size(210, 27);
            mtxtSonKullanma.TabIndex = 5;
            // 
            // lblCvv
            // 
            lblCvv.AutoSize = true;
            lblCvv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCvv.ForeColor = Color.FromArgb(40, 34, 30);
            lblCvv.Location = new Point(260, 130);
            lblCvv.Name = "lblCvv";
            lblCvv.Size = new Size(32, 15);
            lblCvv.TabIndex = 6;
            lblCvv.Text = "CVV";
            // 
            // mtxtCvv
            // 
            mtxtCvv.BackColor = Color.FromArgb(247, 247, 247);
            mtxtCvv.BorderStyle = BorderStyle.FixedSingle;
            mtxtCvv.Font = new Font("Consolas", 11F);
            mtxtCvv.Location = new Point(260, 150);
            mtxtCvv.Mask = "000";
            mtxtCvv.Name = "mtxtCvv";
            mtxtCvv.Size = new Size(210, 27);
            mtxtCvv.TabIndex = 7;
            // 
            // btnKartOnayla
            // 
            btnKartOnayla.BackColor = Color.FromArgb(46, 125, 75);
            btnKartOnayla.Cursor = Cursors.Hand;
            btnKartOnayla.FlatAppearance.BorderSize = 0;
            btnKartOnayla.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 102, 60);
            btnKartOnayla.FlatStyle = FlatStyle.Flat;
            btnKartOnayla.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKartOnayla.ForeColor = Color.White;
            btnKartOnayla.Location = new Point(20, 198);
            btnKartOnayla.Name = "btnKartOnayla";
            btnKartOnayla.Size = new Size(450, 44);
            btnKartOnayla.TabIndex = 8;
            btnKartOnayla.Text = "KARTLA ÖDE — SİPARİŞİ BİTİR";
            btnKartOnayla.UseVisualStyleBackColor = false;
            btnKartOnayla.Click += btnKartOnayla_Click;
            // 
            // btnIptal
            // 
            btnIptal.BackColor = Color.White;
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.FlatAppearance.BorderColor = Color.FromArgb(190, 180, 168);
            btnIptal.FlatAppearance.BorderSize = 1;
            btnIptal.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 240, 234);
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnIptal.ForeColor = Color.FromArgb(60, 52, 46);
            btnIptal.Location = new Point(406, 544);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(110, 34);
            btnIptal.TabIndex = 7;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // FrmOdeme
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(250, 247, 242);
            ClientSize = new Size(540, 590);
            Controls.Add(btnIptal);
            Controls.Add(pnlKart);
            Controls.Add(lblYonlendirme);
            Controls.Add(btnKart);
            Controls.Add(btnNakit);
            Controls.Add(lblSecimBaslik);
            Controls.Add(pnlOzet);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmOdeme";
            StartPosition = FormStartPosition.CenterParent;
            Text = "OZ RESTAURANT — Ödeme";
            Load += FrmOdeme_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlOzet.ResumeLayout(false);
            pnlOzet.PerformLayout();
            pnlKart.ResumeLayout(false);
            pnlKart.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Panel pnlOzet;
        private Label lblSiparisBilgi;
        private Label lblTutar;
        private Label lblSecimBaslik;
        private Button btnNakit;
        private Button btnKart;
        private Label lblYonlendirme;
        private Panel pnlKart;
        private Label lblKartSahibi;
        private TextBox txtKartSahibi;
        private Label lblKartNo;
        private MaskedTextBox mtxtKartNo;
        private Label lblSonKullanma;
        private MaskedTextBox mtxtSonKullanma;
        private Label lblCvv;
        private MaskedTextBox mtxtCvv;
        private Button btnKartOnayla;
        private Button btnIptal;
    }
}
