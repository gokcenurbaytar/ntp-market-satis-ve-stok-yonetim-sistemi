using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MarketSatisStokSistemi.Models
{
    public class Sepet
    {
        private readonly List<SepetKalemi> _kalemler = new List<SepetKalemi>();

        public IReadOnlyList<SepetKalemi> Kalemler => _kalemler.AsReadOnly();
        public List<Urun> Urunler => _kalemler.Select(k => k.Urun).ToList();

        public Fiyat IndirimTutari { get; private set; } = new Fiyat(0m);
        public decimal KampanyaOrani { get; private set; } = 0m;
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

            if (KampanyaOrani > 0m)
            {
                KampanyaIndirimiUygula(KampanyaOrani);
            }
        }

        public void UrunCikar(int urunId)
        {
            SepetKalemi kalem = _kalemler.FirstOrDefault(k => k.Urun.UrunID == urunId);
            if (kalem != null)
            {
                _kalemler.Remove(kalem);
            }

            if (_kalemler.Count == 0)
            {
                KampanyaOrani = 0m;
                IndirimTutari = new Fiyat(0m);
            }
            else if (KampanyaOrani > 0m)
            {
                KampanyaIndirimiUygula(KampanyaOrani);
            }
        }

        public void IndirimUygula(decimal indirimTutari)
        {
            Fiyat indirim = new Fiyat(indirimTutari);
            Fiyat brutToplam = AraToplam + ToplamKdv;

            if (indirim > brutToplam)
                throw new ArgumentException("İndirim tutarı sepet toplamından büyük olamaz.");

            KampanyaOrani = 0m;
            IndirimTutari = indirim;
        }

        public void KampanyaIndirimiUygula(decimal oran)
        {
            if (oran < 0m || oran >= 1m)
                throw new ArgumentException("Kampanya oranı %0 ile %100 arasında olmalıdır.");

            Fiyat brutToplam = AraToplam + ToplamKdv;
            KampanyaOrani = oran;
            IndirimTutari = brutToplam * oran;
        }

        public void Temizle()
        {
            _kalemler.Clear();
            KampanyaOrani = 0m;
            IndirimTutari = new Fiyat(0m);
        }

        public List<string> PolimorfikFisSatirlariGetir()
        {
            return _kalemler
                .Select(k => $"{k.Urun.BilgiYaz()} | Adet: {k.Adet} | Satır Toplam: {k.SatirToplam}")
                .ToList();
        }

        public string FisMetniOlustur(string fisNo, string odemeTuru)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("==========================================================");
            sb.AppendLine("                MARKET SATIŞ VE STOK SİSTEMİ              ");
            sb.AppendLine("==========================================================");
            sb.AppendLine($"Fiş No      : {fisNo}");
            sb.AppendLine($"Tarih       : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine($"Ödeme Türü  : {odemeTuru}");
            sb.AppendLine("----------------------------------------------------------");

            foreach (SepetKalemi kalem in _kalemler)
            {
                sb.AppendLine($"{kalem.Urun.UrunAdi} ({kalem.Urun.GetType().Name})");
                sb.AppendLine($"   {kalem.Adet} x {kalem.BirimFiyat}  (KDV %{kalem.Urun.KdvOrani:0.##}: {kalem.KdvTutari})  =  {kalem.SatirToplam}");
            }

            sb.AppendLine("----------------------------------------------------------");
            sb.AppendLine($"Ara Toplam  : {AraToplam}");
            sb.AppendLine($"Toplam KDV  : {ToplamKdv}");

            if (KampanyaOrani > 0m)
                sb.AppendLine($"Kampanya    : %{KampanyaOrani * 100:0.##} İndirim (-{IndirimTutari})");
            else if (IndirimTutari.Tutar > 0m)
                sb.AppendLine($"İndirim     : -{IndirimTutari}");

            sb.AppendLine($"GENEL TOPLAM: {GenelToplam}");
            sb.AppendLine("==========================================================");
            return sb.ToString();
        }
    }
}