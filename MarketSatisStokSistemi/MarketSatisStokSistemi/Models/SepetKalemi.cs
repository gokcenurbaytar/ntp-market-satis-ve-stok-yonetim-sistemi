using System;

namespace MarketSatisStokSistemi.Models
{
    public class SepetKalemi
    {
        public Urun Urun { get; private set; }
        public int Adet { get; private set; }

        public Fiyat BirimFiyat => new Fiyat(Urun.BirimFiyat);
        public Fiyat AraToplam => BirimFiyat * Adet;
        public Fiyat KdvTutari => new Fiyat(Urun.KdvHesapla()) * Adet;
        public Fiyat SatirToplam => AraToplam + KdvTutari;

        public SepetKalemi(Urun urun, int adet)
        {
            if (urun == null)
                throw new ArgumentNullException(nameof(urun), "Sepete eklenecek ürün boş olamaz.");

            if (adet <= 0)
                throw new ArgumentException("Ürün adedi en az 1 olmalıdır.");

            if (!urun.StokYeterliMi(adet))
                throw new InvalidOperationException($"'{urun.UrunAdi}' için yeterli stok yok. Mevcut stok: {urun.StokMiktari}");

            Urun = urun;
            Adet = adet;
        }

        public void AdetArtir(int miktar = 1)
        {
            if (miktar <= 0)
                throw new ArgumentException("Artış miktarı 0'dan büyük olmalıdır.");

            int yeniAdet = Adet + miktar;
            if (!Urun.StokYeterliMi(yeniAdet))
                throw new InvalidOperationException($"'{Urun.UrunAdi}' için stok yetersiz. Maksimum eklenebilecek: {Urun.StokMiktari}");

            Adet = yeniAdet;
        }
    }
}