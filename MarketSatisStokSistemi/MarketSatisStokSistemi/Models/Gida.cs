using System;

namespace MarketSatisStokSistemi.Models
{
    public class Gida : Urun
    {
        public Gida(string barkod, string ad, decimal fiyat, int stok, DateTime sonKullanmaTarihi)
            : base(barkod, ad, fiyat, stok, 1)
        {
            KdvOrani = 1.00m; // Temel gıda KDV oranı (%1)
            SonKullanmaTarihi = sonKullanmaTarihi.Date;
        }

        public bool SktGecmisMi()
        {
            return SonKullanmaTarihi.HasValue && SonKullanmaTarihi.Value.Date < DateTime.Today;
        }

        public override decimal KdvHesapla()
        {
            return BirimFiyat * (KdvOrani / 100m);
        }

        public override string BilgiYaz()
        {
            string sktBilgi = SonKullanmaTarihi.HasValue
                ? SonKullanmaTarihi.Value.ToString("dd.MM.yyyy")
                : "Belirtilmemiş";

            return $"[Gıda] {base.BilgiYaz()} | KDV: %{KdvOrani:0.##} | SKT: {sktBilgi}";
        }
    }
}