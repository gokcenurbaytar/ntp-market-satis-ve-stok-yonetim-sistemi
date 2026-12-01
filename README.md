# Market Satış ve Stok Yönetim Sistemi

**Nesne Yönelimli Programlama** dersi kapsamında geliştirilen **Market Satış ve Stok Yönetim Sistemi** dönem projesi. C# (.NET Framework Windows Forms) ve SQL Server kullanılarak ürün yönetimi, barkod ile arama, stok takibi, kategori bazlı KDV hesaplamaları ve satış/fiş süreçlerini adım adım hayata geçirmeyi amaçlar.

## Kullanılan Teknolojiler ve Mimari

* **Programlama Dili ve Arayüz:** C# (.NET Framework Windows Forms)
* **Veritabanı:** SQL Server (`MarketSatisStokDB`)
* **Klasör ve Katman Yapısı:**
  * `MarketSatisStokSistemi/Data/` — Veritabanı bağlantı ve parametreli sorgu sınıfı (`VeriTabani.cs`)
  * `MarketSatisStokSistemi/Models/` — Nesne yönelimli model sınıfları (`Urun.cs` ve ilerleyen haftalarda eklenecek alt sınıflar)
  * `MarketSatisStokSistemi/Forms/` — Kullanıcı arayüz ekranları (`FrmUrunYonetim.cs`, `FrmUrunForm.cs`)
  * `database/` — Tabloları, kısıtları ve 25 örnek ürünü oluşturan kurulum betiği (`MarketSatisStok_Kurulum.sql`)
  * `docs/` — Sistem analizi, ER diyagramları ve UML sınıf diyagramı belgeleri

## Veritabanı Yapısı (5 Tablo, 1:N İlişkiler)

* `Kategoriler` — Kategori kimliği, adı ve varsayılan KDV oranı (`Gıda`, `Temizlik`, `Elektronik`)
* `Urunler` — Barkod, ürün adı, kategori bağlantısı, birim fiyat, stok miktarı, kritik stok, KDV oranı, SKT ve garanti süresi
* `Satislar` — Fiş numarası, satış tarihi, ara toplam, toplam KDV, indirim, genel toplam ve ödeme türü
* `SatisKalemleri` — Fiş satır detayları, adet, satış anındaki fiyat/KDV ve satır toplamı
* `StokHareketleri` — Ürün bazlı `GIRIS` ve `CIKIS` hareket kayıtları

## Haftalık İlerleme

* **Hafta 1:** Rol ve iş akışı analizi, fiziksel/senaryo ER diyagramları, UML sınıf diyagramı, SQL veritabanı kurulumu ve proje klasör iskeleti
* **Hafta 2:** Parametreli `VeriTabani` sınıfı, aşırı yüklenmiş kurucular ve `ArgumentException` doğrulaması içeren `Urun` sınıfı, `FrmUrunYonetim` (`DataGridView` + barkod arama + silme) ve ayrı `FrmUrunForm` (ekleme/güncelleme)
* **İlerleyen Haftalar:** Türetilmiş ürün sınıfları (`Gida`, `Temizlik`, `Elektronik`), çok şekilli `KdvHesapla()`, `Fiyat` operatör aşırı yüklemeleri, sepet yönetimi ve satış/fiş ekranları
