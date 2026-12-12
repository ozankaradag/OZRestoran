# OZ RESTAURANT — Restoran Takip Sistemi

C# Windows Forms (`.NET 10`) ve SQL Server LocalDB (`Microsoft.Data.SqlClient`) kullanılarak geliştirilmiş restoran menü, sipariş ve sipariş takip uygulaması.

## Ekranlar

- **`FrmHosgeldiniz`**: Müşteri için şifresiz menü/sipariş girişi ve aynı formda `Admin & Personel Girişi` ekranı.
- **`FrmMenu`**: 7 kategorili (`Çorbalar`, `Ana Yemekler`, `Izgaralar`, `Atıştırmalıklar`, `Tatlılar`, `Sıcak İçecekler`, `Soğuk İçecekler`) görselli menü ekranı.
- **`FrmSiparis`**: Masa veya paket siparişi oluşturma, adet seçimi, sepet yönetimi ve anlık toplam tutar hesaplama ekranı.
- **`FrmSiparisDetay`**: Yetkili personel ve admin için özet kartlar, durum filtresi, sipariş içeriği görüntüleme, durum güncelleme (`Teslim Edildi`, `İptal Et`) ve Admin'e özel sipariş silme ekranı.

## Veritabanı

Uygulama ilk açılışta `(LocalDB)\MSSQLLocalDB` üzerinde `RestoranDB.mdf` veritabanını ve 4 tabloyu otomatik olarak oluşturur ve örnek verilerle doldurur:

- `Kullanicilar`
- `Urunler`
- `Siparisler`
- `SiparisDetay`

## Hazır Giriş Bilgileri

| Rol | Kullanıcı Adı | Şifre |
|---|---|---|
| Admin | `admin` | `1234` |
| Garson | `garson` | `1234` |

## Çalıştırma

1. Bilgisayarda **SQL Server LocalDB (`(LocalDB)\MSSQLLocalDB`)** ve **.NET 10 Desktop Runtime / Visual Studio** kurulu olmalıdır.
2. `OZRestoran.slnx` dosyasını Visual Studio ile açın ve `F5` ile çalıştırın.
