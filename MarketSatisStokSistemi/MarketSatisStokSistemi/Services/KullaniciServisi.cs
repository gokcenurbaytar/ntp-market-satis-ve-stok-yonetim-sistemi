using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using MarketSatisStokSistemi.Data;
using MarketSatisStokSistemi.Models;

namespace MarketSatisStokSistemi.Services
{
    public class KullaniciServisi
    {
        private const int SaltBoyutu = 16;
        private const int HashBoyutu = 32;
        private const int Iterasyon = 50000;

        private readonly VeriTabani _db = new VeriTabani();

        public static Kullanici AktifKullanici { get; set; }

        public void TablolariVeVarsayilanlariHazirla()
        {
            string sqlKullanicilar = @"
                IF OBJECT_ID('dbo.Kullanicilar', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Kullanicilar
                    (
                        KullaniciID     INT IDENTITY(1,1) PRIMARY KEY,
                        KullaniciAdi    NVARCHAR(50)  NOT NULL UNIQUE,
                        AdSoyad         NVARCHAR(100) NOT NULL,
                        Rol             NVARCHAR(30)  NOT NULL CHECK (Rol IN (N'Yonetici', N'Kasiyer', N'Depo')),
                        SifreSalt       NVARCHAR(100) NOT NULL,
                        SifreHash       NVARCHAR(200) NOT NULL,
                        Aktif           BIT           NOT NULL DEFAULT 1,
                        OlusturmaTarihi DATETIME      NOT NULL DEFAULT GETDATE()
                    );
                END";

            string sqlBiyometrik = @"
                IF OBJECT_ID('dbo.BiyometrikAnahtarlar', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.BiyometrikAnahtarlar
                    (
                        AnahtarID       INT IDENTITY(1,1) PRIMARY KEY,
                        KullaniciID     INT           NOT NULL,
                        RpId            NVARCHAR(255) NOT NULL,
                        CredentialId    NVARCHAR(512) NOT NULL UNIQUE,
                        PublicKeyVerisi NVARCHAR(MAX) NOT NULL,
                        CihazNotu       NVARCHAR(100) NULL,
                        SignCount       BIGINT        NOT NULL DEFAULT 0,
                        OlusturmaTarihi DATETIME      NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT FK_Biyometrik_Kullanicilar
                            FOREIGN KEY (KullaniciID) REFERENCES dbo.Kullanicilar(KullaniciID)
                    );
                END";

            _db.ExecuteNonQuery(sqlKullanicilar);
            _db.ExecuteNonQuery(sqlBiyometrik);

            VarsayilanKullaniciEkle("gokce", "Gökce Nur Baytar", "Yonetici", "1234");
            VarsayilanKullaniciEkle("kasiyer", "Kasa Görevlisi", "Kasiyer", "1234");
            VarsayilanKullaniciEkle("depo", "Depo Sorumlusu", "Depo", "1234");
        }

        private void VarsayilanKullaniciEkle(string kullaniciAdi, string adSoyad, string rol, string sifre)
        {
            DataTable dt = _db.ExecuteQuery(
                "SELECT KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi = @kad",
                new SqlParameter("@kad", kullaniciAdi));

            if (dt.Rows.Count > 0) return;

            string saltB64;
            string hashB64;
            SaltVeHashOlustur(sifre, out saltB64, out hashB64);

            _db.ExecuteNonQuery(@"
                INSERT INTO dbo.Kullanicilar (KullaniciAdi, AdSoyad, Rol, SifreSalt, SifreHash, Aktif)
                VALUES (@kad, @ad, @rol, @salt, @hash, 1)",
                new SqlParameter("@kad", kullaniciAdi),
                new SqlParameter("@ad", adSoyad),
                new SqlParameter("@rol", rol),
                new SqlParameter("@salt", saltB64),
                new SqlParameter("@hash", hashB64));
        }

        public DataTable TumKullanicilariGetir()
        {
            string sql = @"
                SELECT K.KullaniciID,
                       K.KullaniciAdi AS [Kullanıcı Adı],
                       K.AdSoyad AS [Ad Soyad],
                       CASE K.Rol
                           WHEN N'Yonetici' THEN N'Yönetici'
                           WHEN N'Kasiyer' THEN N'Kasiyer'
                           WHEN N'Depo' THEN N'Depo'
                           ELSE K.Rol
                       END AS [Rol],
                       K.Aktif,
                       CASE WHEN K.Aktif = 1 THEN N'Aktif' ELSE N'Pasif' END AS [Durum],
                       COUNT(BA.AnahtarID) AS [Cihaz]
                FROM dbo.Kullanicilar K
                LEFT JOIN dbo.BiyometrikAnahtarlar BA ON K.KullaniciID = BA.KullaniciID
                GROUP BY K.KullaniciID, K.KullaniciAdi, K.AdSoyad, K.Rol, K.Aktif
                ORDER BY K.KullaniciID ASC";

            return _db.ExecuteQuery(sql);
        }

        public void KullaniciEkle(string kullaniciAdi, string adSoyad, string rol, string sifre)
        {
            kullaniciAdi = (kullaniciAdi ?? "").Trim();
            adSoyad = (adSoyad ?? "").Trim();

            if (string.IsNullOrWhiteSpace(kullaniciAdi))
                throw new ArgumentException("Kullanıcı adı boş bırakılamaz.");
            if (kullaniciAdi.Contains(" "))
                throw new ArgumentException("Kullanıcı adı boşluk içeremez.");
            if (kullaniciAdi.Length > 50)
                throw new ArgumentException("Kullanıcı adı en fazla 50 karakter olabilir.");

            if (string.IsNullOrWhiteSpace(adSoyad))
                throw new ArgumentException("Ad Soyad alanı boş bırakılamaz.");
            if (adSoyad.Length > 100)
                throw new ArgumentException("Ad Soyad en fazla 100 karakter olabilir.");

            if (rol != "Yonetici" && rol != "Kasiyer" && rol != "Depo")
                throw new ArgumentException("Geçerli bir rol seçilmelidir (Yönetici, Kasiyer veya Depo).");

            if (string.IsNullOrEmpty(sifre) || sifre.Length < 4)
                throw new ArgumentException("Şifre en az 4 karakter olmalıdır.");

            DataTable mevcut = _db.ExecuteQuery(
                "SELECT KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi = @kad",
                new SqlParameter("@kad", kullaniciAdi));

            if (mevcut.Rows.Count > 0)
                throw new InvalidOperationException($"'{kullaniciAdi}' kullanıcı adı zaten kayıtlı.");

            string saltB64;
            string hashB64;
            SaltVeHashOlustur(sifre, out saltB64, out hashB64);

            _db.ExecuteNonQuery(@"
                INSERT INTO dbo.Kullanicilar (KullaniciAdi, AdSoyad, Rol, SifreSalt, SifreHash, Aktif)
                VALUES (@kad, @ad, @rol, @salt, @hash, 1)",
                new SqlParameter("@kad", kullaniciAdi),
                new SqlParameter("@ad", adSoyad),
                new SqlParameter("@rol", rol),
                new SqlParameter("@salt", saltB64),
                new SqlParameter("@hash", hashB64));
        }

        public void KullaniciAktiflikDegistir(int kullaniciId, bool aktif)
        {
            if (AktifKullanici != null && AktifKullanici.KullaniciID == kullaniciId && !aktif)
                throw new InvalidOperationException("Kendi aktif yönetici hesabınızı pasif yapamazsınız.");

            _db.ExecuteNonQuery(
                "UPDATE dbo.Kullanicilar SET Aktif = @aktif WHERE KullaniciID = @id",
                new SqlParameter("@aktif", aktif),
                new SqlParameter("@id", kullaniciId));
        }

        public void KullaniciSifreGuncelle(int kullaniciId, string yeniSifre)
        {
            if (string.IsNullOrEmpty(yeniSifre) || yeniSifre.Length < 4)
                throw new ArgumentException("Yeni şifre en az 4 karakter olmalıdır.");

            string saltB64;
            string hashB64;
            SaltVeHashOlustur(yeniSifre, out saltB64, out hashB64);

            _db.ExecuteNonQuery(
                "UPDATE dbo.Kullanicilar SET SifreSalt = @salt, SifreHash = @hash WHERE KullaniciID = @id",
                new SqlParameter("@salt", saltB64),
                new SqlParameter("@hash", hashB64),
                new SqlParameter("@id", kullaniciId));
        }

        public Kullanici SifreIleDogrula(string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(sifre))
                return null;

            DataTable dt = _db.ExecuteQuery(
                "SELECT TOP 1 * FROM dbo.Kullanicilar WHERE KullaniciAdi = @kad AND Aktif = 1",
                new SqlParameter("@kad", kullaniciAdi.Trim()));

            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            byte[] salt = Convert.FromBase64String(row["SifreSalt"].ToString());
            byte[] beklenenHash = Convert.FromBase64String(row["SifreHash"].ToString());
            byte[] girilenHash = HashHesapla(sifre, salt);

            if (!SabitZamanliEsitMi(beklenenHash, girilenHash))
                return null;

            return SatirdanKullanici(row);
        }

        public Kullanici KullaniciGetir(string kullaniciAdi)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi))
                return null;

            DataTable dt = _db.ExecuteQuery(
                "SELECT TOP 1 * FROM dbo.Kullanicilar WHERE KullaniciAdi = @kad AND Aktif = 1",
                new SqlParameter("@kad", kullaniciAdi.Trim()));

            if (dt.Rows.Count == 0) return null;
            return SatirdanKullanici(dt.Rows[0]);
        }

        public List<BiyometrikAnahtar> AnahtarlariGetir(int kullaniciId, string rpId)
        {
            List<BiyometrikAnahtar> liste = new List<BiyometrikAnahtar>();
            DataTable dt = _db.ExecuteQuery(@"
                SELECT AnahtarID, KullaniciID, RpId, CredentialId, PublicKeyVerisi, CihazNotu, SignCount
                FROM dbo.BiyometrikAnahtarlar
                WHERE KullaniciID = @uid AND RpId = @rpId
                ORDER BY AnahtarID DESC",
                new SqlParameter("@uid", kullaniciId),
                new SqlParameter("@rpId", rpId));

            foreach (DataRow row in dt.Rows)
            {
                liste.Add(new BiyometrikAnahtar
                {
                    AnahtarID = Convert.ToInt32(row["AnahtarID"]),
                    KullaniciID = Convert.ToInt32(row["KullaniciID"]),
                    RpId = row["RpId"].ToString(),
                    CredentialId = row["CredentialId"].ToString(),
                    PublicKeyVerisi = row["PublicKeyVerisi"].ToString(),
                    CihazNotu = row["CihazNotu"] == DBNull.Value ? "" : row["CihazNotu"].ToString(),
                    SignCount = Convert.ToInt64(row["SignCount"])
                });
            }
            return liste;
        }

        public BiyometrikAnahtar AnahtarBul(int kullaniciId, string rpId, string credentialId)
        {
            DataTable dt = _db.ExecuteQuery(@"
                SELECT TOP 1 AnahtarID, KullaniciID, RpId, CredentialId, PublicKeyVerisi, CihazNotu, SignCount
                FROM dbo.BiyometrikAnahtarlar
                WHERE KullaniciID = @uid AND RpId = @rpId AND CredentialId = @cid",
                new SqlParameter("@uid", kullaniciId),
                new SqlParameter("@rpId", rpId),
                new SqlParameter("@cid", credentialId));

            if (dt.Rows.Count == 0) return null;
            DataRow row = dt.Rows[0];
            return new BiyometrikAnahtar
            {
                AnahtarID = Convert.ToInt32(row["AnahtarID"]),
                KullaniciID = Convert.ToInt32(row["KullaniciID"]),
                RpId = row["RpId"].ToString(),
                CredentialId = row["CredentialId"].ToString(),
                PublicKeyVerisi = row["PublicKeyVerisi"].ToString(),
                CihazNotu = row["CihazNotu"] == DBNull.Value ? "" : row["CihazNotu"].ToString(),
                SignCount = Convert.ToInt64(row["SignCount"])
            };
        }

        public void BiyometrikAnahtarKaydet(int kullaniciId, string rpId, string credentialId, string publicKeyBase64, string cihazNotu, long signCount)
        {
            DataTable mevcut = _db.ExecuteQuery(
                "SELECT AnahtarID FROM dbo.BiyometrikAnahtarlar WHERE CredentialId = @cid",
                new SqlParameter("@cid", credentialId));

            if (mevcut.Rows.Count > 0)
            {
                _db.ExecuteNonQuery(@"
                    UPDATE dbo.BiyometrikAnahtarlar
                    SET KullaniciID = @uid, RpId = @rpId, PublicKeyVerisi = @pk, CihazNotu = @notu, SignCount = @sc
                    WHERE CredentialId = @cid",
                    new SqlParameter("@uid", kullaniciId),
                    new SqlParameter("@rpId", rpId),
                    new SqlParameter("@pk", publicKeyBase64),
                    new SqlParameter("@notu", string.IsNullOrWhiteSpace(cihazNotu) ? (object)DBNull.Value : cihazNotu),
                    new SqlParameter("@sc", signCount),
                    new SqlParameter("@cid", credentialId));
                return;
            }

            _db.ExecuteNonQuery(@"
                INSERT INTO dbo.BiyometrikAnahtarlar (KullaniciID, RpId, CredentialId, PublicKeyVerisi, CihazNotu, SignCount)
                VALUES (@uid, @rpId, @cid, @pk, @notu, @sc)",
                new SqlParameter("@uid", kullaniciId),
                new SqlParameter("@rpId", rpId),
                new SqlParameter("@cid", credentialId),
                new SqlParameter("@pk", publicKeyBase64),
                new SqlParameter("@notu", string.IsNullOrWhiteSpace(cihazNotu) ? (object)DBNull.Value : cihazNotu),
                new SqlParameter("@sc", signCount));
        }

        public void SignCountGuncelle(int anahtarId, long yeniSignCount)
        {
            _db.ExecuteNonQuery(
                "UPDATE dbo.BiyometrikAnahtarlar SET SignCount = @sc WHERE AnahtarID = @id",
                new SqlParameter("@sc", yeniSignCount),
                new SqlParameter("@id", anahtarId));
        }

        private static Kullanici SatirdanKullanici(DataRow row)
        {
            return new Kullanici(
                Convert.ToInt32(row["KullaniciID"]),
                row["KullaniciAdi"].ToString(),
                row["AdSoyad"].ToString(),
                row["Rol"].ToString(),
                Convert.ToBoolean(row["Aktif"]));
        }

        private static void SaltVeHashOlustur(string sifre, out string saltB64, out string hashB64)
        {
            byte[] salt = new byte[SaltBoyutu];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            byte[] hash = HashHesapla(sifre, salt);
            saltB64 = Convert.ToBase64String(salt);
            hashB64 = Convert.ToBase64String(hash);
        }

        private static byte[] HashHesapla(string sifre, byte[] salt)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(sifre, salt, Iterasyon))
            {
                return pbkdf2.GetBytes(HashBoyutu);
            }
        }

        private static bool SabitZamanliEsitMi(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int fark = 0;
            for (int i = 0; i < a.Length; i++)
                fark |= a[i] ^ b[i];
            return fark == 0;
        }
    }
}