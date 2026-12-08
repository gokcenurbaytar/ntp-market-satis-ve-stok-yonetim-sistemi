using System;

namespace MarketSatisStokSistemi.Models
{
    public class Gida : Urun
    {
        public DateTime SonKullanmaTarihi { get; set; }

        public Gida(string barkod, string ad, decimal fiyat, int stok, DateTime sonKullanmaTarihi)
            : base(barkod, ad, fiyat, stok, 1)
        {
            KdvOrani = 1.00m;
            SonKullanmaTarihi = sonKullanmaTarihi.Date;
        }

        public bool SktGecmisMi()
        {
            return SonKullanmaTarihi.Date < DateTime.Today;
        }

        public override decimal KdvHesapla()
        {
            return BirimFiyat * (KdvOrani / 100m);
        }

        public override string BilgiYaz()
        {
            return $"[Gıda] {base.BilgiYaz()} | KDV: %{KdvOrani:0.##} | SKT: {SonKullanmaTarihi:dd.MM.yyyy}";
        }
    }
}