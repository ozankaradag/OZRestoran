namespace OZRestoran
{
    partial class FrmMasalar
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
            btnGeri = new Button();
            lblOzet = new Label();
            lblBaslik = new Label();
            pnlRenkBos = new Panel();
            lblRenkBos = new Label();
            pnlRenkDolu = new Panel();
            lblRenkDolu = new Label();
            btnYenile = new Button();
            btnMasa1 = new Button();
            btnMasa2 = new Button();
            btnMasa3 = new Button();
            btnMasa4 = new Button();
            btnMasa5 = new Button();
            btnMasa6 = new Button();
            btnMasa7 = new Button();
            btnMasa8 = new Button();
            btnMasa9 = new Button();
            btnMasa10 = new Button();
            pnlUst.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(29, 25, 22);
            pnlUst.Controls.Add(btnGeri);
            pnlUst.Controls.Add(lblOzet);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(980, 68);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Georgia", 15F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(245, 236, 222);
            lblBaslik.Location = new Point(24, 21);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(422, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "OZ RESTAURANT — MASA DURUMLARI";
            lblBaslik.UseMnemonic = false;
            // 
            // lblOzet
            // 
            lblOzet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOzet.ForeColor = Color.FromArgb(224, 160, 74);
            lblOzet.Location = new Point(596, 22);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(240, 24);
            lblOzet.TabIndex = 1;
            lblOzet.Text = "Boş: 10   •   Dolu: 0";
            lblOzet.TextAlign = ContentAlignment.MiddleRight;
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
            btnGeri.Location = new Point(852, 14);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(104, 40);
            btnGeri.TabIndex = 2;
            btnGeri.Text = "← Geri";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // pnlRenkBos
            // 
            pnlRenkBos.BackColor = Color.FromArgb(46, 125, 75);
            pnlRenkBos.Location = new Point(24, 92);
            pnlRenkBos.Name = "pnlRenkBos";
            pnlRenkBos.Size = new Size(16, 16);
            pnlRenkBos.TabIndex = 1;
            // 
            // lblRenkBos
            // 
            lblRenkBos.AutoSize = true;
            lblRenkBos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRenkBos.ForeColor = Color.FromArgb(46, 125, 75);
            lblRenkBos.Location = new Point(46, 91);
            lblRenkBos.Name = "lblRenkBos";
            lblRenkBos.Size = new Size(274, 17);
            lblRenkBos.TabIndex = 2;
            lblRenkBos.Text = "Boş Masa (Sipariş açmak için tıklayın)";
            // 
            // pnlRenkDolu
            // 
            pnlRenkDolu.BackColor = Color.FromArgb(180, 48, 44);
            pnlRenkDolu.Location = new Point(366, 92);
            pnlRenkDolu.Name = "pnlRenkDolu";
            pnlRenkDolu.Size = new Size(16, 16);
            pnlRenkDolu.TabIndex = 3;
            // 
            // lblRenkDolu
            // 
            lblRenkDolu.AutoSize = true;
            lblRenkDolu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRenkDolu.ForeColor = Color.FromArgb(180, 48, 44);
            lblRenkDolu.Location = new Point(388, 91);
            lblRenkDolu.Name = "lblRenkDolu";
            lblRenkDolu.Size = new Size(288, 17);
            lblRenkDolu.TabIndex = 4;
            lblRenkDolu.Text = "Dolu Masa (Aktif sipariş / açık hesap)";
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
            btnYenile.Location = new Point(862, 82);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(94, 34);
            btnYenile.TabIndex = 5;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // btnMasa1
            // 
            btnMasa1.BackColor = Color.FromArgb(46, 125, 75);
            btnMasa1.Cursor = Cursors.Hand;
            btnMasa1.FlatAppearance.BorderSize = 0;
            btnMasa1.FlatStyle = FlatStyle.Flat;
            btnMasa1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasa1.ForeColor = Color.White;
            btnMasa1.Location = new Point(24, 134);
            btnMasa1.Name = "btnMasa1";
            btnMasa1.Size = new Size(174, 184);
            btnMasa1.TabIndex = 6;
            btnMasa1.Text = "Masa 1\r\n\r\nBOŞ";
            btnMasa1.UseVisualStyleBackColor = false;
            btnMasa1.Click += MasaButonu_Click;
            // 
            // btnMasa2
            // 
            btnMasa2.BackColor = Color.FromArgb(46, 125, 75);
            btnMasa2.Cursor = Cursors.Hand;
            btnMasa2.FlatAppearance.BorderSize = 0;
            btnMasa2.FlatStyle = FlatStyle.Flat;
            btnMasa2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasa2.ForeColor = Color.White;
            btnMasa2.Location = new Point(213, 134);
            btnMasa2.Name = "btnMasa2";
            btnMasa2.Size = new Size(174, 184);
            btnMasa2.TabIndex = 7;
            btnMasa2.Text = "Masa 2\r\n\r\nBOŞ";
            btnMasa2.UseVisualStyleBackColor = false;
            btnMasa2.Click += MasaButonu_Click;
            // 
            // btnMasa3
            // 
            btnMasa3.BackColor = Color.FromArgb(46, 125, 75);
            btnMasa3.Cursor = Cursors.Hand;
            btnMasa3.FlatAppearance.BorderSize = 0;
            btnMasa3.FlatStyle = FlatStyle.Flat;
            btnMasa3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasa3.ForeColor = Color.White;
            btnMasa3.Location = new Point(402, 134);
            btnMasa3.Name = "btnMasa3";
            btnMasa3.Size = new Size(174, 184);
            btnMasa3.TabIndex = 8;
            btnMasa3.Text = "Masa 3\r\n\r\nBOŞ";
            btnMasa3.UseVisualStyleBackColor = false;
            btnMasa3.Click += MasaButonu_Click;
            // 
            // btnMasa4
            // 
            btnMasa4.BackColor = Color.FromArgb(46, 125, 75);
            btnMasa4.Cursor = Cursors.Hand;
            btnMasa4.FlatAppearance.BorderSize = 0;
            btnMasa4.FlatStyle = FlatStyle.Flat;
            btnMasa4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasa4.ForeColor = Color.White;
            btnMasa4.Location = new Point(591, 134);
            btnMasa4.Name = "btnMasa4";
            btnMasa4.Size = new Size(174, 184);
            btnMasa4.TabIndex = 9;
            btnMasa4.Text = "Masa 4\r\n\r\nBOŞ";
            btnMasa4.UseVisualStyleBackColor = false;
            btnMasa4.Click += MasaButonu_Click;
            // 
            // btnMasa5
            // 
            btnMasa5.BackColor = Color.FromArgb(46, 125, 75);
            btnMasa5.Cursor = Cursors.Hand;
            btnMasa5.FlatAppearance.BorderSize = 0;
            btnMasa5.FlatStyle = FlatStyle.Flat;
            btnMasa5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasa5.ForeColor = Color.White;
            btnMasa5.Location = new Point(780, 134);
            btnMasa5.Name = "btnMasa5";
            btnMasa5.Size = new Size(174, 184);
            btnMasa5.TabIndex = 10;
            btnMasa5.Text = "Masa 5\r\n\r\nBOŞ";
            btnMasa5.UseVisualStyleBackColor = false;
            btnMasa5.Click += MasaButonu_Click;
            // 
            // btnMasa6
            // 
            btnMasa6.BackColor = Color.FromArgb(46, 125, 75);
            btnMasa6.Cursor = Cursors.Hand;
            btnMasa6.FlatAppearance.BorderSize = 0;
            btnMasa6.FlatStyle = FlatStyle.Flat;
            btnMasa6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasa6.ForeColor = Color.White;
            btnMasa6.Location = new Point(24, 336);
            btnMasa6.Name = "btnMasa6";
            btnMasa6.Size = new Size(174, 184);
            btnMasa6.TabIndex = 11;
            btnMasa6.Text = "Masa 6\r\n\r\nBOŞ";
            btnMasa6.UseVisualStyleBackColor = false;
            btnMasa6.Click += MasaButonu_Click;
            // 
            // btnMasa7
            // 
            btnMasa7.BackColor = Color.FromArgb(46, 125, 75);
            btnMasa7.Cursor = Cursors.Hand;
            btnMasa7.FlatAppearance.BorderSize = 0;
            btnMasa7.FlatStyle = FlatStyle.Flat;
            btnMasa7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasa7.ForeColor = Color.White;
            btnMasa7.Location = new Point(213, 336);
            btnMasa7.Name = "btnMasa7";
            btnMasa7.Size = new Size(174, 184);
            btnMasa7.TabIndex = 12;
            btnMasa7.Text = "Masa 7\r\n\r\nBOŞ";
            btnMasa7.UseVisualStyleBackColor = false;
            btnMasa7.Click += MasaButonu_Click;
            // 
            // btnMasa8
            // 
            btnMasa8.BackColor = Color.FromArgb(46, 125, 75);
            btnMasa8.Cursor = Cursors.Hand;
            btnMasa8.FlatAppearance.BorderSize = 0;
            btnMasa8.FlatStyle = FlatStyle.Flat;
            btnMasa8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasa8.ForeColor = Color.White;
            btnMasa8.Location = new Point(402, 336);
            btnMasa8.Name = "btnMasa8";
            btnMasa8.Size = new Size(174, 184);
            btnMasa8.TabIndex = 13;
            btnMasa8.Text = "Masa 8\r\n\r\nBOŞ";
            btnMasa8.UseVisualStyleBackColor = false;
            btnMasa8.Click += MasaButonu_Click;
            // 
            // btnMasa9
            // 
            btnMasa9.BackColor = Color.FromArgb(46, 125, 75);
            btnMasa9.Cursor = Cursors.Hand;
            btnMasa9.FlatAppearance.BorderSize = 0;
            btnMasa9.FlatStyle = FlatStyle.Flat;
            btnMasa9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasa9.ForeColor = Color.White;
            btnMasa9.Location = new Point(591, 336);
            btnMasa9.Name = "btnMasa9";
            btnMasa9.Size = new Size(174, 184);
            btnMasa9.TabIndex = 14;
            btnMasa9.Text = "Masa 9\r\n\r\nBOŞ";
            btnMasa9.UseVisualStyleBackColor = false;
            btnMasa9.Click += MasaButonu_Click;
            // 
            // btnMasa10
            // 
            btnMasa10.BackColor = Color.FromArgb(46, 125, 75);
            btnMasa10.Cursor = Cursors.Hand;
            btnMasa10.FlatAppearance.BorderSize = 0;
            btnMasa10.FlatStyle = FlatStyle.Flat;
            btnMasa10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMasa10.ForeColor = Color.White;
            btnMasa10.Location = new Point(780, 336);
            btnMasa10.Name = "btnMasa10";
            btnMasa10.Size = new Size(174, 184);
            btnMasa10.TabIndex = 15;
            btnMasa10.Text = "Masa 10\r\n\r\nBOŞ";
            btnMasa10.UseVisualStyleBackColor = false;
            btnMasa10.Click += MasaButonu_Click;
            // 
            // FrmMasalar
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(246, 242, 236);
            ClientSize = new Size(980, 550);
            Controls.Add(btnMasa10);
            Controls.Add(btnMasa9);
            Controls.Add(btnMasa8);
            Controls.Add(btnMasa7);
            Controls.Add(btnMasa6);
            Controls.Add(btnMasa5);
            Controls.Add(btnMasa4);
            Controls.Add(btnMasa3);
            Controls.Add(btnMasa2);
            Controls.Add(btnMasa1);
            Controls.Add(btnYenile);
            Controls.Add(lblRenkDolu);
            Controls.Add(pnlRenkDolu);
            Controls.Add(lblRenkBos);
            Controls.Add(pnlRenkBos);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMasalar";
            StartPosition = FormStartPosition.CenterParent;
            Text = "OZ RESTAURANT — Masa Durumları";
            Load += FrmMasalar_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblOzet;
        private Button btnGeri;
        private Panel pnlRenkBos;
        private Label lblRenkBos;
        private Panel pnlRenkDolu;
        private Label lblRenkDolu;
        private Button btnYenile;
        private Button btnMasa1;
        private Button btnMasa2;
        private Button btnMasa3;
        private Button btnMasa4;
        private Button btnMasa5;
        private Button btnMasa6;
        private Button btnMasa7;
        private Button btnMasa8;
        private Button btnMasa9;
        private Button btnMasa10;
    }
}
