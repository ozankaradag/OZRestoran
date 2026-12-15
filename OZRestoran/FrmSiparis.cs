using System.Data;
using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmSiparis : Form
    {
        private readonly DataTable sepetTablo = new DataTable();
        private readonly string? _baslangicMasa;
        private decimal toplamTutar = 0;

        public FrmSiparis()
        {
            InitializeComponent();
        }

        public FrmSiparis(string masaAdi) : this()
        {
            _baslangicMasa = masaAdi;
        }

        private void FrmSiparis_Load(object sender, EventArgs e)
        {
            sepetTablo.Columns.Add("Ürün Adı", typeof(string));
            sepetTablo.Columns.Add("Adet", typeof(int));
            sepetTablo.Columns.Add("Birim Fiyat", typeof(decimal));
            sepetTablo.Columns.Add("Ara Toplam", typeof(decimal));

            dgvSepet.DataSource = sepetTablo;
            dgvSepet.Columns[0].FillWeight = 42;
            dgvSepet.Columns[1].FillWeight = 14;
            dgvSepet.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSepet.Columns[2].FillWeight = 22;
            dgvSepet.Columns[2].DefaultCellStyle.Format = "N2";
            dgvSepet.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSepet.Columns[3].FillWeight = 22;
            dgvSepet.Columns[3].DefaultCellStyle.Format = "N2";
            dgvSepet.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            if (!string.IsNullOrEmpty(_baslangicMasa) && cmbMasa.Items.Contains(_baslangicMasa))
                cmbMasa.SelectedItem = _baslangicMasa;
            else
                cmbMasa.SelectedIndex = 0;

            cmbKategori.SelectedIndex = 0;
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT Id, UrunAdi AS [Ürün Adı], Fiyat AS [Fiyat (₺)] FROM Urunler WHERE Kategori=@kat ORDER BY Id",
                baglanti);
            da.SelectCommand.Parameters.AddWithValue("@kat", cmbKategori.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvMenuUrunler.DataSource = dt;

            dgvMenuUrunler.Columns["Id"]!.Visible = false;
            dgvMenuUrunler.Columns[1].FillWeight = 68;
            dgvMenuUrunler.Columns[2].FillWeight = 32;
            dgvMenuUrunler.Columns[2].DefaultCellStyle.Format = "N2";
            dgvMenuUrunler.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            if (dgvMenuUrunler.CurrentRow == null) return;

            string urunAdi = dgvMenuUrunler.CurrentRow.Cells["Ürün Adı"].Value?.ToString() ?? "";
            decimal birimFiyat = Convert.ToDecimal(dgvMenuUrunler.CurrentRow.Cells["Fiyat (₺)"].Value);
            int adet = (int)nudAdet.Value;

            foreach (DataRow satir in sepetTablo.Rows)
            {
                if (satir["Ürün Adı"].ToString() == urunAdi)
                {
                    int yeniAdet = Convert.ToInt32(satir["Adet"]) + adet;
                    satir["Adet"] = yeniAdet;
                    satir["Ara Toplam"] = yeniAdet * birimFiyat;
                    nudAdet.Value = 1;
                    ToplamGuncelle();
                    return;
                }
            }

            sepetTablo.Rows.Add(urunAdi, adet, birimFiyat, adet * birimFiyat);
            nudAdet.Value = 1;
            ToplamGuncelle();
        }

        private void btnUrunCikar_Click(object sender, EventArgs e)
        {
            if (dgvSepet.CurrentRow == null) return;
            sepetTablo.Rows.RemoveAt(dgvSepet.CurrentRow.Index);
            ToplamGuncelle();
        }

        private void btnSepetiTemizle_Click(object sender, EventArgs e)
        {
            if (sepetTablo.Rows.Count == 0) return;

            if (MessageBox.Show("Sepetteki tüm ürünleri silmek istediğinize emin misiniz?", "Sepeti Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                sepetTablo.Clear();
                ToplamGuncelle();
            }
        }

        private void ToplamGuncelle()
        {
            toplamTutar = 0;
            foreach (DataRow satir in sepetTablo.Rows)
                toplamTutar += Convert.ToDecimal(satir["Ara Toplam"]);

            lblToplamTutar.Text = $"TOPLAM TUTAR: {toplamTutar:N2} ₺";
        }

        private void btnSiparisiOnayla_Click(object sender, EventArgs e)
        {
            if (sepetTablo.Rows.Count == 0)
            {
                MessageBox.Show("Sipariş vermek için önce sepete ürün ekleyin.", "Sepet Boş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mesaj = $"{cmbMasa.Text} için toplam {toplamTutar:N2} ₺ tutarındaki siparişi onaylıyor musunuz?";
            if (MessageBox.Show(mesaj, "Sipariş Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Siparisler (MasaAdi, ToplamTutar, Durum, OdemeYontemi) OUTPUT INSERTED.Id VALUES (@masa, @toplam, N'Hazırlanıyor', N'Bekliyor')",
                baglanti);
            cmd.Parameters.AddWithValue("@masa", cmbMasa.Text);
            cmd.Parameters.AddWithValue("@toplam", toplamTutar);
            int siparisId = Convert.ToInt32(cmd.ExecuteScalar());

            foreach (DataRow satir in sepetTablo.Rows)
            {
                using SqlCommand detayCmd = new SqlCommand(
                    "INSERT INTO SiparisDetay (SiparisId, UrunAdi, Adet, BirimFiyat, AraToplam) VALUES (@sid, @urun, @adet, @fiyat, @ara)",
                    baglanti);
                detayCmd.Parameters.AddWithValue("@sid", siparisId);
                detayCmd.Parameters.AddWithValue("@urun", satir["Ürün Adı"].ToString()!);
                detayCmd.Parameters.AddWithValue("@adet", Convert.ToInt32(satir["Adet"]));
                detayCmd.Parameters.AddWithValue("@fiyat", Convert.ToDecimal(satir["Birim Fiyat"]));
                detayCmd.Parameters.AddWithValue("@ara", Convert.ToDecimal(satir["Ara Toplam"]));
                detayCmd.ExecuteNonQuery();
            }

            MessageBox.Show($"Sipariş #{siparisId} başarıyla alındı!\nToplam Tutar: {toplamTutar:N2} ₺", "Sipariş Alındı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            sepetTablo.Clear();
            ToplamGuncelle();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
