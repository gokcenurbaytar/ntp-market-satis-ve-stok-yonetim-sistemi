using System;

namespace MarketSatisStokSistemi.Models
{
    public class Fiyat
    {
        public decimal Tutar { get; private set; }

        public Fiyat() : this(0m)
        {
        }

        public Fiyat(decimal tutar)
        {
            if (tutar < 0m)
                throw new ArgumentException("Fiyat tutarı negatif olamaz.");

            Tutar = Math.Round(tutar, 2);
        }

        public Fiyat KdvTutariHesapla(decimal kdvOrani)
        {
            if (kdvOrani < 0m)
                throw new ArgumentException("KDV oranı negatif olamaz.");

            return new Fiyat(Tutar * (kdvOrani / 100m));
        }

        public static Fiyat operator +(Fiyat f1, Fiyat f2)
        {
            decimal t1 = f1 != null ? f1.Tutar : 0m;
            decimal t2 = f2 != null ? f2.Tutar : 0m;
            return new Fiyat(t1 + t2);
        }

        public static Fiyat operator -(Fiyat f1, Fiyat f2)
        {
            decimal t1 = f1 != null ? f1.Tutar : 0m;
            decimal t2 = f2 != null ? f2.Tutar : 0m;

            if (t1 - t2 < 0m)
                throw new InvalidOperationException("Çıkarma işlemi sonucu fiyat 0 TL'nin altına düşemez.");

            return new Fiyat(t1 - t2);
        }

        public static Fiyat operator *(Fiyat f, int adet)
        {
            if (f == null)
                throw new ArgumentNullException(nameof(f));
            if (adet < 0)
                throw new ArgumentException("Ürün adedi negatif olamaz.");

            return new Fiyat(f.Tutar * adet);
        }

        public static Fiyat operator *(int adet, Fiyat f)
        {
            return f * adet;
        }

        public static Fiyat operator *(Fiyat f, decimal oran)
        {
            if (f == null)
                throw new ArgumentNullException(nameof(f));
            if (oran < 0m)
                throw new ArgumentException("Çarpan oranı negatif olamaz.");

            return new Fiyat(f.Tutar * oran);
        }

        public static Fiyat operator *(decimal oran, Fiyat f)
        {
            return f * oran;
        }

        public static bool operator ==(Fiyat f1, Fiyat f2)
        {
            if (ReferenceEquals(f1, f2)) return true;
            if (f1 is null || f2 is null) return false;
            return f1.Tutar == f2.Tutar;
        }

        public static bool operator !=(Fiyat f1, Fiyat f2)
        {
            return !(f1 == f2);
        }

        public static bool operator >(Fiyat f1, Fiyat f2)
        {
            if (f1 is null || f2 is null)
                throw new ArgumentNullException("Karşılaştırılacak fiyat nesneleri null olamaz.");
            return f1.Tutar > f2.Tutar;
        }

        public static bool operator <(Fiyat f1, Fiyat f2)
        {
            if (f1 is null || f2 is null)
                throw new ArgumentNullException("Karşılaştırılacak fiyat nesneleri null olamaz.");
            return f1.Tutar < f2.Tutar;
        }

        public static bool operator >=(Fiyat f1, Fiyat f2)
        {
            return (f1 > f2) || (f1 == f2);
        }

        public static bool operator <=(Fiyat f1, Fiyat f2)
        {
            return (f1 < f2) || (f1 == f2);
        }

        public override bool Equals(object obj)
        {
            return obj is Fiyat diger && this == diger;
        }

        public override int GetHashCode()
        {
            return Tutar.GetHashCode();
        }

        public override string ToString()
        {
            return $"{Tutar:N2} TL";
        }
    }
}