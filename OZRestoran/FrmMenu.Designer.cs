namespace OZRestoran
{
    partial class FrmMenu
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlUst = new Panel();
            btnAnaSayfa = new Button();
            btnSiparisVer = new Button();
            lblBaslik = new Label();
            picLogo = new PictureBox();
            pnlKategoriler = new Panel();
            btnKatSogukIcecek = new Button();
            btnKatSicakIcecek = new Button();
            btnKatTatli = new Button();
            btnKatAtistirmalik = new Button();
            btnKatIzgara = new Button();
            btnKatAnaYemek = new Button();
            btnKatCorba = new Button();
            lblKategoriler = new Label();
            pnlIcerik = new Panel();
            dgvUrunler = new DataGridView();
            lblKategoriBaslik = new Label();
            picKategori = new PictureBox();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlKategoriler.SuspendLayout();
            pnlIcerik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picKategori).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(29, 25, 22);
            pnlUst.Controls.Add(btnAnaSayfa);
            pnlUst.Controls.Add(btnSiparisVer);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(picLogo);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1060, 70);
            pnlUst.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.FromArgb(29, 25, 22);
            picLogo.Location = new Point(22, 11);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(48, 48);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Georgia", 15.5F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(245, 236, 222);
            lblBaslik.Location = new Point(82, 21);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(315, 25);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "OZ RESTAURANT — MENÜ";
            lblBaslik.UseMnemonic = false;
            // 
            // btnSiparisVer
            // 
            btnSiparisVer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSiparisVer.BackColor = Color.FromArgb(200, 122, 40);
            btnSiparisVer.Cursor = Cursors.Hand;
            btnSiparisVer.FlatAppearance.BorderSize = 0;
            btnSiparisVer.FlatAppearance.MouseOverBackColor = Color.FromArgb(170, 100, 28);
            btnSiparisVer.FlatStyle = FlatStyle.Flat;
            btnSiparisVer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSiparisVer.ForeColor = Color.White;
            btnSiparisVer.Location = new Point(732, 14);
            btnSiparisVer.Name = "btnSiparisVer";
            btnSiparisVer.Size = new Size(184, 42);
            btnSiparisVer.TabIndex = 2;
            btnSiparisVer.Text = "SİPARİŞ VER  →";
            btnSiparisVer.UseVisualStyleBackColor = false;
            btnSiparisVer.Click += btnSiparisVer_Click;
            // 
            // btnAnaSayfa
            // 
            btnAnaSayfa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAnaSayfa.BackColor = Color.FromArgb(29, 25, 22);
            btnAnaSayfa.Cursor = Cursors.Hand;
            btnAnaSayfa.FlatAppearance.BorderColor = Color.FromArgb(120, 105, 92);
            btnAnaSayfa.FlatAppearance.BorderSize = 1;
            btnAnaSayfa.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 45, 39);
            btnAnaSayfa.FlatStyle = FlatStyle.Flat;
            btnAnaSayfa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAnaSayfa.ForeColor = Color.FromArgb(245, 236, 222);
            btnAnaSayfa.Location = new Point(928, 14);
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.Size = new Size(112, 42);
            btnAnaSayfa.TabIndex = 3;
            btnAnaSayfa.Text = "← Ana Sayfa";
            btnAnaSayfa.UseVisualStyleBackColor = false;
            btnAnaSayfa.Click += btnAnaSayfa_Click;
            // 
            // pnlKategoriler
            // 
            pnlKategoriler.BackColor = Color.FromArgb(37, 32, 28);
            pnlKategoriler.Controls.Add(btnKatSogukIcecek);
            pnlKategoriler.Controls.Add(btnKatSicakIcecek);
            pnlKategoriler.Controls.Add(btnKatTatli);
            pnlKategoriler.Controls.Add(btnKatAtistirmalik);
            pnlKategoriler.Controls.Add(btnKatIzgara);
            pnlKategoriler.Controls.Add(btnKatAnaYemek);
            pnlKategoriler.Controls.Add(btnKatCorba);
            pnlKategoriler.Controls.Add(lblKategoriler);
            pnlKategoriler.Dock = DockStyle.Left;
            pnlKategoriler.Location = new Point(0, 70);
            pnlKategoriler.Name = "pnlKategoriler";
            pnlKategoriler.Size = new Size(230, 570);
            pnlKategoriler.TabIndex = 1;
            // 
            // lblKategoriler
            // 
            lblKategoriler.AutoSize = true;
            lblKategoriler.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKategoriler.ForeColor = Color.FromArgb(200, 122, 40);
            lblKategoriler.Location = new Point(20, 20);
            lblKategoriler.Name = "lblKategoriler";
            lblKategoriler.Size = new Size(102, 17);
            lblKategoriler.TabIndex = 0;
            lblKategoriler.Text = "KATEGORİLER";
            // 
            // btnKatCorba
            // 
            btnKatCorba.BackColor = Color.FromArgb(48, 42, 37);
            btnKatCorba.Cursor = Cursors.Hand;
            btnKatCorba.FlatAppearance.BorderSize = 0;
            btnKatCorba.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 60, 50);
            btnKatCorba.FlatStyle = FlatStyle.Flat;
            btnKatCorba.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnKatCorba.ForeColor = Color.FromArgb(240, 232, 220);
            btnKatCorba.Location = new Point(16, 52);
            btnKatCorba.Name = "btnKatCorba";
            btnKatCorba.Padding = new Padding(14, 0, 0, 0);
            btnKatCorba.Size = new Size(198, 46);
            btnKatCorba.TabIndex = 1;
            btnKatCorba.Text = "Çorbalar";
            btnKatCorba.TextAlign = ContentAlignment.MiddleLeft;
            btnKatCorba.UseVisualStyleBackColor = false;
            btnKatCorba.Click += KategoriButonu_Click;
            // 
            // btnKatAnaYemek
            // 
            btnKatAnaYemek.BackColor = Color.FromArgb(48, 42, 37);
            btnKatAnaYemek.Cursor = Cursors.Hand;
            btnKatAnaYemek.FlatAppearance.BorderSize = 0;
            btnKatAnaYemek.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 60, 50);
            btnKatAnaYemek.FlatStyle = FlatStyle.Flat;
            btnKatAnaYemek.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnKatAnaYemek.ForeColor = Color.FromArgb(240, 232, 220);
            btnKatAnaYemek.Location = new Point(16, 108);
            btnKatAnaYemek.Name = "btnKatAnaYemek";
            btnKatAnaYemek.Padding = new Padding(14, 0, 0, 0);
            btnKatAnaYemek.Size = new Size(198, 46);
            btnKatAnaYemek.TabIndex = 2;
            btnKatAnaYemek.Text = "Ana Yemekler";
            btnKatAnaYemek.TextAlign = ContentAlignment.MiddleLeft;
            btnKatAnaYemek.UseVisualStyleBackColor = false;
            btnKatAnaYemek.Click += KategoriButonu_Click;
            // 
            // btnKatIzgara
            // 
            btnKatIzgara.BackColor = Color.FromArgb(48, 42, 37);
            btnKatIzgara.Cursor = Cursors.Hand;
            btnKatIzgara.FlatAppearance.BorderSize = 0;
            btnKatIzgara.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 60, 50);
            btnKatIzgara.FlatStyle = FlatStyle.Flat;
            btnKatIzgara.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnKatIzgara.ForeColor = Color.FromArgb(240, 232, 220);
            btnKatIzgara.Location = new Point(16, 164);
            btnKatIzgara.Name = "btnKatIzgara";
            btnKatIzgara.Padding = new Padding(14, 0, 0, 0);
            btnKatIzgara.Size = new Size(198, 46);
            btnKatIzgara.TabIndex = 3;
            btnKatIzgara.Text = "Izgaralar";
            btnKatIzgara.TextAlign = ContentAlignment.MiddleLeft;
            btnKatIzgara.UseVisualStyleBackColor = false;
            btnKatIzgara.Click += KategoriButonu_Click;
            // 
            // btnKatAtistirmalik
            // 
            btnKatAtistirmalik.BackColor = Color.FromArgb(48, 42, 37);
            btnKatAtistirmalik.Cursor = Cursors.Hand;
            btnKatAtistirmalik.FlatAppearance.BorderSize = 0;
            btnKatAtistirmalik.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 60, 50);
            btnKatAtistirmalik.FlatStyle = FlatStyle.Flat;
            btnKatAtistirmalik.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnKatAtistirmalik.ForeColor = Color.FromArgb(240, 232, 220);
            btnKatAtistirmalik.Location = new Point(16, 220);
            btnKatAtistirmalik.Name = "btnKatAtistirmalik";
            btnKatAtistirmalik.Padding = new Padding(14, 0, 0, 0);
            btnKatAtistirmalik.Size = new Size(198, 46);
            btnKatAtistirmalik.TabIndex = 4;
            btnKatAtistirmalik.Text = "Atıştırmalıklar";
            btnKatAtistirmalik.TextAlign = ContentAlignment.MiddleLeft;
            btnKatAtistirmalik.UseVisualStyleBackColor = false;
            btnKatAtistirmalik.Click += KategoriButonu_Click;
            // 
            // btnKatTatli
            // 
            btnKatTatli.BackColor = Color.FromArgb(48, 42, 37);
            btnKatTatli.Cursor = Cursors.Hand;
            btnKatTatli.FlatAppearance.BorderSize = 0;
            btnKatTatli.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 60, 50);
            btnKatTatli.FlatStyle = FlatStyle.Flat;
            btnKatTatli.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnKatTatli.ForeColor = Color.FromArgb(240, 232, 220);
            btnKatTatli.Location = new Point(16, 276);
            btnKatTatli.Name = "btnKatTatli";
            btnKatTatli.Padding = new Padding(14, 0, 0, 0);
            btnKatTatli.Size = new Size(198, 46);
            btnKatTatli.TabIndex = 5;
            btnKatTatli.Text = "Tatlılar";
            btnKatTatli.TextAlign = ContentAlignment.MiddleLeft;
            btnKatTatli.UseVisualStyleBackColor = false;
            btnKatTatli.Click += KategoriButonu_Click;
            // 
            // btnKatSicakIcecek
            // 
            btnKatSicakIcecek.BackColor = Color.FromArgb(48, 42, 37);
            btnKatSicakIcecek.Cursor = Cursors.Hand;
            btnKatSicakIcecek.FlatAppearance.BorderSize = 0;
            btnKatSicakIcecek.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 60, 50);
            btnKatSicakIcecek.FlatStyle = FlatStyle.Flat;
            btnKatSicakIcecek.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnKatSicakIcecek.ForeColor = Color.FromArgb(240, 232, 220);
            btnKatSicakIcecek.Location = new Point(16, 332);
            btnKatSicakIcecek.Name = "btnKatSicakIcecek";
            btnKatSicakIcecek.Padding = new Padding(14, 0, 0, 0);
            btnKatSicakIcecek.Size = new Size(198, 46);
            btnKatSicakIcecek.TabIndex = 6;
            btnKatSicakIcecek.Text = "Sıcak İçecekler";
            btnKatSicakIcecek.TextAlign = ContentAlignment.MiddleLeft;
            btnKatSicakIcecek.UseVisualStyleBackColor = false;
            btnKatSicakIcecek.Click += KategoriButonu_Click;
            // 
            // btnKatSogukIcecek
            // 
            btnKatSogukIcecek.BackColor = Color.FromArgb(48, 42, 37);
            btnKatSogukIcecek.Cursor = Cursors.Hand;
            btnKatSogukIcecek.FlatAppearance.BorderSize = 0;
            btnKatSogukIcecek.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 60, 50);
            btnKatSogukIcecek.FlatStyle = FlatStyle.Flat;
            btnKatSogukIcecek.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnKatSogukIcecek.ForeColor = Color.FromArgb(240, 232, 220);
            btnKatSogukIcecek.Location = new Point(16, 388);
            btnKatSogukIcecek.Name = "btnKatSogukIcecek";
            btnKatSogukIcecek.Padding = new Padding(14, 0, 0, 0);
            btnKatSogukIcecek.Size = new Size(198, 46);
            btnKatSogukIcecek.TabIndex = 7;
            btnKatSogukIcecek.Text = "Soğuk İçecekler";
            btnKatSogukIcecek.TextAlign = ContentAlignment.MiddleLeft;
            btnKatSogukIcecek.UseVisualStyleBackColor = false;
            btnKatSogukIcecek.Click += KategoriButonu_Click;
            // 
            // pnlIcerik
            // 
            pnlIcerik.BackColor = Color.White;
            pnlIcerik.Controls.Add(dgvUrunler);
            pnlIcerik.Controls.Add(lblKategoriBaslik);
            pnlIcerik.Controls.Add(picKategori);
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Location = new Point(230, 70);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Size = new Size(830, 570);
            pnlIcerik.TabIndex = 2;
            // 
            // picKategori
            // 
            picKategori.BackColor = Color.FromArgb(29, 25, 22);
            picKategori.Location = new Point(24, 18);
            picKategori.Name = "picKategori";
            picKategori.Size = new Size(780, 230);
            picKategori.SizeMode = PictureBoxSizeMode.StretchImage;
            picKategori.TabIndex = 0;
            picKategori.TabStop = false;
            // 
            // lblKategoriBaslik
            // 
            lblKategoriBaslik.AutoSize = true;
            lblKategoriBaslik.Font = new Font("Georgia", 15F, FontStyle.Bold);
            lblKategoriBaslik.ForeColor = Color.FromArgb(29, 25, 22);
            lblKategoriBaslik.Location = new Point(24, 260);
            lblKategoriBaslik.Name = "lblKategoriBaslik";
            lblKategoriBaslik.Size = new Size(116, 25);
            lblKategoriBaslik.TabIndex = 1;
            lblKategoriBaslik.Text = "Çorbalar";
            // 
            // dgvUrunler
            // 
            dgvUrunler.AllowUserToAddRows = false;
            dgvUrunler.AllowUserToDeleteRows = false;
            dgvUrunler.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 247, 242);
            dgvUrunler.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUrunler.BackgroundColor = Color.White;
            dgvUrunler.BorderStyle = BorderStyle.FixedSingle;
            dgvUrunler.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUrunler.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 25, 22);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(245, 236, 222);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(29, 25, 22);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(245, 236, 222);
            dgvUrunler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvUrunler.ColumnHeadersHeight = 42;
            dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(35, 30, 26);
            dataGridViewCellStyle3.Padding = new Padding(8, 4, 8, 4);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 238, 222);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(29, 25, 22);
            dgvUrunler.DefaultCellStyle = dataGridViewCellStyle3;
            dgvUrunler.EnableHeadersVisualStyles = false;
            dgvUrunler.GridColor = Color.FromArgb(232, 226, 218);
            dgvUrunler.Location = new Point(24, 298);
            dgvUrunler.MultiSelect = false;
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.ReadOnly = true;
            dgvUrunler.RowHeadersVisible = false;
            dgvUrunler.RowTemplate.Height = 44;
            dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUrunler.Size = new Size(780, 252);
            dgvUrunler.TabIndex = 2;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1060, 640);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlKategoriler);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OZ RESTAURANT — Menü";
            Load += FrmMenu_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlKategoriler.ResumeLayout(false);
            pnlKategoriler.PerformLayout();
            pnlIcerik.ResumeLayout(false);
            pnlIcerik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            ((System.ComponentModel.ISupportInitialize)picKategori).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private PictureBox picLogo;
        private Label lblBaslik;
        private Button btnSiparisVer;
        private Button btnAnaSayfa;
        private Panel pnlKategoriler;
        private Label lblKategoriler;
        private Button btnKatCorba;
        private Button btnKatAnaYemek;
        private Button btnKatIzgara;
        private Button btnKatAtistirmalik;
        private Button btnKatTatli;
        private Button btnKatSicakIcecek;
        private Button btnKatSogukIcecek;
        private Panel pnlIcerik;
        private PictureBox picKategori;
        private Label lblKategoriBaslik;
        private DataGridView dgvUrunler;
    }
}
