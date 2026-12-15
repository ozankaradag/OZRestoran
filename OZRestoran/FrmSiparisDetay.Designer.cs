namespace OZRestoran
{
    partial class FrmSiparisDetay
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
            btnCikisYap = new Button();
            lblKullanici = new Label();
            lblBaslik = new Label();
            pnlAna = new Panel();
            dgvSiparisIcerik = new DataGridView();
            lblSiparisIcerikBaslik = new Label();
            dgvSiparisler = new DataGridView();
            lblSiparisListeBaslik = new Label();
            btnSiparisSil = new Button();
            btnIptalEt = new Button();
            btnSiparisiBitir = new Button();
            btnYeniSiparis = new Button();
            btnMasalar = new Button();
            btnYenile = new Button();
            cmbDurumFiltre = new ComboBox();
            lblDurum = new Label();
            pnlKartCiro = new Panel();
            lblToplamCiro = new Label();
            lblKart3Baslik = new Label();
            pnlKartAktif = new Panel();
            lblAktifSiparis = new Label();
            lblKart2Baslik = new Label();
            pnlKartToplam = new Panel();
            lblToplamSiparis = new Label();
            lblKart1Baslik = new Label();
            pnlUst.SuspendLayout();
            pnlAna.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisIcerik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).BeginInit();
            pnlKartCiro.SuspendLayout();
            pnlKartAktif.SuspendLayout();
            pnlKartToplam.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(29, 25, 22);
            pnlUst.Controls.Add(btnCikisYap);
            pnlUst.Controls.Add(lblKullanici);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1100, 70);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Georgia", 15F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(245, 236, 222);
            lblBaslik.Location = new Point(24, 21);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(442, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "OZ RESTAURANT — SİPARİŞ DETAYLARI";
            lblBaslik.UseMnemonic = false;
            // 
            // lblKullanici
            // 
            lblKullanici.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKullanici.ForeColor = Color.FromArgb(224, 160, 74);
            lblKullanici.Location = new Point(580, 23);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(370, 24);
            lblKullanici.TabIndex = 1;
            lblKullanici.Text = "Hoş geldiniz";
            lblKullanici.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCikisYap
            // 
            btnCikisYap.BackColor = Color.FromArgb(29, 25, 22);
            btnCikisYap.Cursor = Cursors.Hand;
            btnCikisYap.FlatAppearance.BorderColor = Color.FromArgb(120, 105, 92);
            btnCikisYap.FlatAppearance.BorderSize = 1;
            btnCikisYap.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 45, 39);
            btnCikisYap.FlatStyle = FlatStyle.Flat;
            btnCikisYap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCikisYap.ForeColor = Color.FromArgb(245, 236, 222);
            btnCikisYap.Location = new Point(964, 15);
            btnCikisYap.Name = "btnCikisYap";
            btnCikisYap.Size = new Size(112, 40);
            btnCikisYap.TabIndex = 2;
            btnCikisYap.Text = "← Çıkış Yap";
            btnCikisYap.UseVisualStyleBackColor = false;
            btnCikisYap.Click += btnCikisYap_Click;
            // 
            // pnlAna
            // 
            pnlAna.BackColor = Color.FromArgb(246, 242, 236);
            pnlAna.Controls.Add(dgvSiparisIcerik);
            pnlAna.Controls.Add(lblSiparisIcerikBaslik);
            pnlAna.Controls.Add(dgvSiparisler);
            pnlAna.Controls.Add(lblSiparisListeBaslik);
            pnlAna.Controls.Add(btnSiparisSil);
            pnlAna.Controls.Add(btnIptalEt);
            pnlAna.Controls.Add(btnSiparisiBitir);
            pnlAna.Controls.Add(btnYeniSiparis);
            pnlAna.Controls.Add(btnMasalar);
            pnlAna.Controls.Add(btnYenile);
            pnlAna.Controls.Add(cmbDurumFiltre);
            pnlAna.Controls.Add(lblDurum);
            pnlAna.Controls.Add(pnlKartCiro);
            pnlAna.Controls.Add(pnlKartAktif);
            pnlAna.Controls.Add(pnlKartToplam);
            pnlAna.Dock = DockStyle.Fill;
            pnlAna.Location = new Point(0, 70);
            pnlAna.Name = "pnlAna";
            pnlAna.Size = new Size(1100, 590);
            pnlAna.TabIndex = 1;
            // 
            // pnlKartToplam
            // 
            pnlKartToplam.BackColor = Color.White;
            pnlKartToplam.BorderStyle = BorderStyle.FixedSingle;
            pnlKartToplam.Controls.Add(lblToplamSiparis);
            pnlKartToplam.Controls.Add(lblKart1Baslik);
            pnlKartToplam.Location = new Point(24, 18);
            pnlKartToplam.Name = "pnlKartToplam";
            pnlKartToplam.Size = new Size(336, 82);
            pnlKartToplam.TabIndex = 0;
            // 
            // lblKart1Baslik
            // 
            lblKart1Baslik.AutoSize = true;
            lblKart1Baslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKart1Baslik.ForeColor = Color.FromArgb(120, 110, 100);
            lblKart1Baslik.Location = new Point(18, 12);
            lblKart1Baslik.Name = "lblKart1Baslik";
            lblKart1Baslik.Size = new Size(106, 15);
            lblKart1Baslik.TabIndex = 0;
            lblKart1Baslik.Text = "TOPLAM SİPARİŞ";
            // 
            // lblToplamSiparis
            // 
            lblToplamSiparis.AutoSize = true;
            lblToplamSiparis.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblToplamSiparis.ForeColor = Color.FromArgb(29, 25, 22);
            lblToplamSiparis.Location = new Point(16, 36);
            lblToplamSiparis.Name = "lblToplamSiparis";
            lblToplamSiparis.Size = new Size(28, 32);
            lblToplamSiparis.TabIndex = 1;
            lblToplamSiparis.Text = "0";
            // 
            // pnlKartAktif
            // 
            pnlKartAktif.BackColor = Color.White;
            pnlKartAktif.BorderStyle = BorderStyle.FixedSingle;
            pnlKartAktif.Controls.Add(lblAktifSiparis);
            pnlKartAktif.Controls.Add(lblKart2Baslik);
            pnlKartAktif.Location = new Point(382, 18);
            pnlKartAktif.Name = "pnlKartAktif";
            pnlKartAktif.Size = new Size(336, 82);
            pnlKartAktif.TabIndex = 1;
            // 
            // lblKart2Baslik
            // 
            lblKart2Baslik.AutoSize = true;
            lblKart2Baslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKart2Baslik.ForeColor = Color.FromArgb(200, 122, 40);
            lblKart2Baslik.Location = new Point(18, 12);
            lblKart2Baslik.Name = "lblKart2Baslik";
            lblKart2Baslik.Size = new Size(134, 15);
            lblKart2Baslik.TabIndex = 0;
            lblKart2Baslik.Text = "HAZIRLANAN SİPARİŞ";
            // 
            // lblAktifSiparis
            // 
            lblAktifSiparis.AutoSize = true;
            lblAktifSiparis.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAktifSiparis.ForeColor = Color.FromArgb(200, 122, 40);
            lblAktifSiparis.Location = new Point(16, 36);
            lblAktifSiparis.Name = "lblAktifSiparis";
            lblAktifSiparis.Size = new Size(28, 32);
            lblAktifSiparis.TabIndex = 1;
            lblAktifSiparis.Text = "0";
            // 
            // pnlKartCiro
            // 
            pnlKartCiro.BackColor = Color.FromArgb(29, 25, 22);
            pnlKartCiro.BorderStyle = BorderStyle.FixedSingle;
            pnlKartCiro.Controls.Add(lblToplamCiro);
            pnlKartCiro.Controls.Add(lblKart3Baslik);
            pnlKartCiro.Location = new Point(740, 18);
            pnlKartCiro.Name = "pnlKartCiro";
            pnlKartCiro.Size = new Size(336, 82);
            pnlKartCiro.TabIndex = 2;
            // 
            // lblKart3Baslik
            // 
            lblKart3Baslik.AutoSize = true;
            lblKart3Baslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKart3Baslik.ForeColor = Color.FromArgb(224, 160, 74);
            lblKart3Baslik.Location = new Point(18, 12);
            lblKart3Baslik.Name = "lblKart3Baslik";
            lblKart3Baslik.Size = new Size(88, 15);
            lblKart3Baslik.TabIndex = 0;
            lblKart3Baslik.Text = "TOPLAM CİRO";
            // 
            // lblToplamCiro
            // 
            lblToplamCiro.AutoSize = true;
            lblToplamCiro.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblToplamCiro.ForeColor = Color.White;
            lblToplamCiro.Location = new Point(16, 36);
            lblToplamCiro.Name = "lblToplamCiro";
            lblToplamCiro.Size = new Size(92, 32);
            lblToplamCiro.TabIndex = 1;
            lblToplamCiro.Text = "0,00 ₺";
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDurum.ForeColor = Color.FromArgb(60, 52, 46);
            lblDurum.Location = new Point(24, 126);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(54, 17);
            lblDurum.TabIndex = 3;
            lblDurum.Text = "Durum:";
            // 
            // cmbDurumFiltre
            // 
            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurumFiltre.Font = new Font("Segoe UI", 9.5F);
            cmbDurumFiltre.FormattingEnabled = true;
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Hazırlanıyor", "Tamamlandı", "İptal" });
            cmbDurumFiltre.Location = new Point(82, 122);
            cmbDurumFiltre.Name = "cmbDurumFiltre";
            cmbDurumFiltre.Size = new Size(144, 25);
            cmbDurumFiltre.TabIndex = 4;
            cmbDurumFiltre.SelectedIndexChanged += cmbDurumFiltre_SelectedIndexChanged;
            // 
            // btnYenile
            // 
            btnYenile.BackColor = Color.White;
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.FlatAppearance.BorderColor = Color.FromArgb(190, 180, 168);
            btnYenile.FlatAppearance.BorderSize = 1;
            btnYenile.FlatAppearance.MouseOverBackColor = Color.FromArgb(245, 240, 234);
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnYenile.ForeColor = Color.FromArgb(29, 25, 22);
            btnYenile.Location = new Point(236, 116);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(86, 38);
            btnYenile.TabIndex = 5;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // btnMasalar
            // 
            btnMasalar.BackColor = Color.FromArgb(29, 25, 22);
            btnMasalar.Cursor = Cursors.Hand;
            btnMasalar.FlatAppearance.BorderSize = 0;
            btnMasalar.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 45, 39);
            btnMasalar.FlatStyle = FlatStyle.Flat;
            btnMasalar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMasalar.ForeColor = Color.FromArgb(245, 236, 222);
            btnMasalar.Location = new Point(334, 116);
            btnMasalar.Name = "btnMasalar";
            btnMasalar.Size = new Size(100, 38);
            btnMasalar.TabIndex = 6;
            btnMasalar.Text = "Masalar";
            btnMasalar.UseVisualStyleBackColor = false;
            btnMasalar.Click += btnMasalar_Click;
            // 
            // btnYeniSiparis
            // 
            btnYeniSiparis.BackColor = Color.FromArgb(200, 122, 40);
            btnYeniSiparis.Cursor = Cursors.Hand;
            btnYeniSiparis.FlatAppearance.BorderSize = 0;
            btnYeniSiparis.FlatAppearance.MouseOverBackColor = Color.FromArgb(170, 100, 28);
            btnYeniSiparis.FlatStyle = FlatStyle.Flat;
            btnYeniSiparis.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnYeniSiparis.ForeColor = Color.White;
            btnYeniSiparis.Location = new Point(446, 116);
            btnYeniSiparis.Name = "btnYeniSiparis";
            btnYeniSiparis.Size = new Size(148, 38);
            btnYeniSiparis.TabIndex = 6;
            btnYeniSiparis.Text = "+ Yeni Sipariş";
            btnYeniSiparis.UseVisualStyleBackColor = false;
            btnYeniSiparis.Click += btnYeniSiparis_Click;
            // 
            // btnSiparisiBitir
            // 
            btnSiparisiBitir.BackColor = Color.FromArgb(46, 125, 75);
            btnSiparisiBitir.Cursor = Cursors.Hand;
            btnSiparisiBitir.FlatAppearance.BorderSize = 0;
            btnSiparisiBitir.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 102, 60);
            btnSiparisiBitir.FlatStyle = FlatStyle.Flat;
            btnSiparisiBitir.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSiparisiBitir.ForeColor = Color.White;
            btnSiparisiBitir.Location = new Point(606, 116);
            btnSiparisiBitir.Name = "btnSiparisiBitir";
            btnSiparisiBitir.Size = new Size(144, 38);
            btnSiparisiBitir.TabIndex = 7;
            btnSiparisiBitir.Text = "Siparişi Bitir";
            btnSiparisiBitir.UseVisualStyleBackColor = false;
            btnSiparisiBitir.Click += btnSiparisiBitir_Click;
            // 
            // btnIptalEt
            // 
            btnIptalEt.BackColor = Color.White;
            btnIptalEt.Cursor = Cursors.Hand;
            btnIptalEt.FlatAppearance.BorderColor = Color.FromArgb(190, 60, 54);
            btnIptalEt.FlatAppearance.BorderSize = 1;
            btnIptalEt.FlatAppearance.MouseOverBackColor = Color.FromArgb(253, 240, 240);
            btnIptalEt.FlatStyle = FlatStyle.Flat;
            btnIptalEt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnIptalEt.ForeColor = Color.FromArgb(190, 60, 54);
            btnIptalEt.Location = new Point(762, 116);
            btnIptalEt.Name = "btnIptalEt";
            btnIptalEt.Size = new Size(134, 38);
            btnIptalEt.TabIndex = 8;
            btnIptalEt.Text = "İptal Et";
            btnIptalEt.UseVisualStyleBackColor = false;
            btnIptalEt.Click += btnIptalEt_Click;
            // 
            // btnSiparisSil
            // 
            btnSiparisSil.BackColor = Color.FromArgb(180, 48, 44);
            btnSiparisSil.Cursor = Cursors.Hand;
            btnSiparisSil.FlatAppearance.BorderSize = 0;
            btnSiparisSil.FlatAppearance.MouseOverBackColor = Color.FromArgb(148, 36, 32);
            btnSiparisSil.FlatStyle = FlatStyle.Flat;
            btnSiparisSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSiparisSil.ForeColor = Color.White;
            btnSiparisSil.Location = new Point(908, 116);
            btnSiparisSil.Name = "btnSiparisSil";
            btnSiparisSil.Size = new Size(168, 38);
            btnSiparisSil.TabIndex = 9;
            btnSiparisSil.Text = "Siparişi Sil";
            btnSiparisSil.UseVisualStyleBackColor = false;
            btnSiparisSil.Click += btnSiparisSil_Click;
            // 
            // lblSiparisListeBaslik
            // 
            lblSiparisListeBaslik.AutoSize = true;
            lblSiparisListeBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSiparisListeBaslik.ForeColor = Color.FromArgb(29, 25, 22);
            lblSiparisListeBaslik.Location = new Point(24, 170);
            lblSiparisListeBaslik.Name = "lblSiparisListeBaslik";
            lblSiparisListeBaslik.Size = new Size(106, 20);
            lblSiparisListeBaslik.TabIndex = 10;
            lblSiparisListeBaslik.Text = "Sipariş Listesi";
            // 
            // dgvSiparisler
            // 
            dgvSiparisler.AllowUserToAddRows = false;
            dgvSiparisler.AllowUserToDeleteRows = false;
            dgvSiparisler.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 247, 242);
            dgvSiparisler.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSiparisler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSiparisler.BackgroundColor = Color.White;
            dgvSiparisler.BorderStyle = BorderStyle.FixedSingle;
            dgvSiparisler.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSiparisler.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(29, 25, 22);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(245, 236, 222);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(29, 25, 22);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(245, 236, 222);
            dgvSiparisler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSiparisler.ColumnHeadersHeight = 40;
            dgvSiparisler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(35, 30, 26);
            dataGridViewCellStyle3.Padding = new Padding(6, 4, 6, 4);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(250, 238, 222);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(29, 25, 22);
            dgvSiparisler.DefaultCellStyle = dataGridViewCellStyle3;
            dgvSiparisler.EnableHeadersVisualStyles = false;
            dgvSiparisler.GridColor = Color.FromArgb(232, 226, 218);
            dgvSiparisler.Location = new Point(24, 198);
            dgvSiparisler.MultiSelect = false;
            dgvSiparisler.Name = "dgvSiparisler";
            dgvSiparisler.ReadOnly = true;
            dgvSiparisler.RowHeadersVisible = false;
            dgvSiparisler.RowTemplate.Height = 40;
            dgvSiparisler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSiparisler.Size = new Size(574, 368);
            dgvSiparisler.TabIndex = 11;
            dgvSiparisler.SelectionChanged += dgvSiparisler_SelectionChanged;
            // 
            // lblSiparisIcerikBaslik
            // 
            lblSiparisIcerikBaslik.AutoSize = true;
            lblSiparisIcerikBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSiparisIcerikBaslik.ForeColor = Color.FromArgb(29, 25, 22);
            lblSiparisIcerikBaslik.Location = new Point(618, 170);
            lblSiparisIcerikBaslik.Name = "lblSiparisIcerikBaslik";
            lblSiparisIcerikBaslik.Size = new Size(162, 20);
            lblSiparisIcerikBaslik.TabIndex = 12;
            lblSiparisIcerikBaslik.Text = "Seçili Sipariş İçeriği";
            // 
            // dgvSiparisIcerik
            // 
            dgvSiparisIcerik.AllowUserToAddRows = false;
            dgvSiparisIcerik.AllowUserToDeleteRows = false;
            dgvSiparisIcerik.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(250, 247, 242);
            dgvSiparisIcerik.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvSiparisIcerik.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSiparisIcerik.BackgroundColor = Color.White;
            dgvSiparisIcerik.BorderStyle = BorderStyle.FixedSingle;
            dgvSiparisIcerik.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSiparisIcerik.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(29, 25, 22);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(245, 236, 222);
            dataGridViewCellStyle5.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(29, 25, 22);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(245, 236, 222);
            dgvSiparisIcerik.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvSiparisIcerik.ColumnHeadersHeight = 40;
            dgvSiparisIcerik.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(35, 30, 26);
            dataGridViewCellStyle6.Padding = new Padding(6, 4, 6, 4);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(250, 238, 222);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(29, 25, 22);
            dgvSiparisIcerik.DefaultCellStyle = dataGridViewCellStyle6;
            dgvSiparisIcerik.EnableHeadersVisualStyles = false;
            dgvSiparisIcerik.GridColor = Color.FromArgb(232, 226, 218);
            dgvSiparisIcerik.Location = new Point(618, 198);
            dgvSiparisIcerik.MultiSelect = false;
            dgvSiparisIcerik.Name = "dgvSiparisIcerik";
            dgvSiparisIcerik.ReadOnly = true;
            dgvSiparisIcerik.RowHeadersVisible = false;
            dgvSiparisIcerik.RowTemplate.Height = 40;
            dgvSiparisIcerik.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSiparisIcerik.Size = new Size(458, 368);
            dgvSiparisIcerik.TabIndex = 13;
            // 
            // FrmSiparisDetay
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(246, 242, 236);
            ClientSize = new Size(1100, 660);
            Controls.Add(pnlAna);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmSiparisDetay";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OZ RESTAURANT — Sipariş Detayları";
            Load += FrmSiparisDetay_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlAna.ResumeLayout(false);
            pnlAna.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisIcerik).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).EndInit();
            pnlKartCiro.ResumeLayout(false);
            pnlKartCiro.PerformLayout();
            pnlKartAktif.ResumeLayout(false);
            pnlKartAktif.PerformLayout();
            pnlKartToplam.ResumeLayout(false);
            pnlKartToplam.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblKullanici;
        private Button btnCikisYap;
        private Panel pnlAna;
        private Panel pnlKartToplam;
        private Label lblKart1Baslik;
        private Label lblToplamSiparis;
        private Panel pnlKartAktif;
        private Label lblKart2Baslik;
        private Label lblAktifSiparis;
        private Panel pnlKartCiro;
        private Label lblKart3Baslik;
        private Label lblToplamCiro;
        private Label lblDurum;
        private ComboBox cmbDurumFiltre;
        private Button btnYenile;
        private Button btnMasalar;
        private Button btnYeniSiparis;
        private Button btnSiparisiBitir;
        private Button btnIptalEt;
        private Button btnSiparisSil;
        private Label lblSiparisListeBaslik;
        private DataGridView dgvSiparisler;
        private Label lblSiparisIcerikBaslik;
        private DataGridView dgvSiparisIcerik;
    }
}
