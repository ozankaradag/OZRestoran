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
            btnPosQr = new Button();
            lblYonlendirme = new Label();
            pnlQr = new Panel();
            picQr = new PictureBox();
            lblQrAciklama = new Label();
            btnQrOnayla = new Button();
            btnIptal = new Button();
            pnlUst.SuspendLayout();
            pnlOzet.SuspendLayout();
            pnlQr.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQr).BeginInit();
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
            // btnPosQr
            // 
            btnPosQr.BackColor = Color.FromArgb(200, 122, 40);
            btnPosQr.Cursor = Cursors.Hand;
            btnPosQr.FlatAppearance.BorderSize = 0;
            btnPosQr.FlatAppearance.MouseOverBackColor = Color.FromArgb(170, 100, 28);
            btnPosQr.FlatStyle = FlatStyle.Flat;
            btnPosQr.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnPosQr.ForeColor = Color.White;
            btnPosQr.Location = new Point(280, 208);
            btnPosQr.Name = "btnPosQr";
            btnPosQr.Size = new Size(236, 52);
            btnPosQr.TabIndex = 4;
            btnPosQr.Text = "POS MAKİNESİ / QR";
            btnPosQr.UseVisualStyleBackColor = false;
            btnPosQr.Click += btnPosQr_Click;
            // 
            // lblYonlendirme
            // 
            lblYonlendirme.Font = new Font("Segoe UI", 10F);
            lblYonlendirme.ForeColor = Color.FromArgb(110, 100, 91);
            lblYonlendirme.Location = new Point(24, 290);
            lblYonlendirme.Name = "lblYonlendirme";
            lblYonlendirme.Size = new Size(492, 64);
            lblYonlendirme.TabIndex = 5;
            lblYonlendirme.Text = "Nakit seçiminde ödeme hemen tamamlanır.\r\nPOS Makinesi / QR seçiminde aşağıda QR kod açılır.";
            lblYonlendirme.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlQr
            // 
            pnlQr.BackColor = Color.White;
            pnlQr.BorderStyle = BorderStyle.FixedSingle;
            pnlQr.Controls.Add(btnQrOnayla);
            pnlQr.Controls.Add(lblQrAciklama);
            pnlQr.Controls.Add(picQr);
            pnlQr.Location = new Point(24, 274);
            pnlQr.Name = "pnlQr";
            pnlQr.Size = new Size(492, 260);
            pnlQr.TabIndex = 6;
            pnlQr.Visible = false;
            // 
            // picQr
            // 
            picQr.Location = new Point(161, 12);
            picQr.Name = "picQr";
            picQr.Size = new Size(170, 170);
            picQr.SizeMode = PictureBoxSizeMode.Zoom;
            picQr.TabIndex = 0;
            picQr.TabStop = false;
            // 
            // lblQrAciklama
            // 
            lblQrAciklama.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblQrAciklama.ForeColor = Color.FromArgb(29, 25, 22);
            lblQrAciklama.Location = new Point(12, 186);
            lblQrAciklama.Name = "lblQrAciklama";
            lblQrAciklama.Size = new Size(468, 22);
            lblQrAciklama.TabIndex = 1;
            lblQrAciklama.Text = "QR kodu okutun, ödeme onaylanınca butona basın";
            lblQrAciklama.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnQrOnayla
            // 
            btnQrOnayla.BackColor = Color.FromArgb(46, 125, 75);
            btnQrOnayla.Cursor = Cursors.Hand;
            btnQrOnayla.FlatAppearance.BorderSize = 0;
            btnQrOnayla.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 102, 60);
            btnQrOnayla.FlatStyle = FlatStyle.Flat;
            btnQrOnayla.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQrOnayla.ForeColor = Color.White;
            btnQrOnayla.Location = new Point(46, 212);
            btnQrOnayla.Name = "btnQrOnayla";
            btnQrOnayla.Size = new Size(400, 38);
            btnQrOnayla.TabIndex = 2;
            btnQrOnayla.Text = "ÖDEME ALINDI — SİPARİŞİ BİTİR";
            btnQrOnayla.UseVisualStyleBackColor = false;
            btnQrOnayla.Click += btnQrOnayla_Click;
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
            Controls.Add(pnlQr);
            Controls.Add(lblYonlendirme);
            Controls.Add(btnPosQr);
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
            pnlQr.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picQr).EndInit();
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
        private Button btnPosQr;
        private Label lblYonlendirme;
        private Panel pnlQr;
        private PictureBox picQr;
        private Label lblQrAciklama;
        private Button btnQrOnayla;
        private Button btnIptal;
    }
}
