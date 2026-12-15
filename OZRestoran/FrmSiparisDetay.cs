using System.Data;
using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmSiparisDetay : Form
    {
        private readonly string _kullaniciAdi = "admin";

        public FrmSiparisDetay()
        {
            InitializeComponent();
        }

        public FrmSiparisDetay(string kullaniciAdi) : this()
        {
            _kullaniciAdi = kullaniciAdi;
        }

        private void FrmSiparisDetay_Load(object sender, EventArgs e)
        {
            lblKullanici.Text = $"Hoş geldiniz, {_kullaniciAdi}";
            cmbDurumFiltre.SelectedIndex = 0;
        }

        private void SiparisleriYukle()
        {
            using SqlConnection baglanti = Veritabani.BaglantiAc();

            string sorgu = "SELECT Id AS [No], MasaAdi AS [Masa], Tarih, ToplamTutar AS [Toplam (₺)], Durum, OdemeYontemi AS [Ödeme] FROM Siparisler";
            if (cmbDurumFiltre.Text != "Tümü")
                sorgu += " WHERE Durum=@durum";
            sorgu += " ORDER BY Id DESC";

            using SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
            if (cmbDurumFiltre.Text != "Tümü")
                da.SelectCommand.Parameters.AddWithValue("@durum", cmbDurumFiltre.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSiparisler.DataSource = dt;

            dgvSiparisler.Columns[0].FillWeight = 9;
            dgvSiparisler.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSiparisler.Columns[1].FillWeight = 15;
            dgvSiparisler.Columns[2].FillWeight = 25;
            dgvSiparisler.Columns[2].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            dgvSiparisler.Columns[3].FillWeight = 17;
            dgvSiparisler.Columns[3].DefaultCellStyle.Format = "N2";
            dgvSiparisler.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSiparisler.Columns[4].FillWeight = 18;
            dgvSiparisler.Columns[5].FillWeight = 16;

            using SqlCommand ozetCmd = new SqlCommand(
                "SELECT COUNT(*), ISNULL(SUM(CASE WHEN Durum = N'Hazırlanıyor' THEN 1 ELSE 0 END), 0), ISNULL(SUM(CASE WHEN Durum <> N'İptal' THEN ToplamTutar ELSE 0 END), 0) FROM Siparisler",
                baglanti);
            using SqlDataReader dr = ozetCmd.ExecuteReader();
            if (dr.Read())
            {
                lblToplamSiparis.Text = dr.GetInt32(0).ToString();
                lblAktifSiparis.Text = dr.GetInt32(1).ToString();
                lblToplamCiro.Text = $"{dr.GetDecimal(2):#,##0.00} ₺";
            }

            if (dgvSiparisler.Rows.Count == 0)
                dgvSiparisIcerik.DataSource = null;
            else
                SiparisIcerikYukle(Convert.ToInt32(dgvSiparisler.Rows[0].Cells["No"].Value));
        }

        private void SiparisIcerikYukle(int siparisId)
        {
            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT UrunAdi AS [Ürün Adı], Adet, BirimFiyat AS [Birim Fiyat (₺)], AraToplam AS [Ara Toplam (₺)] FROM SiparisDetay WHERE SiparisId=@id",
                baglanti);
            da.SelectCommand.Parameters.AddWithValue("@id", siparisId);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSiparisIcerik.DataSource = dt;

            dgvSiparisIcerik.Columns[0].FillWeight = 36;
            dgvSiparisIcerik.Columns[1].FillWeight = 12;
            dgvSiparisIcerik.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSiparisIcerik.Columns[2].FillWeight = 26;
            dgvSiparisIcerik.Columns[2].DefaultCellStyle.Format = "N2";
            dgvSiparisIcerik.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSiparisIcerik.Columns[3].FillWeight = 26;
            dgvSiparisIcerik.Columns[3].DefaultCellStyle.Format = "N2";
            dgvSiparisIcerik.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void dgvSiparisler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow == null || dgvSiparisler.CurrentRow.Cells["No"].Value == null)
                return;

            int siparisId = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["No"].Value);
            SiparisIcerikYukle(siparisId);
        }

        private void cmbDurumFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            SiparisleriYukle();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            SiparisleriYukle();
        }

        private void btnMasalar_Click(object sender, EventArgs e)
        {
            using FrmMasalar masalarForm = new FrmMasalar();
            masalarForm.ShowDialog();
            SiparisleriYukle();
        }

        private void btnYeniSiparis_Click(object sender, EventArgs e)
        {
            using FrmSiparis siparisForm = new FrmSiparis();
            siparisForm.ShowDialog();
            SiparisleriYukle();
        }

        private void btnSiparisiBitir_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen önce listeden bir sipariş seçin.", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int siparisId = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["No"].Value);
            string masaAdi = dgvSiparisler.CurrentRow.Cells["Masa"].Value?.ToString() ?? "";
            decimal toplamTutar = Convert.ToDecimal(dgvSiparisler.CurrentRow.Cells["Toplam (₺)"].Value);
            string durum = dgvSiparisler.CurrentRow.Cells["Durum"].Value?.ToString() ?? "";

            if (durum == "Tamamlandı" || durum == "İptal")
            {
                MessageBox.Show($"Bu sipariş zaten '{durum}' durumunda.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using FrmOdeme odemeForm = new FrmOdeme(siparisId, masaAdi, toplamTutar);
            if (odemeForm.ShowDialog() != DialogResult.OK)
                return;

            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlCommand cmd = new SqlCommand(
                "UPDATE Siparisler SET Durum = N'Tamamlandı', OdemeYontemi = @odeme WHERE Id = @id",
                baglanti);
            cmd.Parameters.AddWithValue("@odeme", odemeForm.SecilenOdemeYontemi);
            cmd.Parameters.AddWithValue("@id", siparisId);
            cmd.ExecuteNonQuery();

            SiparisleriYukle();
        }

        private void btnIptalEt_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen önce listeden bir sipariş seçin.", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili siparişi iptal etmek istediğinize emin misiniz?", "Sipariş İptali", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int siparisId = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["No"].Value);

            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlCommand cmd = new SqlCommand("UPDATE Siparisler SET Durum = N'İptal' WHERE Id = @id", baglanti);
            cmd.Parameters.AddWithValue("@id", siparisId);
            cmd.ExecuteNonQuery();

            SiparisleriYukle();
        }

        private void btnSiparisSil_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen önce listeden bir sipariş seçin.", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int siparisId = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["No"].Value);

            if (MessageBox.Show($"Sipariş #{siparisId} kalıcı olarak silinsin mi?", "Sipariş Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlCommand cmd = new SqlCommand("DELETE FROM Siparisler WHERE Id=@id", baglanti);
            cmd.Parameters.AddWithValue("@id", siparisId);
            cmd.ExecuteNonQuery();

            SiparisleriYukle();
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
