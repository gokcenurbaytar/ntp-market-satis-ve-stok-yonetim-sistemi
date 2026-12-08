using System;

namespace MarketSatisStokSistemi.Models
{
    public class Temizlik : Urun
    {
        public string KullanimAlani { get; set; }

        public Temizlik(string barkod, string ad, decimal fiyat, int stok, string kullanimAlani = "Genel Temizlik")
            : base(barkod, ad, fiyat, stok, 2)
        {
            KdvOrani = 20.00m; // Temizlik ürünleri KDV oranı (%20)
            KullanimAlani = string.IsNullOrWhiteSpace(kullanimAlani) ? "Genel Temizlik" : kullanimAlani.Trim();
        }

        public override decimal KdvHesapla()
        {
            return BirimFiyat * (KdvOrani / 100m);
        }

        public override string BilgiYaz()
        {
            return $"[Temizlik - {KullanimAlani}] {base.BilgiYaz()} | KDV: %{KdvOrani:0.##}";
        }
    }
}