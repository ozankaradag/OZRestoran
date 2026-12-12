# OZ RESTAURANT — Restoran Takip Sistemi

C# Windows Forms (`.NET 10`) ve SQL Server LocalDB (`Microsoft.Data.SqlClient`) kullanılarak geliştirilmiş restoran menü, sipariş ve sipariş takip uygulaması.

## Ekranlar

- **`FrmHosgeldiniz`**: Müşteri için şifresiz menü/sipariş girişi ve aynı formda `Admin & Personel Girişi` ekranı.
- **`FrmMenu`**: 7 kategorili (`Çorbalar`, `Ana Yemekler`, `Izgaralar`, `Atıştırmalıklar`, `Tatlılar`, `Sıcak İçecekler`, `Soğuk İçecekler`) görselli menü ekranı.
- **`FrmSiparis`**: Masa veya paket siparişi oluşturma, adet seçimi, sepet yönetimi ve anlık toplam tutar hesaplama ekranı.
- **`FrmSiparisDetay`**: Yetkili personel ve admin için özet kartlar, durum filtresi, sipariş içeriği görüntüleme, **Siparişi Bitir** ile ödeme ekranı açma, `İptal Et` ve Admin'e özel sipariş silme ekranı.
- **`FrmOdeme`**: Siparişi bitirirken açılan ödeme penceresi (`Nakit Ödeme` ile anında tamamlama; `POS Makinesi / QR` ile ekranda QR kod gösterip onaylama).

## Veritabanı

Uygulama ilk açılışta `(LocalDB)\MSSQLLocalDB` üzerinde `RestoranDB.mdf` veritabanını ve 4 tabloyu otomatik olarak oluşturur (`Kullanicilar` ve `Urunler` varsayılan verilerle başlar; `Siparisler` boş başlar ve sadece yeni sipariş eklendikçe kayıt alır; `OdemeYontemi` alanı `Bekliyor` / `Nakit` / `POS / QR` bilgisini tutar):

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
