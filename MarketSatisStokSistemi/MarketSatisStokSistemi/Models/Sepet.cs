using System;
using System.Collections.Generic;
using System.Linq;

namespace MarketSatisStokSistemi.Models
{
    public class Sepet
    {
        private readonly List<SepetKalemi> _kalemler = new List<SepetKalemi>();

        public IReadOnlyList<SepetKalemi> Kalemler => _kalemler.AsReadOnly();
        public Fiyat IndirimTutari { get; private set; } = new Fiyat(0m);
        public bool BosMu => _kalemler.Count == 0;

        public Fiyat AraToplam
        {
            get
            {
                Fiyat toplam = new Fiyat(0m);
                foreach (var kalem in _kalemler)
                {
                    toplam += kalem.AraToplam;
                }
                return toplam;
            }
        }

        public Fiyat ToplamKdv
        {
            get
            {
                Fiyat toplamKdv = new Fiyat(0m);
                foreach (var kalem in _kalemler)
                {
                    toplamKdv += kalem.KdvTutari;
                }
                return toplamKdv;
            }
        }

        public Fiyat GenelToplam
        {
            get
            {
                Fiyat brutToplam = AraToplam + ToplamKdv;
                if (IndirimTutari > brutToplam)
                    return new Fiyat(0m);

                return brutToplam - IndirimTutari;
            }
        }

        public void UrunEkle(Urun urun, int adet = 1)
        {
            if (urun == null)
                throw new ArgumentNullException(nameof(urun));

            if (urun is Gida gida && gida.SktGecmisMi())
                throw new InvalidOperationException($"'{gida.UrunAdi}' ürününün son kullanma tarihi geçmiş, satılamaz!");

            SepetKalemi mevcut = _kalemler.FirstOrDefault(k => k.Urun.UrunID == urun.UrunID);
            if (mevcut != null)
            {
                mevcut.AdetArtir(adet);
            }
            else
            {
                _kalemler.Add(new SepetKalemi(urun, adet));
            }
        }

        public void UrunCikar(int urunId)
        {
            SepetKalemi kalem = _kalemler.FirstOrDefault(k => k.Urun.UrunID == urunId);
            if (kalem != null)
            {
                _kalemler.Remove(kalem);
            }
        }

        public void IndirimUygula(decimal indirimTutari)
        {
            Fiyat indirim = new Fiyat(indirimTutari);
            Fiyat brutToplam = AraToplam + ToplamKdv;

            if (indirim > brutToplam)
                throw new ArgumentException("İndirim tutarı sepet toplamından büyük olamaz.");

            IndirimTutari = indirim;
        }

        public void Temizle()
        {
            _kalemler.Clear();
            IndirimTutari = new Fiyat(0m);
        }

        // Her alt sınıfın (Gida, Temizlik, Elektronik) override ettiği BilgiYaz() metodunu çağırır
        public List<string> PolimorfikFisSatirlariGetir()
        {
            return _kalemler
                .Select(k => $"{k.Urun.BilgiYaz()} | Adet: {k.Adet} | Satır Toplam: {k.SatirToplam}")
                .ToList();
        }
    }
}