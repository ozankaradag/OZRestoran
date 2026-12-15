using System.Data;
using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmSiparis : Form
    {
        private readonly DataTable sepetTablo = new DataTable(); // Sipariş onaylanana kadar seçilen ürünleri bellekte tutar
        private readonly string? _baslangicMasa; // Masa haritasından gelindiyse ön seçili masayı tutar
        private decimal toplamTutar = 0; // Sepetteki tüm ürünlerin toplam fiyatını tutar

        public FrmSiparis()
        {
            InitializeComponent(); // Form üzerindeki masa, kategori ve sepet kontrollerini oluşturur
        }

        public FrmSiparis(string masaAdi) : this() // Masa haritasından seçilen masayla açmak için ikinci kurucu metot
        {
            _baslangicMasa = masaAdi;
        }

        private void FrmSiparis_Load(object sender, EventArgs e) // Açılışta sepet sütunlarını, masayı ve ilk kategoriyi ayarlar
        {
            sepetTablo.Columns.Add("Ürün Adı", typeof(string)); // Sepete ürün adı sütunu ekler
            sepetTablo.Columns.Add("Adet", typeof(int)); // Sepete adet sütunu ekler
            sepetTablo.Columns.Add("Birim Fiyat", typeof(decimal)); // Sepete birim fiyat sütunu ekler
            sepetTablo.Columns.Add("Ara Toplam", typeof(decimal)); // Sepete satır ara toplamı sütunu ekler

            dgvSepet.DataSource = sepetTablo; // Sağdaki sepet tablosunu DataTable'a bağlar
            dgvSepet.Columns[0].FillWeight = 42;
            dgvSepet.Columns[1].FillWeight = 14;
            dgvSepet.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSepet.Columns[2].FillWeight = 22;
            dgvSepet.Columns[2].DefaultCellStyle.Format = "N2";
            dgvSepet.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSepet.Columns[3].FillWeight = 22;
            dgvSepet.Columns[3].DefaultCellStyle.Format = "N2";
            dgvSepet.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            if (!string.IsNullOrEmpty(_baslangicMasa) && cmbMasa.Items.Contains(_baslangicMasa)) // Masalar ekranından masa geldiyse onu seçer
                cmbMasa.SelectedItem = _baslangicMasa;
            else
                cmbMasa.SelectedIndex = 0; // Aksi hâlde Masa 1 ile başlar

            cmbKategori.SelectedIndex = 0; // İlk kategoriyi seçip sol ürün listesini doldurur
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e) // Kategori değişince ürünleri Urunler'den getirir
        {
            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT Id, UrunAdi AS [Ürün Adı], Fiyat AS [Fiyat (₺)] FROM Urunler WHERE Kategori=@kat ORDER BY Id",
                baglanti);
            da.SelectCommand.Parameters.AddWithValue("@kat", cmbKategori.Text); // Seçili kategoriyi parametre olarak ekler

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvMenuUrunler.DataSource = dt; // Sol listedeki ürünleri günceller

            dgvMenuUrunler.Columns["Id"]!.Visible = false; // Id sütununu ekranda gizler
            dgvMenuUrunler.Columns[1].FillWeight = 68;
            dgvMenuUrunler.Columns[2].FillWeight = 32;
            dgvMenuUrunler.Columns[2].DefaultCellStyle.Format = "N2";
            dgvMenuUrunler.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void btnSepeteEkle_Click(object sender, EventArgs e) // Soldan seçilen ürünü belirtilen adette sepete ekler
        {
            if (dgvMenuUrunler.CurrentRow == null) return; // Ürün seçilmediyse işlem yapmaz

            string urunAdi = dgvMenuUrunler.CurrentRow.Cells["Ürün Adı"].Value?.ToString() ?? "";
            decimal birimFiyat = Convert.ToDecimal(dgvMenuUrunler.CurrentRow.Cells["Fiyat (₺)"].Value);
            int adet = (int)nudAdet.Value;

            foreach (DataRow satir in sepetTablo.Rows) // Ürün sepette zaten varsa yeni satır açmadan adedini artırır
            {
                if (satir["Ürün Adı"].ToString() == urunAdi)
                {
                    int yeniAdet = Convert.ToInt32(satir["Adet"]) + adet;
                    satir["Adet"] = yeniAdet;
                    satir["Ara Toplam"] = yeniAdet * birimFiyat;
                    nudAdet.Value = 1; // Adet kutusunu bir sonraki seçim için 1 yapar
                    ToplamGuncelle();
                    return;
                }
            }

            sepetTablo.Rows.Add(urunAdi, adet, birimFiyat, adet * birimFiyat); // Yeni ürün ise sepete satır ekler
            nudAdet.Value = 1;
            ToplamGuncelle(); // Toplam tutarı yeniden hesaplar
        }

        private void btnUrunCikar_Click(object sender, EventArgs e) // Sepetten seçili tek ürünü siler
        {
            if (dgvSepet.CurrentRow == null) return;
            sepetTablo.Rows.RemoveAt(dgvSepet.CurrentRow.Index);
            ToplamGuncelle();
        }

        private void btnSepetiTemizle_Click(object sender, EventArgs e) // Onay aldıktan sonra sepetteki tüm ürünleri siler
        {
            if (sepetTablo.Rows.Count == 0) return;

            if (MessageBox.Show("Sepetteki tüm ürünleri silmek istediğinize emin misiniz?", "Sepeti Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                sepetTablo.Clear();
                ToplamGuncelle();
            }
        }

        private void ToplamGuncelle() // Sepet satırlarının Ara Toplam değerlerini toplayıp etikete yazar
        {
            toplamTutar = 0;
            foreach (DataRow satir in sepetTablo.Rows)
                toplamTutar += Convert.ToDecimal(satir["Ara Toplam"]);

            lblToplamTutar.Text = $"TOPLAM TUTAR: {toplamTutar:N2} ₺";
        }

        private void btnSiparisiOnayla_Click(object sender, EventArgs e) // Sepetteki siparişi Siparisler ve SiparisDetay'a kaydeder
        {
            if (sepetTablo.Rows.Count == 0) // Sepet boşken sipariş verilmesini engeller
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
            int siparisId = Convert.ToInt32(cmd.ExecuteScalar()); // Siparişi kaydedip yeni oluşan Id değerini alır

            foreach (DataRow satir in sepetTablo.Rows) // Sepetteki her ürünü bu siparişin Id'sine bağlayarak SiparisDetay'a ekler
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
            sepetTablo.Clear(); // Kayıt sonrası yeni sipariş için sepeti temizler
            ToplamGuncelle();
        }

        private void btnGeri_Click(object sender, EventArgs e) // Sipariş formunu kapatıp önceki ekrana döner
        {
            this.Close();
        }
    }
}
