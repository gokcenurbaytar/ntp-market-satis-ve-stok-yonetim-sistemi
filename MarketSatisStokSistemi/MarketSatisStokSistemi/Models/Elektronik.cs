using System;

namespace MarketSatisStokSistemi.Models
{
    public class Elektronik : Urun
    {
        public Elektronik(string barkod, string ad, decimal fiyat, int stok, int garantiSuresiAy = 24)
            : base(barkod, ad, fiyat, stok, 3)
        {
            if (garantiSuresiAy < 0)
                throw new ArgumentException("Garanti süresi negatif olamaz.");

            KdvOrani = 20.00m; // Elektronik ürünleri KDV oranı (%20)
            GarantiSuresiAy = garantiSuresiAy;
        }

        public override decimal KdvHesapla()
        {
            return BirimFiyat * (KdvOrani / 100m);
        }

        public override string BilgiYaz()
        {
            int garanti = GarantiSuresiAy ?? 0;
            return $"[Elektronik] {base.BilgiYaz()} | KDV: %{KdvOrani:0.##} | Garanti: {garanti} Ay";
        }
    }
}