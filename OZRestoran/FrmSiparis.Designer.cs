namespace OZRestoran
{
    partial class FrmSiparis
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pnlUst = new Panel();
            btnGeri = new Button();
            cmbMasa = new ComboBox();
            lblMasa = new Label();
            lblBaslik = new Label();
            pnlUrunSec = new Panel();
            btnSepeteEkle = new Button();
            nudAdet = new NumericUpDown();
            lblAdet = new Label();
            dgvMenuUrunler = new DataGridView();
            cmbKategori = new ComboBox();
            lblKategori = new Label();
            lblUrunBaslik = new Label();
            pnlSepet = new Panel();
            btnSiparisiOnayla = new Button();
            lblToplamTutar = new Label();
            btnSepetiTemizle = new Button();
            btnUrunCikar = new Button();
            dgvSepet = new DataGridView();
            lblSepetBaslik = new Label();
            pnlUst.SuspendLayout();
            pnlUrunSec.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMenuUrunler).BeginInit();
            pnlSepet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSepet).BeginInit();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(29, 25, 22);
            pnlUst.Controls.Add(btnGeri);
            pnlUst.Controls.Add(cmbMasa);
            pnlUst.Controls.Add(lblMasa);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1060, 70);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Georgia", 15F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(245, 236, 222);
            lblBaslik.Location = new Point(24, 21);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(424, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "OZ RESTAURANT — SİPARİŞ OLUŞTUR";
            lblBaslik.UseMnemonic = false;
            // 
            // lblMasa
            // 
            lblMasa.AutoSize = true;
            lblMasa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMasa.ForeColor = Color.FromArgb(224, 160, 74);
            lblMasa.Location = new Point(648, 25);
            lblMasa.Name = "lblMasa";
            lblMasa.Size = new Size(49, 19);
            lblMasa.TabIndex = 1;
            lblMasa.Text = "Masa:";
            // 
            // cmbMasa
            // 
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            cmbMasa.FormattingEnabled = true;
            cmbMasa.Items.AddRange(new object[] { "Masa 1", "Masa 2", "Masa 3", "Masa 4", "Masa 5", "Masa 6", "Masa 7", "Masa 8", "Masa 9", "Masa 10", "Paket Sipariş" });
            cmbMasa.Location = new Point(704, 20);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(188, 27);
            cmbMasa.TabIndex = 2;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.FromArgb(29, 25, 22);
            btnGeri.Cursor = Cursors.Hand;
            btnGeri.FlatAppearance.BorderColor = Color.FromArgb(120, 105, 92);
            btnGeri.FlatAppearance.BorderSize = 1;
            btnGeri.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 45, 39);
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGeri.ForeColor = Color.FromArgb(245, 236, 222);
            btnGeri.Location = new Point(916, 15);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(120, 40);
            btnGeri.TabIndex = 3;
            btnGeri.Text = "← Geri";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // pnlUrunSec
            // 
            pnlUrunSec.BackColor = Color.White;
            pnlUrunSec.Controls.Add(btnSepeteEkle);
            pnlUrunSec.Controls.Add(nudAdet);
            pnlUrunSec.Controls.Add(lblAdet);
            pnlUrunSec.Controls.Add(dgvMenuUrunler);
            pnlUrunSec.Controls.Add(cmbKategori);
            pnlUrunSec.Controls.Add(lblKategori);
            pnlUrunSec.Controls.Add(lblUrunBaslik);
            pnlUrunSec.Dock = DockStyle.Left;
            pnlUrunSec.Location = new Point(0, 70);
            pnlUrunSec.Name = "pnlUrunSec";
            pnlUrunSec.Size = new Size(480, 570);
            pnlUrunSec.TabIndex = 1;
            // 
            // lblUrunBaslik
            // 
            lblUrunBaslik.AutoSize = true;
            lblUrunBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblUrunBaslik.ForeColor = Color.FromArgb(29, 25, 22);
            lblUrunBaslik.Location = new Point(24, 20);
            lblUrunBaslik.Name = "lblUrunBaslik";
            lblUrunBaslik.Size = new Size(118, 25);
            lblUrunBaslik.TabIndex = 0;
            lblUrunBaslik.Text = "Ürün Seçimi";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKategori.ForeColor = Color.FromArgb(90, 80, 70);
            lblKategori.Location = new Point(24, 62);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(68, 17);
            lblKategori.TabIndex = 1;
            lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Font = new Font("Segoe UI", 10F);
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Çorbalar", "Ana Yemekler", "Izgaralar", "Atıştırmalıklar", "Tatlılar", "Sıcak İçecekler", "Soğuk İçecekler" });
            cmbKategori.Location = new Point(106, 58);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(350, 25);
            cmbKategori.TabIndex = 2;
            cmbKategori.SelectedIndexChanged += cmbKategori_SelectedIndexChanged;
            // 
            // dgvMenuUrunler
            // 
            dgvMenuUrunler.AllowUserToAddRows = false;
            dgvMenuUrunler.AllowUserToDeleteRows = false;
            dgvMenuUrunler.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 247, 242);
            dgvMenuUrunler.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvMenuUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenuUrunler.BackgroundColor = Color.White;
            dgvMenuUrunler.BorderStyle = BorderStyle.FixedSingle;
            dgvMenuUrunler.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMenuUrunler.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 25, 22);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(245, 236, 222);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(29, 25, 22);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(245, 236, 222);
            dgvMenuUrunler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvMenuUrunler.ColumnHeadersHeight = 40;
            dgvMenuUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(35, 30, 26);
            dataGridViewCellStyle3.Padding = new Padding(8, 4, 8, 4);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 238, 222);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(29, 25, 22);
            dgvMenuUrunler.DefaultCellStyle = dataGridViewCellStyle3;
            dgvMenuUrunler.EnableHeadersVisualStyles = false;
            dgvMenuUrunler.GridColor = Color.FromArgb(232, 226, 218);
            dgvMenuUrunler.Location = new Point(24, 100);
            dgvMenuUrunler.MultiSelect = false;
            dgvMenuUrunler.Name = "dgvMenuUrunler";
            dgvMenuUrunler.ReadOnly = true;
            dgvMenuUrunler.RowHeadersVisible = false;
            dgvMenuUrunler.RowTemplate.Height = 42;
            dgvMenuUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenuUrunler.Size = new Size(432, 376);
            dgvMenuUrunler.TabIndex = 3;
            // 
            // lblAdet
            // 
            lblAdet.AutoSize = true;
            lblAdet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAdet.ForeColor = Color.FromArgb(29, 25, 22);
            lblAdet.Location = new Point(24, 508);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(44, 19);
            lblAdet.TabIndex = 4;
            lblAdet.Text = "Adet:";
            // 
            // nudAdet
            // 
            nudAdet.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            nudAdet.Location = new Point(78, 504);
            nudAdet.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(76, 27);
            nudAdet.TabIndex = 5;
            nudAdet.TextAlign = HorizontalAlignment.Center;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnSepeteEkle
            // 
            btnSepeteEkle.BackColor = Color.FromArgb(200, 122, 40);
            btnSepeteEkle.Cursor = Cursors.Hand;
            btnSepeteEkle.FlatAppearance.BorderSize = 0;
            btnSepeteEkle.FlatAppearance.MouseOverBackColor = Color.FromArgb(170, 100, 28);
            btnSepeteEkle.FlatStyle = FlatStyle.Flat;
            btnSepeteEkle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSepeteEkle.ForeColor = Color.White;
            btnSepeteEkle.Location = new Point(172, 494);
            btnSepeteEkle.Name = "btnSepeteEkle";
            btnSepeteEkle.Size = new Size(284, 48);
            btnSepeteEkle.TabIndex = 6;
            btnSepeteEkle.Text = "+ SEPETE EKLE";
            btnSepeteEkle.UseVisualStyleBackColor = false;
            btnSepeteEkle.Click += btnSepeteEkle_Click;
            // 
            // pnlSepet
            // 
            pnlSepet.BackColor = Color.FromArgb(250, 247, 242);
            pnlSepet.Controls.Add(btnSiparisiOnayla);
            pnlSepet.Controls.Add(lblToplamTutar);
            pnlSepet.Controls.Add(btnSepetiTemizle);
            pnlSepet.Controls.Add(btnUrunCikar);
            pnlSepet.Controls.Add(dgvSepet);
            pnlSepet.Controls.Add(lblSepetBaslik);
            pnlSepet.Dock = DockStyle.Fill;
            pnlSepet.Location = new Point(480, 70);
            pnlSepet.Name = "pnlSepet";
            pnlSepet.Size = new Size(580, 570);
            pnlSepet.TabIndex = 2;
            // 
            // lblSepetBaslik
            // 
            lblSepetBaslik.AutoSize = true;
            lblSepetBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSepetBaslik.ForeColor = Color.FromArgb(29, 25, 22);
            lblSepetBaslik.Location = new Point(24, 20);
            lblSepetBaslik.Name = "lblSepetBaslik";
            lblSepetBaslik.Size = new Size(134, 25);
            lblSepetBaslik.TabIndex = 0;
            lblSepetBaslik.Text = "Sipariş Sepeti";
            // 
            // dgvSepet
            // 
            dgvSepet.AllowUserToAddRows = false;
            dgvSepet.AllowUserToDeleteRows = false;
            dgvSepet.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(250, 247, 242);
            dgvSepet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvSepet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSepet.BackgroundColor = Color.White;
            dgvSepet.BorderStyle = BorderStyle.FixedSingle;
            dgvSepet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSepet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(29, 25, 22);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(245, 236, 222);
            dataGridViewCellStyle5.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(29, 25, 22);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(245, 236, 222);
            dgvSepet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvSepet.ColumnHeadersHeight = 40;
            dgvSepet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.8F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(35, 30, 26);
            dataGridViewCellStyle6.Padding = new Padding(8, 4, 8, 4);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(250, 238, 222);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(29, 25, 22);
            dgvSepet.DefaultCellStyle = dataGridViewCellStyle6;
            dgvSepet.EnableHeadersVisualStyles = false;
            dgvSepet.GridColor = Color.FromArgb(232, 226, 218);
            dgvSepet.Location = new Point(24, 58);
            dgvSepet.MultiSelect = false;
            dgvSepet.Name = "dgvSepet";
            dgvSepet.ReadOnly = true;
            dgvSepet.RowHeadersVisible = false;
            dgvSepet.RowTemplate.Height = 40;
            dgvSepet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSepet.Size = new Size(532, 310);
            dgvSepet.TabIndex = 1;
            // 
            // btnUrunCikar
            // 
            btnUrunCikar.BackColor = Color.White;
            btnUrunCikar.Cursor = Cursors.Hand;
            btnUrunCikar.FlatAppearance.BorderColor = Color.FromArgb(190, 180, 168);
            btnUrunCikar.FlatAppearance.BorderSize = 1;
            btnUrunCikar.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 240, 234);
            btnUrunCikar.FlatStyle = FlatStyle.Flat;
            btnUrunCikar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUrunCikar.ForeColor = Color.FromArgb(29, 25, 22);
            btnUrunCikar.Location = new Point(24, 382);
            btnUrunCikar.Name = "btnUrunCikar";
            btnUrunCikar.Size = new Size(256, 38);
            btnUrunCikar.TabIndex = 2;
            btnUrunCikar.Text = "Seçili Ürünü Çıkar";
            btnUrunCikar.UseVisualStyleBackColor = false;
            btnUrunCikar.Click += btnUrunCikar_Click;
            // 
            // btnSepetiTemizle
            // 
            btnSepetiTemizle.BackColor = Color.White;
            btnSepetiTemizle.Cursor = Cursors.Hand;
            btnSepetiTemizle.FlatAppearance.BorderColor = Color.FromArgb(190, 60, 54);
            btnSepetiTemizle.FlatAppearance.BorderSize = 1;
            btnSepetiTemizle.FlatAppearance.MouseOverBackColor = Color.FromArgb(253, 240, 240);
            btnSepetiTemizle.FlatStyle = FlatStyle.Flat;
            btnSepetiTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSepetiTemizle.ForeColor = Color.FromArgb(190, 60, 54);
            btnSepetiTemizle.Location = new Point(300, 382);
            btnSepetiTemizle.Name = "btnSepetiTemizle";
            btnSepetiTemizle.Size = new Size(256, 38);
            btnSepetiTemizle.TabIndex = 3;
            btnSepetiTemizle.Text = "Sepeti Temizle";
            btnSepetiTemizle.UseVisualStyleBackColor = false;
            btnSepetiTemizle.Click += btnSepetiTemizle_Click;
            // 
            // lblToplamTutar
            // 
            lblToplamTutar.BackColor = Color.FromArgb(29, 25, 22);
            lblToplamTutar.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblToplamTutar.ForeColor = Color.FromArgb(245, 200, 120);
            lblToplamTutar.Location = new Point(24, 434);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Padding = new Padding(0, 0, 18, 0);
            lblToplamTutar.Size = new Size(532, 48);
            lblToplamTutar.TabIndex = 4;
            lblToplamTutar.Text = "TOPLAM TUTAR: 0,00 ₺";
            lblToplamTutar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnSiparisiOnayla
            // 
            btnSiparisiOnayla.BackColor = Color.FromArgb(200, 122, 40);
            btnSiparisiOnayla.Cursor = Cursors.Hand;
            btnSiparisiOnayla.FlatAppearance.BorderSize = 0;
            btnSiparisiOnayla.FlatAppearance.MouseOverBackColor = Color.FromArgb(170, 100, 28);
            btnSiparisiOnayla.FlatStyle = FlatStyle.Flat;
            btnSiparisiOnayla.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSiparisiOnayla.ForeColor = Color.White;
            btnSiparisiOnayla.Location = new Point(24, 494);
            btnSiparisiOnayla.Name = "btnSiparisiOnayla";
            btnSiparisiOnayla.Size = new Size(532, 48);
            btnSiparisiOnayla.TabIndex = 5;
            btnSiparisiOnayla.Text = "SİPARİŞİ ONAYLA  ✓";
            btnSiparisiOnayla.UseVisualStyleBackColor = false;
            btnSiparisiOnayla.Click += btnSiparisiOnayla_Click;
            // 
            // FrmSiparis
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1060, 640);
            Controls.Add(pnlSepet);
            Controls.Add(pnlUrunSec);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmSiparis";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OZ RESTAURANT — Sipariş Oluştur";
            Load += FrmSiparis_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlUrunSec.ResumeLayout(false);
            pnlUrunSec.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMenuUrunler).EndInit();
            pnlSepet.ResumeLayout(false);
            pnlSepet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSepet).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblMasa;
        private ComboBox cmbMasa;
        private Button btnGeri;
        private Panel pnlUrunSec;
        private Label lblUrunBaslik;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private DataGridView dgvMenuUrunler;
        private Label lblAdet;
        private NumericUpDown nudAdet;
        private Button btnSepeteEkle;
        private Panel pnlSepet;
        private Label lblSepetBaslik;
        private DataGridView dgvSepet;
        private Button btnUrunCikar;
        private Button btnSepetiTemizle;
        private Label lblToplamTutar;
        private Button btnSiparisiOnayla;
    }
}
