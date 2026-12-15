# Market Satış ve Stok Yönetim Sistemi

**Nesne Yönelimli Programlama** dersi kapsamında geliştirilen **Market Satış ve Stok Yönetim Sistemi**; C# (.NET Framework Windows Forms), Microsoft SQL Server ve Google Gemini API kullanılarak hazırlanmış katmanlı bir masaüstü otomasyonudur.

Sistem; barkod tabanlı ürün ve kategori yönetimini, son kullanma tarihi (SKT) ve kritik stok denetimini, indirimli kasa satış ve fiş süreçlerini, ilişkisel veritabanı raporlamasını ve yapay zeka destekli stok/satış analizini tek çatı altında birleştirir.

---

## Temel Özellikler

* **Ürün ve Stok Yönetimi (`FrmUrunYonetim`, `FrmUrunForm`):** Ürün ekleme, güncelleme, silme (ilişkili kayıt korumalı), barkod veya ürün adına göre anlık arama, kategori bazlı filtreleme ve kritik stok seviyesinin altına düşen ürünlerin kırmızı satır uyarısıyla vurgulanması.
* **Barkodlu Kasa ve Satış Ekranı (`FrmSatis`, `FrmFisOnizleme`):** Barkod okutarak sepete ürün ekleme, tarihi geçmiş gıda ürünlerinin satışını otomatik engelleme, `%10` kampanya indirimi uygulama, `Nakit` / `Kredi Kartı` ödeme seçenekleri, fiş önizleme ve `Logs/fis_log.txt` dosyasına otomatik fiş kaydı.
* **Raporlar ve Hızlı Stok Girişi (`FrmRaporlar`):** Günlük ciro, fiş sayısı, kritik stok ve SKT uyarı özetleri; kritik stoktaki ürünlere tek tıkla stok girişi yapabilme; en çok satan ürünler, geçmiş satış fişleri ve stok hareketleri (`GIRIS`/`CIKIS`) dökümü.
* **Yapay Zeka Destekli İş Analizi (`GeminiAnalizServisi`):** Anlık veritabanı istatistiklerini (kritik stoklar, SKT riski taşıyan ürünler, satış hızları) Google Gemini API'ye aktararak acil sipariş önerileri, SKT/fire önleme aksiyonları ve kârlılık yorumu üretme.

---

## Nesne Yönelimli Programlama (OOP) Yapısı

Projede ders kapsamında hedeflenen temel nesne yönelimli programlama prensipleri doğrudan iş kurallarına entegre edilmiştir:

| OOP Kavramı | Uygulandığı Sınıf / Yapı | Projede Kullanım Amacı |
| :--- | :--- | :--- |
| **Kapsülleme (Encapsulation)** | `Urun`, `Fiyat` | Negatif birim fiyat, negatif stok miktarı ve hatalı veri girişlerinin `ArgumentException` ile engellenmesi. |
| **Kurucu Aşırı Yükleme (Constructor Overloading)** | `Urun` | Yeni ürün oluşturma ve veritabanından mevcut ürünü yükleme senaryoları için farklı parametreli yapıcı metotlar. |
| **Kalıtım (Inheritance)** | `Urun` → `Gida`, `Temizlik`, `Elektronik` | Ortak ürün özelliklerinin temel sınıfta toplanması; `Gida` için `SonKullanmaTarihi` ve `SktyiGectiMi()`, `Elektronik` için `GarantiSuresiAy` alanlarının özelleştirilmesi. |
| **Çok Biçimlilik (Polymorphism)** | `KdvHesapla()`, `BilgiYaz()`, `Sepet` | Kategoriye göre farklılaşan KDV ve ürün bilgi çıktılarının `virtual` / `override` metotlarla yönetilmesi ve sepette ortak `Urun` referansı üzerinden işlenmesi. |
| **Operatör Aşırı Yükleme (Operator Overloading)** | `Fiyat` | Fiyat nesneleri üzerinde `+`, `-`, `*` (adet çarpımı ve indirim oranı hesabı), `<`, `>`, `==`, `!=` operatörlerinin tanımlanması. |
| **Kaynak Yönetimi ve Transaction (`IDisposable`)** | `SatisIslem` | `using` bloğu ile veritabanı işleminin (`SqlTransaction`) yönetilmesi; hata durumunda `Rollback`, başarılı kapanışta otomatik fiş logu yazımı. |

---

## Mimari ve Klasör Yapısı

```text
ntp-market-satis-ve-stok-yonetim-sistemi/
├── database/
│   └── MarketSatisStok_Kurulum.sql          # Veritabanı, 5 tablo, kısıtlar ve 25 örnek ürün betiği
├── docs/
│   ├── Market_Satis_Stok_Hafta1_Analiz_ve_ER.docx
│   └── Market_Satis_Stok_Hafta1_Sinif_Diyagrami.docx
├── MarketSatisStokSistemi/
│   └── MarketSatisStokSistemi/
│       ├── Data/
│       │   ├── VeriTabani.cs                # Parametreli SQL Server sorgu ve bağlantı katmanı
│       │   └── SatisIslem.cs                # IDisposable & Transaction tabanlı satış/stok motoru
│       ├── Models/
│       │   ├── Urun.cs                      # Temel ürün sınıfı (Base Class)
│       │   ├── Gida.cs                      # Gıda türetilmiş sınıfı (SKT kontrolü)
│       │   ├── Temizlik.cs                  # Temizlik türetilmiş sınıfı
│       │   ├── Elektronik.cs                # Elektronik türetilmiş sınıfı (Garanti süresi)
│       │   ├── Fiyat.cs                     # Operatör aşırı yüklemeli para/fiyat sınıfı
│       │   ├── Sepet.cs                     # Sepet toplam ve indirim hesaplama sınıfı
│       │   └── SepetKalemi.cs               # Sepet satır modeli
│       ├── Services/
│       │   └── GeminiAnalizServisi.cs       # Google Gemini API stok ve satış analiz servisi
│       ├── Forms/
│       │   ├── FrmUrunYonetim.cs            # Ana ekran: ürün listeleme, arama, filtreleme
│       │   ├── FrmUrunForm.cs               # Ürün ekleme ve güncelleme formu
│       │   ├── FrmSatis.cs                  # Barkodlu kasa ve satış ekranı
│       │   ├── FrmFisOnizleme.cs            # Satış sonrası fiş önizleme penceresi
│       │   └── FrmRaporlar.cs               # Raporlar, stok girişi ve AI analiz ekranı
│       └── Program.cs
└── README.md
```

---

## Veritabanı Tasarımı (`MarketSatisStokDB`)

Veritabanı **5 ilişkisel tablo** ve **4 yabancı anahtar (`FOREIGN KEY`)** kısıtı üzerine kuruludur:

* **`Kategoriler`:** Kategori kimliği, adı ve varsayılan KDV oranı (`Gıda %1`, `Temizlik %20`, `Elektronik %20`).
* **`Urunler`:** Benzersiz barkod, ürün adı, kategori bağlantısı, birim fiyat, stok miktarı, kritik stok eşiği, KDV oranı, SKT ve garanti süresi.
* **`Satislar`:** Benzersiz fiş numarası (`FIS-YYYYMMDD-XXX`), satış tarihi, ara toplam, toplam KDV, indirim tutarı, genel toplam ve ödeme türü (`Nakit`, `Kart`, `Kredi Kartı`).
* **`SatisKalemleri`:** Fiş kalem detayları, adet, satış anındaki birim fiyat/KDV oranı ve satır toplamı.
* **`StokHareketleri`:** Ürün bazlı tüm `GIRIS` (mal kabul/hızlı stok girişi) ve `CIKIS` (kasa satışı) hareketlerinin tarih ve açıklamalı kaydı.

---

## Kurulum ve Çalıştırma

1. **Veritabanını Oluşturun:**
   * SQL Server Management Studio (SSMS) üzerinden `database/MarketSatisStok_Kurulum.sql` dosyasını açıp çalıştırın (`F5`). Betik, `MarketSatisStokDB` veritabanını, tabloları ve 25 örnek ürünü otomatik oluşturur.
2. **Bağlantı Dizesini Kontrol Edin:**
   * `MarketSatisStokSistemi/Data/VeriTabani.cs` içerisindeki `Server=localhost;Database=MarketSatisStokDB;Integrated Security=True;` bağlantı bilgisini kendi SQL Server örneğinize göre doğrulayın.
3. **Gemini API Anahtarını Tanımlayın (İsteğe Bağlı):**
   * Yapay zeka analiz sekmesini kullanmak için `GEMINI_API_KEY` ortam değişkenini tanımlayın veya uygulama içerisindeki API anahtarı kutusundan anahtarınızı kaydedin (`gemini_api_key.txt` yerel olarak saklanır ve `.gitignore` ile korunur).
4. **Projeyi Başlatın:**
   * `MarketSatisStokSistemi/MarketSatisStokSistemi.sln` çözümünü Visual Studio ile açın, derleyin ve `F5` ile çalıştırın.

---

## Geliştirme Süreci

* **Hafta 1:** Sistem analizi, iş akışları, ER diyagramları, UML sınıf diyagramı ve SQL Server veritabanı kurulum betiğinin oluşturulması.
* **Hafta 2:** Parametreli `VeriTabani` katmanı, kapsüllemeli `Urun` temel sınıfı, `FrmUrunYonetim` ana ekranı ve `FrmUrunForm` ekleme/güncelleme arayüzünün geliştirilmesi.
* **Hafta 3:** `Gida`, `Temizlik`, `Elektronik` türetilmiş sınıfları, çok biçimli `KdvHesapla()` / `BilgiYaz()` metotları ve `Fiyat` operatör aşırı yüklemelerinin yazılması.
* **Hafta 4:** `IDisposable` ve `SqlTransaction` destekli `SatisIslem` katmanı, `Sepet` yönetimi, barkodlu `FrmSatis` kasa ekranı ve `FrmFisOnizleme` modülünün tamamlanması.
* **Hafta 5:** `FrmRaporlar` yönetim ekranı, hızlı stok girişi, kritik stok görsel uyarıları ve Google Gemini API entegrasyonunun projeye eklenmesi.

---

**Geliştirici:** Gökce Nur Baytar — Marmara Üniversitesi Teknik Bilimler MYO, Yapay Zeka Operatörlüğü