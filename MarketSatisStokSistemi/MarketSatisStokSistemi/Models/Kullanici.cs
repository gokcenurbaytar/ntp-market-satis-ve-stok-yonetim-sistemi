namespace MarketSatisStokSistemi.Models
{
    public class Kullanici
    {
        public int KullaniciID { get; set; }
        public string KullaniciAdi { get; set; }
        public string AdSoyad { get; set; }
        public string Rol { get; set; }
        public bool Aktif { get; set; }

        public Kullanici() { }

        public Kullanici(int kullaniciId, string kullaniciAdi, string adSoyad, string rol, bool aktif)
        {
            KullaniciID = kullaniciId;
            KullaniciAdi = kullaniciAdi;
            AdSoyad = adSoyad;
            Rol = rol;
            Aktif = aktif;
        }

        public override string ToString()
        {
            return $"{AdSoyad} ({Rol})";
        }
    }

    public class BiyometrikAnahtar
    {
        public int AnahtarID { get; set; }
        public int KullaniciID { get; set; }
        public string RpId { get; set; }
        public string CredentialId { get; set; }
        public string PublicKeyVerisi { get; set; }
        public string CihazNotu { get; set; }
        public long SignCount { get; set; }
    }
}