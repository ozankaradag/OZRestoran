# OZ RESTAURANT — Restoran Takip Sistemi

C# Windows Forms (`.NET 10`) ve SQL Server LocalDB (`Microsoft.Data.SqlClient`) kullanılarak geliştirilmiş restoran menü, sipariş ve sipariş takip uygulaması.

## Ekranlar

- **`FrmHosgeldiniz`**: Müşteri için sade açılış ekranı (menüye/siparişe şifresiz geçiş; köşede küçük `Yetkili Girişi` butonu).
- **`FrmGiris`**: `Yetkili Girişi` butonuna basılınca açılan ayrı kullanıcı adı/şifre giriş penceresi.
- **`FrmMenu`**: 7 kategorili (`Çorbalar`, `Ana Yemekler`, `Izgaralar`, `Atıştırmalıklar`, `Tatlılar`, `Sıcak İçecekler`, `Soğuk İçecekler`) görselli menü ekranı.
- **`FrmSiparis`**: Masa veya paket siparişi oluşturma, adet seçimi, sepet yönetimi ve anlık toplam tutar hesaplama ekranı.
- **`FrmSiparisDetay`**: Yetkili kullanıcılar için özet kartlar, durum filtresi, `Masalar` haritasına geçiş, sipariş içeriği görüntüleme, **Siparişi Bitir** ile ödeme ekranı açma, `İptal Et` ve `Siparişi Sil` ekranı.
- **`FrmMasalar`**: `Masa 1` – `Masa 10` için canlı **BOŞ (yeşil)** / **DOLU + açık hesap tutarı (kırmızı)** görsel masa haritası (masaya tıklayınca o masa seçili olarak `FrmSiparis` açılır).
- **`FrmOdeme`**: Siparişi bitirirken açılan ödeme penceresi (`Nakit Ödeme` ile anında tamamlama; `POS / Kredi Kartı` ile kart bilgileri girişi ve onaylama).

## Veritabanı

Uygulama ilk açılışta `(LocalDB)\MSSQLLocalDB` üzerinde `RestoranDB.mdf` veritabanını ve 4 tabloyu otomatik olarak oluşturur (`Kullanicilar` ve `Urunler` varsayılan verilerle başlar; `Siparisler` boş başlar ve sadece yeni sipariş eklendikçe kayıt alır; `OdemeYontemi` alanı `Bekliyor` / `Nakit` / `Kredi Kartı` bilgisini tutar):

- `Kullanicilar`
- `Urunler`
- `Siparisler`
- `SiparisDetay`

## Hazır Giriş Bilgileri

| Kullanıcı Adı | Şifre |
|---|---|
| `admin` | `1234` |
| `garson` | `1234` |

## Çalıştırma

1. Bilgisayarda **SQL Server LocalDB (`(LocalDB)\MSSQLLocalDB`)** ve **.NET 10 Desktop Runtime / Visual Studio** kurulu olmalıdır.
2. `OZRestoran.slnx` dosyasını Visual Studio ile açın ve `F5` ile çalıştırın.
