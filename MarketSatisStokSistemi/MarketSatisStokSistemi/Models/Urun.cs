using System;

namespace MarketSatisStokSistemi.Models
{
    public class Urun
    {
        public int UrunID { get; set; }
        public string Barkod { get; set; }
        public string UrunAdi { get; set; }
        public int KategoriID { get; set; }
        public decimal BirimFiyat { get; set; }
        public int StokMiktari { get; set; }
        public int KritikStok { get; set; }
        public decimal KdvOrani { get; set; }
        public DateTime? SonKullanmaTarihi { get; set; }
        public int? GarantiSuresiAy { get; set; }

        // Aşırı Yüklenmiş Kurucu 1: Temel bilgilerle ürün oluşturur (Stok=0, Varsayılan Kategori=1)
        public Urun(string barkod, string ad, decimal fiyat)
            : this(barkod, ad, fiyat, 0, 1)
        {
        }

        // Aşırı Yüklenmiş Kurucu 2: Tüm temel alanlarla ve doğrulamalarla ürün oluşturur
        public Urun(string barkod, string ad, decimal fiyat, int stok, int kategoriId)
        {
            if (string.IsNullOrWhiteSpace(barkod))
                throw new ArgumentException("Barkod alanı boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Ürün adı boş bırakılamaz.");

            if (fiyat <= 0)
                throw new ArgumentException("Birim fiyat 0'dan büyük olmalıdır.");

            if (stok < 0)
                throw new ArgumentException("Stok miktarı negatif olamaz.");

            if (kategoriId <= 0)
                throw new ArgumentException("Geçerli bir kategori seçilmelidir.");

            Barkod = barkod.Trim();
            UrunAdi = ad.Trim();
            BirimFiyat = fiyat;
            StokMiktari = stok;
            KategoriID = kategoriId;
            KritikStok = 10;
            KdvOrani = 20.00m;
        }

        // Hafta 3'te alt sınıflarda (Gida, Temizlik, Elektronik) override edilecek virtual metotlar
        public virtual decimal KdvHesapla()
        {
            return BirimFiyat * (KdvOrani / 100m);
        }

        public virtual string BilgiYaz()
        {
            return $"{Barkod} - {UrunAdi} | Fiyat: {BirimFiyat:N2} TL | Stok: {StokMiktari}";
        }

        public bool StokYeterliMi(int adet)
        {
            return adet > 0 && StokMiktari >= adet;
        }
    }
}