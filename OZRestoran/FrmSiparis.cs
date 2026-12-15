using System.Data;
using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmSiparis : Form
    {
        private readonly DataTable sepetTablo = new DataTable(); // Sipariş onaylanana kadar seçilen ürünleri bellekte tutan tablo
        private readonly string? _baslangicMasa; // Masa haritasından gelindiyse ön seçili masayı tutar
        private decimal toplamTutar = 0; // Sepetteki ürünlerin toplam fiyatını tutar

        public FrmSiparis()
        {
            InitializeComponent(); // Form kontrollerini oluşturur
        }

        // Masa haritasından bir masaya tıklanınca o masayı otomatik seçili açmak için kullanılır
        public FrmSiparis(string masaAdi) : this()
        {
            _baslangicMasa = masaAdi;
        }

        // Form açılırken sepet tablosunu, masa seçimini ve ilk kategoriyi hazırlar
        private void FrmSiparis_Load(object sender, EventArgs e)
        {
            sepetTablo.Columns.Add("Ürün Adı", typeof(string)); // Sepet tablosuna ürün adı sütunu ekler
            sepetTablo.Columns.Add("Adet", typeof(int)); // Sepet tablosuna adet sütunu ekler
            sepetTablo.Columns.Add("Birim Fiyat", typeof(decimal)); // Sepet tablosuna birim fiyat sütunu ekler
            sepetTablo.Columns.Add("Ara Toplam", typeof(decimal)); // Sepet tablosuna satır tutarı sütunu ekler

            dgvSepet.DataSource = sepetTablo; // Sağdaki sepet gridini bellek tablosuna bağlar
            dgvSepet.Columns[0].FillWeight = 42;
            dgvSepet.Columns[1].FillWeight = 14;
            dgvSepet.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSepet.Columns[2].FillWeight = 22;
            dgvSepet.Columns[2].DefaultCellStyle.Format = "N2";
            dgvSepet.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSepet.Columns[3].FillWeight = 22;
            dgvSepet.Columns[3].DefaultCellStyle.Format = "N2";
            dgvSepet.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // Dışarıdan masa gönderildiyse onu seçer, yoksa Masa 1 ile başlar
            if (!string.IsNullOrEmpty(_baslangicMasa) && cmbMasa.Items.Contains(_baslangicMasa))
                cmbMasa.SelectedItem = _baslangicMasa;
            else
                cmbMasa.SelectedIndex = 0;

            cmbKategori.SelectedIndex = 0; // İlk kategoriyi seçerek soldaki ürün listesini doldurur
        }

        // Kategori kutusu değişince seçilen kategorideki ürünleri Urunler tablosundan getirir
        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT Id, UrunAdi AS [Ürün Adı], Fiyat AS [Fiyat (₺)] FROM Urunler WHERE Kategori=@kat ORDER BY Id",
                baglanti);
            da.SelectCommand.Parameters.AddWithValue("@kat", cmbKategori.Text); // Seçili kategoriyi parametre olarak verir

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvMenuUrunler.DataSource = dt; // Sol listedeki ürünleri günceller

            dgvMenuUrunler.Columns["Id"]!.Visible = false; // Id sütununu kullanıcıya gizler
            dgvMenuUrunler.Columns[1].FillWeight = 68;
            dgvMenuUrunler.Columns[2].FillWeight = 32;
            dgvMenuUrunler.Columns[2].DefaultCellStyle.Format = "N2";
            dgvMenuUrunler.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        // Soldan seçilen ürünü istenen adette sağdaki sipariş sepetine ekler
        private void btnSepeteEkle_Click(object sender, EventArgs e)
        {
            if (dgvMenuUrunler.CurrentRow == null) return; // Ürün seçilmediyse işlem yapmaz

            string urunAdi = dgvMenuUrunler.CurrentRow.Cells["Ürün Adı"].Value?.ToString() ?? "";
            decimal birimFiyat = Convert.ToDecimal(dgvMenuUrunler.CurrentRow.Cells["Fiyat (₺)"].Value);
            int adet = (int)nudAdet.Value;

            // Aynı ürün sepette zaten varsa yeni satır açmaz, adedini ve ara toplamını artırır
            foreach (DataRow satir in sepetTablo.Rows)
            {
                if (satir["Ürün Adı"].ToString() == urunAdi)
                {
                    int yeniAdet = Convert.ToInt32(satir["Adet"]) + adet;
                    satir["Adet"] = yeniAdet;
                    satir["Ara Toplam"] = yeniAdet * birimFiyat;
                    nudAdet.Value = 1; // Adet kutusunu bir sonraki seçim için 1'e döndürür
                    ToplamGuncelle();
                    return;
                }
            }

            sepetTablo.Rows.Add(urunAdi, adet, birimFiyat, adet * birimFiyat); // Yeni ürün ise sepete yeni satır ekler
            nudAdet.Value = 1;
            ToplamGuncelle(); // Sağ alttaki toplam tutarı yeniden hesaplar
        }

        // Sepette seçili olan tek satırı çıkarır
        private void btnUrunCikar_Click(object sender, EventArgs e)
        {
            if (dgvSepet.CurrentRow == null) return;
            sepetTablo.Rows.RemoveAt(dgvSepet.CurrentRow.Index);
            ToplamGuncelle();
        }

        // Evet/Hayır onayı aldıktan sonra sepetteki tüm ürünleri temizler
        private void btnSepetiTemizle_Click(object sender, EventArgs e)
        {
            if (sepetTablo.Rows.Count == 0) return;

            if (MessageBox.Show("Sepetteki tüm ürünleri silmek istediğinize emin misiniz?", "Sepeti Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                sepetTablo.Clear();
                ToplamGuncelle();
            }
        }

        // Sepetteki tüm satırların Ara Toplam değerini toplayıp ekrana yazar
        private void ToplamGuncelle()
        {
            toplamTutar = 0;
            foreach (DataRow satir in sepetTablo.Rows)
                toplamTutar += Convert.ToDecimal(satir["Ara Toplam"]);

            lblToplamTutar.Text = $"TOPLAM TUTAR: {toplamTutar:N2} ₺";
        }

        // Onay aldıktan sonra siparişi Siparisler ve SiparisDetay tablolarına kaydeder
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
            // Önce ana siparişi Siparisler tablosuna ekler ve yeni oluşan Id değerini geri alır
            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Siparisler (MasaAdi, ToplamTutar, Durum, OdemeYontemi) OUTPUT INSERTED.Id VALUES (@masa, @toplam, N'Hazırlanıyor', N'Bekliyor')",
                baglanti);
            cmd.Parameters.AddWithValue("@masa", cmbMasa.Text);
            cmd.Parameters.AddWithValue("@toplam", toplamTutar);
            int siparisId = Convert.ToInt32(cmd.ExecuteScalar());

            // Sepetteki her bir ürünü üstteki siparişin Id'sine bağlayarak SiparisDetay tablosuna yazar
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
            sepetTablo.Clear(); // Kayıt sonrası yeni sipariş için sepeti boşaltır
            ToplamGuncelle();
        }

        // Geri butonuna basınca sipariş formunu kapatır
        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
