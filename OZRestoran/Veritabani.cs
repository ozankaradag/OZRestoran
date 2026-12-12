using Microsoft.Data.SqlClient;

namespace OZRestoran
{
    public static class Veritabani
    {
        public static string MdfYolu => Path.Combine(Application.StartupPath, "RestoranDB.mdf");

        private static string BaglantiCumlesi =>
            $"Server=(LocalDB)\\MSSQLLocalDB;AttachDbFilename={MdfYolu};Integrated Security=True;Connect Timeout=30;TrustServerCertificate=True;";

        public static SqlConnection BaglantiAc()
        {
            SqlConnection baglanti = new SqlConnection(BaglantiCumlesi);
            baglanti.Open();
            return baglanti;
        }

        public static void VeritabaniHazirla()
        {
            if (!File.Exists(MdfYolu))
                MdfOlustur();

            using SqlConnection baglanti = BaglantiAc();

            string tablolarSql = @"
                IF OBJECT_ID('Kullanicilar', 'U') IS NULL
                CREATE TABLE Kullanicilar (
                    Id INT IDENTITY PRIMARY KEY,
                    KullaniciAdi NVARCHAR(50) UNIQUE NOT NULL,
                    Sifre NVARCHAR(50) NOT NULL,
                    AdSoyad NVARCHAR(100) NOT NULL,
                    Rol NVARCHAR(20) NOT NULL
                );

                IF OBJECT_ID('Urunler', 'U') IS NULL
                CREATE TABLE Urunler (
                    Id INT IDENTITY PRIMARY KEY,
                    Kategori NVARCHAR(50) NOT NULL,
                    UrunAdi NVARCHAR(100) NOT NULL,
                    Fiyat DECIMAL(10,2) NOT NULL,
                    Aciklama NVARCHAR(200) NOT NULL
                );

                IF OBJECT_ID('Siparisler', 'U') IS NULL
                CREATE TABLE Siparisler (
                    Id INT IDENTITY PRIMARY KEY,
                    MasaAdi NVARCHAR(30) NOT NULL,
                    Tarih DATETIME NOT NULL DEFAULT GETDATE(),
                    ToplamTutar DECIMAL(10,2) NOT NULL,
                    Durum NVARCHAR(30) NOT NULL
                );

                IF OBJECT_ID('SiparisDetay', 'U') IS NULL
                CREATE TABLE SiparisDetay (
                    Id INT IDENTITY PRIMARY KEY,
                    SiparisId INT NOT NULL FOREIGN KEY REFERENCES Siparisler(Id) ON DELETE CASCADE,
                    UrunAdi NVARCHAR(100) NOT NULL,
                    Adet INT NOT NULL,
                    BirimFiyat DECIMAL(10,2) NOT NULL,
                    AraToplam DECIMAL(10,2) NOT NULL
                );";

            using (SqlCommand cmd = new SqlCommand(tablolarSql, baglanti))
                cmd.ExecuteNonQuery();

            BaslangicVerileriniEkle(baglanti);
        }

        private static void MdfOlustur()
        {
            string geciciAd = "OZInit_" + Guid.NewGuid().ToString("N")[..8];
            string logYolu = Path.Combine(Application.StartupPath, "RestoranDB_log.ldf");
            string masterCumle = "Server=(LocalDB)\\MSSQLLocalDB;Database=master;Integrated Security=True;Connect Timeout=30;TrustServerCertificate=True;";

            using SqlConnection master = new SqlConnection(masterCumle);
            master.Open();

            string olusturSql = $@"
                CREATE DATABASE [{geciciAd}]
                ON (NAME = N'RestoranDB', FILENAME = N'{MdfYolu.Replace("'", "''")}')
                LOG ON (NAME = N'RestoranDB_log', FILENAME = N'{logYolu.Replace("'", "''")}');";

            using (SqlCommand cmd = new SqlCommand(olusturSql, master))
                cmd.ExecuteNonQuery();

            string ayirSql = $"ALTER DATABASE [{geciciAd}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; EXEC sp_detach_db N'{geciciAd}', 'true';";
            using (SqlCommand cmd = new SqlCommand(ayirSql, master))
                cmd.ExecuteNonQuery();

            SqlConnection.ClearAllPools();
        }

        private static void BaslangicVerileriniEkle(SqlConnection baglanti)
        {
            string seedSql = @"
                IF NOT EXISTS (SELECT 1 FROM Kullanicilar)
                INSERT INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Rol) VALUES
                    (N'admin',  N'1234', N'Ozan Yönetici', N'Admin'),
                    (N'garson', N'1234', N'Ahmet Garson',  N'Garson');

                IF NOT EXISTS (SELECT 1 FROM Urunler)
                INSERT INTO Urunler (Kategori, UrunAdi, Fiyat, Aciklama) VALUES
                    (N'Çorbalar', N'Mercimek Çorbası', 95.00, N'Tereyağlı kırmızı mercimek, limon ve kızarmış ekmek ile'),
                    (N'Çorbalar', N'Ezogelin Çorbası', 100.00, N'Nane ve pul biberli geleneksel Gaziantep usulü'),
                    (N'Çorbalar', N'Tavuk Suyu Çorbası', 115.00, N'Tel şehriyeli, limon ve karabiber eşliğinde'),
                    (N'Çorbalar', N'İşkembe Çorbası', 145.00, N'Sarımsak ve sirke soslu şefin özel tarifi'),
                    (N'Ana Yemekler', N'İskender Kebap', 340.00, N'Tırnak pide, tereyağı, domates sosu ve manda yoğurdu ile'),
                    (N'Ana Yemekler', N'Hünkar Beğendi', 360.00, N'Köz patlıcan beğendi üzerinde lokum dana kavurma'),
                    (N'Ana Yemekler', N'Ali Nazik', 350.00, N'Sarımsaklı yoğurtlu köz patlıcan yatağında baharatlı kıyma'),
                    (N'Ana Yemekler', N'Kuzu Tandır', 420.00, N'Taş fırında 6 saat pişmiş kuzu eti ve iç pilav ile'),
                    (N'Izgaralar', N'Adana Kebap', 310.00, N'Zırh kıyması, köz domates, biber ve sumaklı soğan ile'),
                    (N'Izgaralar', N'Urfa Kebap', 310.00, N'Acısız zırh kıyması, lavaş ve közlenmiş sebze ile'),
                    (N'Izgaralar', N'Kuzu Pirzola', 440.00, N'Kekikli ızgara kuzu pirzola ve tereyağlı bulgur pilavı'),
                    (N'Izgaralar', N'Karışık Izgara', 490.00, N'Adana, kuzu şiş, tavuk kanat ve ızgara köfte seçkisi'),
                    (N'Atıştırmalıklar', N'Sigara Böreği', 120.00, N'Beyaz peynirli çıtır 5 adet el açması börek'),
                    (N'Atıştırmalıklar', N'İçli Köfte', 135.00, N'Cevizli ve kıymalı 2 adet kızarmış Gaziantep içli köfte'),
                    (N'Atıştırmalıklar', N'Baharatlı Patates', 105.00, N'Kekikli altın patates kızartması ve süzme yoğurt sos'),
                    (N'Atıştırmalıklar', N'Paçanga Böreği', 155.00, N'Pastırmalı ve kaşarlı sıcak çıtır börek'),
                    (N'Tatlılar', N'Fıstıklı Künefe', 195.00, N'Antep fıstığı ve Maraş dondurması eşliğinde sıcak künefe'),
                    (N'Tatlılar', N'Antep Fıstıklı Baklava', 210.00, N'Günlük 40 kat el açması çıtır fıstıklı baklava (4 dilim)'),
                    (N'Tatlılar', N'Fırın Sütlaç', 130.00, N'Taş fırında üzeri nar gibi kızarmış, fındık parçalı'),
                    (N'Tatlılar', N'Katmer', 220.00, N'İncecik hamurda bol kaymak ve taze Antep fıstığı'),
                    (N'Sıcak İçecekler', N'Türk Kahvesi', 85.00, N'Bakır cezvede közde pişmiş, lokum ve su ile'),
                    (N'Sıcak İçecekler', N'Demleme Çay', 35.00, N'İnce belli bardakta taze Rize çayı'),
                    (N'Sıcak İçecekler', N'Salep', 95.00, N'Tarçınlı hakiki Maraş orkide salebi'),
                    (N'Sıcak İçecekler', N'Ihlamur Çayı', 75.00, N'Limon ve bal eşliğinde doğal yaprak ıhlamur'),
                    (N'Soğuk İçecekler', N'Ev Yapımı Limonata', 80.00, N'Taze nane yapraklı, buzlu ev yapımı limonata'),
                    (N'Soğuk İçecekler', N'Yayık Ayran', 55.00, N'Bakır maşrapada bol köpüklü doğal yayık ayran'),
                    (N'Soğuk İçecekler', N'Nar Şerbeti', 85.00, N'Taze sıkım nar ve karanfil aromalı soğuk Osmanlı şerbeti'),
                    (N'Soğuk İçecekler', N'Şalgam Suyu', 55.00, N'Adana usulü soğuk acılı veya acısız şalgam');

                IF NOT EXISTS (SELECT 1 FROM Siparisler)
                BEGIN
                    DECLARE @s1 INT, @s2 INT, @s3 INT;
                    INSERT INTO Siparisler (MasaAdi, Tarih, ToplamTutar, Durum) VALUES (N'Masa 3', DATEADD(MINUTE, -45, GETDATE()), 730.00, N'Hazırlanıyor');
                    SET @s1 = SCOPE_IDENTITY();
                    INSERT INTO SiparisDetay (SiparisId, UrunAdi, Adet, BirimFiyat, AraToplam) VALUES
                        (@s1, N'Adana Kebap', 2, 310.00, 620.00),
                        (@s1, N'Yayık Ayran', 2, 55.00, 110.00);

                    INSERT INTO Siparisler (MasaAdi, Tarih, ToplamTutar, Durum) VALUES (N'Masa 5', DATEADD(MINUTE, -25, GETDATE()), 630.00, N'Teslim Edildi');
                    SET @s2 = SCOPE_IDENTITY();
                    INSERT INTO SiparisDetay (SiparisId, UrunAdi, Adet, BirimFiyat, AraToplam) VALUES
                        (@s2, N'İskender Kebap', 1, 340.00, 340.00),
                        (@s2, N'Fıstıklı Künefe', 1, 195.00, 195.00),
                        (@s2, N'Mercimek Çorbası', 1, 95.00, 95.00);

                    INSERT INTO Siparisler (MasaAdi, Tarih, ToplamTutar, Durum) VALUES (N'Masa 1', DATEADD(MINUTE, -10, GETDATE()), 770.00, N'Hazırlanıyor');
                    SET @s3 = SCOPE_IDENTITY();
                    INSERT INTO SiparisDetay (SiparisId, UrunAdi, Adet, BirimFiyat, AraToplam) VALUES
                        (@s3, N'Karışık Izgara', 1, 490.00, 490.00),
                        (@s3, N'Sigara Böreği', 1, 120.00, 120.00),
                        (@s3, N'Ev Yapımı Limonata', 2, 80.00, 160.00);
                END";

            using SqlCommand cmd = new SqlCommand(seedSql, baglanti);
            cmd.ExecuteNonQuery();
        }
    }
}
