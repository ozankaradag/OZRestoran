using System.Data;
using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public partial class FrmSiparisDetay : Form
    {
        private readonly string _kullaniciAdi = "admin"; // Giriş yapan yetkili kullanıcının adını tutar

        public FrmSiparisDetay()
        {
            InitializeComponent(); // Form üzerindeki özet kartları, butonları ve tabloları oluşturur
        }

        // Giriş ekranından gelen kullanıcı adını alarak formu başlatır
        public FrmSiparisDetay(string kullaniciAdi) : this()
        {
            _kullaniciAdi = kullaniciAdi;
        }

        // Form açılışında hoş geldiniz yazısını günceller ve Tümü filtresiyle siparişleri listeler
        private void FrmSiparisDetay_Load(object sender, EventArgs e)
        {
            lblKullanici.Text = $"Hoş geldiniz, {_kullaniciAdi}";
            cmbDurumFiltre.SelectedIndex = 0; // İlk öğe seçilince SelectedIndexChanged üzerinden liste yüklenir
        }

        // Seçili durum filtresine göre siparişleri, üst özet kartlarını ve ilk sipariş içeriğini yükler
        private void SiparisleriYukle()
        {
            using SqlConnection baglanti = Veritabani.BaglantiAc();

            string sorgu = "SELECT Id AS [No], MasaAdi AS [Masa], Tarih, ToplamTutar AS [Toplam (₺)], Durum, OdemeYontemi AS [Ödeme] FROM Siparisler";
            if (cmbDurumFiltre.Text != "Tümü") // Tümü seçili değilse duruma göre filtre uygular
                sorgu += " WHERE Durum=@durum";
            sorgu += " ORDER BY Id DESC"; // En son verilen siparişi en üstte gösterir

            using SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
            if (cmbDurumFiltre.Text != "Tümü")
                da.SelectCommand.Parameters.AddWithValue("@durum", cmbDurumFiltre.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSiparisler.DataSource = dt; // Sol taraftaki Sipariş Listesi tablosunu doldurur

            // Sol tablo sütun genişliklerini ve sayı/tarih biçimlerini ayarlar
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

            // Üstteki 3 özet kart için toplam sipariş, hazırlanan adet ve iptalsiz ciroyu hesaplar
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
                dgvSiparisIcerik.DataSource = null; // Hiç sipariş yoksa sağdaki içerik tablosunu boşaltır
            else
                SiparisIcerikYukle(Convert.ToInt32(dgvSiparisler.Rows[0].Cells["No"].Value)); // İlk satırdaki siparişin ürünlerini gösterir
        }

        // Seçili sipariş numarasına ait ürünleri SiparisDetay tablosundan çekip sağ tabloya yazar
        private void SiparisIcerikYukle(int siparisId)
        {
            using SqlConnection baglanti = Veritabani.BaglantiAc();
            using SqlDataAdapter da = new SqlDataAdapter(
                "SELECT UrunAdi AS [Ürün Adı], Adet, BirimFiyat AS [Birim Fiyat (₺)], AraToplam AS [Ara Toplam (₺)] FROM SiparisDetay WHERE SiparisId=@id",
                baglanti);
            da.SelectCommand.Parameters.AddWithValue("@id", siparisId); // Seçili sipariş Id'sini parametre verir

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSiparisIcerik.DataSource = dt;

            // Sağ tablo sütun genişliklerini ve hizalamalarını ayarlar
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

        // Sol listede başka bir siparişe tıklanınca sağdaki ürün detaylarını yeniler
        private void dgvSiparisler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow == null || dgvSiparisler.CurrentRow.Cells["No"].Value == null)
                return;

            int siparisId = Convert.ToInt32(dgvSiparisler.CurrentRow.Cells["No"].Value);
            SiparisIcerikYukle(siparisId);
        }

        // Durum filtresi kutusu değişince listeyi yeniden getirir
        private void cmbDurumFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            SiparisleriYukle();
        }

        // Yenile butonuna basınca sipariş listesini günceller
        private void btnYenile_Click(object sender, EventArgs e)
        {
            SiparisleriYukle();
        }

        // Masalar butonuna basınca 10 masalık canlı Boş/Dolu haritasını açar
        private void btnMasalar_Click(object sender, EventArgs e)
        {
            using FrmMasalar masalarForm = new FrmMasalar();
            masalarForm.ShowDialog();
            SiparisleriYukle(); // Haritada yeni sipariş eklendiyse listeyi yeniler
        }

        // + Yeni Sipariş butonuna basınca sipariş oluşturma ekranını açar
        private void btnYeniSiparis_Click(object sender, EventArgs e)
        {
            using FrmSiparis siparisForm = new FrmSiparis();
            siparisForm.ShowDialog();
            SiparisleriYukle();
        }

        // Siparişi Bitir butonuna basınca ödeme ekranını açar ve seçilen yöntemle siparişi kapatır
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

            // Zaten bitmiş veya iptal edilmiş sipariş için tekrar ödeme alınmasını engeller
            if (durum == "Tamamlandı" || durum == "İptal")
            {
                MessageBox.Show($"Bu sipariş zaten '{durum}' durumunda.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using FrmOdeme odemeForm = new FrmOdeme(siparisId, masaAdi, toplamTutar);
            if (odemeForm.ShowDialog() != DialogResult.OK) // Ödeme iptal edilirse veritabanını değiştirmez
                return;

            using SqlConnection baglanti = Veritabani.BaglantiAc();
            // Ödeme onaylandıysa durumu Tamamlandı yapar ve ödeme yöntemini (Nakit / Kredi Kartı) kaydeder
            using SqlCommand cmd = new SqlCommand(
                "UPDATE Siparisler SET Durum = N'Tamamlandı', OdemeYontemi = @odeme WHERE Id = @id",
                baglanti);
            cmd.Parameters.AddWithValue("@odeme", odemeForm.SecilenOdemeYontemi);
            cmd.Parameters.AddWithValue("@id", siparisId);
            cmd.ExecuteNonQuery();

            SiparisleriYukle();
        }

        // Seçili siparişi onay aldıktan sonra İptal durumuna çeker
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

        // Onay aldıktan sonra siparişi veritabanından kalıcı siler (SiparisDetay satırları CASCADE ile otomatik silinir)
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

        // Çıkış Yap butonuna basınca yönetim ekranını kapatıp giriş ekranına döner
        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
