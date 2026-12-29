# Market Satış ve Stok Yönetim Sistemi

C# Windows Forms ve Microsoft SQL Server kullanılarak geliştirilmiş, Nesne Yönelimli Programlama (OOP) tabanlı market satış, stok takip ve raporlama uygulamasıdır.

**Öğrenci:** Gökce Nur Baytar (`363425013`)  
**Ders:** Nesne Yönelimli Programlama 1

## Özellikler

- **Giriş ve Güvenlik:** Tuzlanmış PBKDF2 şifre özetleme (50.000 iterasyon, sabit zamanlı karşılaştırma) ve WebAuthn (Touch ID / Parmak İzi / Face ID) ile `localhost.run` HTTPS tüneli üzerinden biyometrik giriş.
- **Rol Bazlı Yetkilendirme (RBAC):** `Yönetici`, `Kasiyer` ve `Depo` rollerine göre modül erişim kısıtlamaları.
- **Kullanıcı Yönetimi:** Yalnızca `Yönetici` rolünde erişilebilen kullanıcı ekleme, aktif/pasif yapma ve şifre sıfırlama ekranı.
- **Ürün ve Stok Yönetimi:** `DataGridView` üzerinde listeleme, barkod/ad/kategori arama, ürün ekleme/güncelleme/silme ve kritik stok vurgulama.
- **Polimorfik Satış ve Fiş Sistemi:** `Gıda` (%1 KDV, SKT engeli), `Temizlik` (%20 KDV, kullanım alanı) ve `Elektronik` (%20 KDV, garanti süresi) sınıflarıyla sepet hesabı, `%10` kampanya indirimi, `SqlTransaction` ile stok düşümü, fiş önizleme ve `Logs/fis_log.txt` kaydı.
- **Kamera Barkod Okuma & Üretici:** Bilgisayar kamerasından barkod okutma ve barkod görseli oluşturma.
- **Raporlar ve Yapay Zeka Analizi:** Günlük ciro, tarih filtreli satış/kalem detayları, en çok satan ürünler (`GROUP BY`), kritik stok ve SKT yaklaşan/geçmiş gıdalar uyarı ekranı, stok hareketleri ve Gemini 2.5 Flash ile stok/satış yorumlama.

## Mimari ve Klasör Yapısı

- `Models/` — `Urun`, `Gida`, `Temizlik`, `Elektronik`, `Fiyat`, `Sepet`, `SepetKalemi`, `Kullanici`, `BiyometrikAnahtar`
- `Data/` — `VeriTabani` (parametreli sorgular), `SatisIslem` (`IDisposable`, transaction ve fiş logu)
- `Services/` — `KullaniciServisi`, `WebAuthnGirisServisi`, `GeminiAnalizServisi`
- `Forms/` — `FrmGiris`, `FrmUrunYonetim`, `FrmUrunForm`, `FrmSatis`, `FrmFisOnizleme`, `FrmRaporlar`, `FrmBarkodlar`, `FrmKameraBarkod`, `FrmKullaniciYonetim`
- `database/MarketSatisStok_Kurulum.sql` — Veritabanı, 7 tablo ve örnek veri kurulum scripti

## Veritabanı ER Diyagramı

```mermaid
erDiagram
    Kategoriler ||--o{ Urunler : icerir
    Urunler ||--o{ SatisKalemleri : satilir
    Urunler ||--o{ StokHareketleri : hareket_gorur
    Satislar ||--o{ SatisKalemleri : kapsar
    Kullanicilar ||--o{ BiyometrikAnahtarlar : sahip_olur

    Kategoriler {
        int KategoriID PK
        nvarchar KategoriAdi
    }
    Urunler {
        int UrunID PK
        nvarchar Barkod
        nvarchar UrunAdi
        int KategoriID FK
        decimal BirimFiyat
        int StokMiktari
        int KritikStok
        decimal KdvOrani
        date SonKullanmaTarihi
        int GarantiSuresiAy
    }
    Satislar {
        int SatisID PK
        nvarchar FisNo
        datetime SatisTarihi
        decimal AraToplam
        decimal ToplamKdv
        decimal IndirimTutari
        decimal GenelToplam
        nvarchar OdemeTuru
    }
    SatisKalemleri {
        int SatisID FK
        int UrunID FK
        int Adet
        decimal BirimFiyat
        decimal KdvOrani
        decimal SatirToplam
    }
    StokHareketleri {
        int HareketID PK
        int UrunID FK
        nvarchar HareketTuru
        int Miktar
        datetime HareketTarihi
        nvarchar Aciklama
    }
    Kullanicilar {
        int KullaniciID PK
        nvarchar KullaniciAdi
        nvarchar AdSoyad
        nvarchar Rol
        nvarchar SifreSalt
        nvarchar SifreHash
        bit Aktif
        datetime OlusturmaTarihi
    }
    BiyometrikAnahtarlar {
        int AnahtarID PK
        int KullaniciID FK
        nvarchar RpId
        nvarchar CredentialId
        nvarchar PublicKeyVerisi
        nvarchar CihazNotu
        bigint SignCount
        datetime OlusturmaTarihi
    }
```

## Sınıf Diyagramı

```mermaid
classDiagram
    class Urun {
        +int UrunID
        +string Barkod
        +string UrunAdi
        +int KategoriID
        +decimal BirimFiyat
        +int StokMiktari
        +int KritikStok
        +decimal KdvOrani
        +Urun(string barkod, string ad, decimal fiyat)
        +Urun(string barkod, string ad, decimal fiyat, int stok, int kategoriId)
        +virtual decimal KdvHesapla()
        +virtual string BilgiYaz()
        +bool StokYeterliMi(int adet)
    }
    class Gida {
        +DateTime SonKullanmaTarihi
        +bool SktGecmisMi()
        +override decimal KdvHesapla()
        +override string BilgiYaz()
    }
    class Temizlik {
        +string KullanimAlani
        +override decimal KdvHesapla()
        +override string BilgiYaz()
    }
    class Elektronik {
        +int GarantiSuresiAy
        +override decimal KdvHesapla()
        +override string BilgiYaz()
    }
    class Fiyat {
        +decimal Tutar
        +Fiyat()
        +Fiyat(decimal tutar)
        +Fiyat KdvTutariHesapla(decimal kdvOrani)
        +bool Equals(object obj)
        +int GetHashCode()
        +string ToString()
    }
    note for Fiyat "Operator overloading: aritmetik ve karsilastirma operatorleri"
    class SepetKalemi {
        +Urun Urun
        +int Adet
        +Fiyat BirimFiyat
        +Fiyat AraToplam
        +Fiyat KdvTutari
        +Fiyat SatirToplam
        +void AdetArtir(int miktar)
    }
    class Sepet {
        +IReadOnlyList~SepetKalemi~ Kalemler
        +Fiyat IndirimTutari
        +decimal KampanyaOrani
        +Fiyat AraToplam
        +Fiyat ToplamKdv
        +Fiyat GenelToplam
        +void UrunEkle(Urun urun, int adet)
        +void UrunCikar(int urunId)
        +void IndirimUygula(decimal indirimTutari)
        +void KampanyaIndirimiUygula(decimal oran)
        +void Temizle()
        +List~string~ PolimorfikFisSatirlariGetir()
        +string FisMetniOlustur(string fisNo, string odemeTuru)
    }
    class IDisposable {
        <<interface>>
        +void Dispose()
    }
    class SatisIslem {
        +string SonFisMetni
        +string SatisiTamamla(Sepet sepet, string odemeTuru)
        +void Dispose()
    }
    class VeriTabani {
        +ExecuteQuery()
        +ExecuteNonQuery()
    }
    class KullaniciServisi {
        +TablolariVeVarsayilanlariHazirla()
        +TumKullanicilariGetir()
        +KullaniciEkle()
        +SifreIleDogrula()
        +BiyometrikAnahtarKaydet()
    }

    Urun <|-- Gida
    Urun <|-- Temizlik
    Urun <|-- Elektronik
    IDisposable <|.. SatisIslem
    Sepet *-- SepetKalemi
    SepetKalemi --> Urun
    SepetKalemi ..> Fiyat
    Sepet ..> Fiyat
    SatisIslem ..> Sepet
    KullaniciServisi ..> VeriTabani
```

> `Fiyat` sınıfında aşırı yüklenen operatörler: `+`, `-`, `*` (`int` ve `decimal`), `==`, `!=`, `<`, `>`, `<=`, `>=`.

## Kurulum ve Çalıştırma

1. SQL Server'da `database/MarketSatisStok_Kurulum.sql` scriptini çalıştırarak `MarketSatisStokDB` veritabanını oluşturun *(veya teslim edilen `MarketSatisStokDB.bak` yedeğini SSMS üzerinden geri yükleyin)*.
2. Çözüm dosyasını Visual Studio ile açın ve NuGet paketlerini geri yükleyin.
3. Gerekirse `Data/VeriTabani.cs` ve `Data/SatisIslem.cs` içindeki bağlantı dizesini kendi SQL Server örneğinize göre güncelleyin (varsayılan: `Server=localhost;Database=MarketSatisStokDB;Trusted_Connection=True;TrustServerCertificate=True;`).
4. Uygulamayı **`F5`** ile başlatın. İlk açılışta `Kullanicilar` ve `BiyometrikAnahtarlar` tabloları eksikse otomatik oluşturulur ve varsayılan hesaplar eklenir.

### Varsayılan Hesaplar

| Rol | Kullanıcı Adı | Şifre | Yetki |
| --- | --- | --- | --- |
| Yönetici | `gokce` | `1234` | Tüm modüller + Kullanıcı Yönetimi |
| Kasiyer | `kasiyer` | `1234` | Satış / Kasa ve Ürün Listeleme |
| Depo | `depo` | `1234` | Ürün Yönetimi ve Raporlar |

> **Not:** Gemini analiz sekmesi için kendi API anahtarınızı arayüzden girmeniz gerekir; yerel anahtar dosyası, `packages/`, `bin/`, `obj/` ve `.bak` yedeği depoya dahil edilmez. WebAuthn biyometrik giriş için giriş ekranındaki `Tüneli Başlat (HTTPS)` butonu kullanılır.

## Kullanılan OOP Konuları

| OOP Konusu | Sınıf ve Dosya | Kullanım Detayı |
| --- | --- | --- |
| Kapsülleme | `Models/Fiyat.cs`, `Models/Sepet.cs`, `Models/SepetKalemi.cs` | `private set` ve `IReadOnlyList` kullanımı |
| Aşırı Yüklenmiş Kurucu ve Doğrulama | `Models/Urun.cs`, `Models/Fiyat.cs`, `Models/Elektronik.cs` | İkişer kurucu ve geçersiz veride `ArgumentException` |
| Kalıtım | `Models/Urun.cs` → `Gida`, `Temizlik`, `Elektronik` | Ortak alanlar taban sınıfta; SKT, kullanım alanı ve garanti alt sınıflarda |
| Çok Şekillilik | `Models/Urun.cs`, `Models/Sepet.cs`, `Forms/FrmSatis.cs` | `virtual` / `override` `KdvHesapla()` ve `BilgiYaz()` |
| Operatör Yeniden Tanımlama | `Models/Fiyat.cs` | `+`, `-`, `*`, `==`, `!=`, `<`, `>`, `<=`, `>=` |
| `IDisposable` ve Loglama | `Data/SatisIslem.cs`, `Services/WebAuthnGirisServisi.cs` | `Logs/fis_log.txt` kaydı, hatada `Rollback()`, tünel/bağlantı temizliği |
| Katmanlı Erişim ve Güvenlik | `Data/VeriTabani.cs`, `Services/KullaniciServisi.cs` | Parametreli sorgular, tuzlanmış PBKDF2 ve WebAuthn |
| Rol Bazlı Yetkilendirme (RBAC) | `Program.cs`, `Forms/FrmKullaniciYonetim.cs` | `Yonetici`, `Kasiyer`, `Depo` rol kontrolleri |