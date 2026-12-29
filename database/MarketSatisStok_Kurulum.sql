-- ============================================================
-- 11. MARKET SATIŞ VE STOK SİSTEMİ - VERİTABANI KURULUM SCRIPTİ
-- Öğrenci: Gökçe Nur BAYTAR (363425013)
-- ============================================================

-- 1. VERİTABANINI OLUŞTURMA
IF DB_ID(N'MarketSatisStokDB') IS NULL
BEGIN
    CREATE DATABASE MarketSatisStokDB;
END
GO

USE MarketSatisStokDB;
GO

-- ============================================================
-- 2. TABLOLARI OLUŞTURMA (5 TABLO - 4 FOREIGN KEY İLİŞKİSİ)
-- ============================================================

-- 2.1. Kategoriler Tablosu
CREATE TABLE dbo.Kategoriler (
    KategoriID         INT IDENTITY(1,1) NOT NULL,
    KategoriAdi        NVARCHAR(50)      NOT NULL,
    VarsayilanKdvOrani DECIMAL(5,2)      NOT NULL,
    CONSTRAINT PK_Kategoriler PRIMARY KEY (KategoriID),
    CONSTRAINT UQ_Kategoriler_Adi UNIQUE (KategoriAdi),
    CONSTRAINT CK_Kategoriler_Kdv CHECK (VarsayilanKdvOrani >= 0)
);
GO

-- 2.2. Urunler Tablosu
CREATE TABLE dbo.Urunler (
    UrunID            INT IDENTITY(1,1) NOT NULL,
    Barkod            NVARCHAR(20)      NOT NULL,
    UrunAdi           NVARCHAR(100)     NOT NULL,
    KategoriID        INT               NOT NULL,
    BirimFiyat        DECIMAL(10,2)     NOT NULL,
    StokMiktari       INT               NOT NULL,
    KritikStok        INT               NOT NULL CONSTRAINT DF_Urunler_KritikStok DEFAULT (10),
    KdvOrani          DECIMAL(5,2)      NOT NULL,
    SonKullanmaTarihi DATE              NULL, -- Sadece Gıda ürünleri için
    GarantiSuresiAy   INT               NULL, -- Sadece Elektronik ürünleri için
    CONSTRAINT PK_Urunler PRIMARY KEY (UrunID),
    CONSTRAINT UQ_Urunler_Barkod UNIQUE (Barkod),
    CONSTRAINT FK_Urunler_Kat FOREIGN KEY (KategoriID)
        REFERENCES dbo.Kategoriler(KategoriID) ON DELETE NO ACTION,
    CONSTRAINT CK_Urunler_Fiyat CHECK (BirimFiyat > 0),
    CONSTRAINT CK_Urunler_Stok CHECK (StokMiktari >= 0),
    CONSTRAINT CK_Urunler_KritikStok CHECK (KritikStok >= 0),
    CONSTRAINT CK_Urunler_Kdv CHECK (KdvOrani >= 0)
);
GO

-- 2.3. Satislar Tablosu
CREATE TABLE dbo.Satislar (
    SatisID       INT IDENTITY(1,1) NOT NULL,
    FisNo         NVARCHAR(20)      NOT NULL,
    SatisTarihi   DATETIME          NOT NULL CONSTRAINT DF_Satislar_Tarih DEFAULT (GETDATE()),
    AraToplam     DECIMAL(10,2)     NOT NULL,
    ToplamKdv     DECIMAL(10,2)     NOT NULL,
    IndirimTutari DECIMAL(10,2)     NOT NULL CONSTRAINT DF_Satislar_Indirim DEFAULT (0),
    GenelToplam   DECIMAL(10,2)     NOT NULL,
    OdemeTuru     NVARCHAR(20)      NOT NULL,
    CONSTRAINT PK_Satislar PRIMARY KEY (SatisID),
    CONSTRAINT UQ_Satislar_FisNo UNIQUE (FisNo),
    CONSTRAINT CK_Satislar_OdemeTuru CHECK (OdemeTuru IN (N'Nakit', N'Kart', N'Kredi Kartı'))
);
GO

-- 2.4. SatisKalemleri Tablosu
CREATE TABLE dbo.SatisKalemleri (
    KalemID     INT IDENTITY(1,1) NOT NULL,
    SatisID     INT               NOT NULL,
    UrunID      INT               NOT NULL,
    Adet        INT               NOT NULL,
    BirimFiyat  DECIMAL(10,2)     NOT NULL,
    KdvOrani    DECIMAL(5,2)      NOT NULL,
    SatirToplam DECIMAL(10,2)     NOT NULL,
    CONSTRAINT PK_SatisKalemleri PRIMARY KEY (KalemID),
    CONSTRAINT FK_Kalem_Satis FOREIGN KEY (SatisID)
        REFERENCES dbo.Satislar(SatisID) ON DELETE NO ACTION,
    CONSTRAINT FK_Kalem_Urun FOREIGN KEY (UrunID)
        REFERENCES dbo.Urunler(UrunID) ON DELETE NO ACTION,
    CONSTRAINT CK_SatisKalemleri_Adet CHECK (Adet > 0),
    CONSTRAINT CK_SatisKalemleri_Fiyat CHECK (BirimFiyat > 0)
);
GO

-- 2.5. StokHareketleri Tablosu
CREATE TABLE dbo.StokHareketleri (
    HareketID     INT IDENTITY(1,1) NOT NULL,
    UrunID        INT               NOT NULL,
    HareketTuru   NVARCHAR(10)      NOT NULL,
    Miktar        INT               NOT NULL,
    HareketTarihi DATETIME          NOT NULL CONSTRAINT DF_StokHareketleri_Tarih DEFAULT (GETDATE()),
    Aciklama      NVARCHAR(150)     NULL,
    CONSTRAINT PK_StokHareketleri PRIMARY KEY (HareketID),
    CONSTRAINT FK_Stok_Urun FOREIGN KEY (UrunID)
        REFERENCES dbo.Urunler(UrunID) ON DELETE NO ACTION,
    CONSTRAINT CK_StokHareketleri_Tur CHECK (HareketTuru IN (N'GIRIS', N'CIKIS')),
    CONSTRAINT CK_StokHareketleri_Miktar CHECK (Miktar > 0)
);
GO

-- ============================================================
-- 3. ÖRNEK VERİLERİN EKLENMESİ
-- ============================================================

-- 3.1. Kategoriler (1: Gıda, 2: Temizlik, 3: Elektronik)
INSERT INTO dbo.Kategoriler (KategoriAdi, VarsayilanKdvOrani) VALUES
(N'Gıda',       1.00),
(N'Temizlik',  20.00),
(N'Elektronik',20.00);
GO

-- 3.2. 25 Örnek Ürün (10 Gıda + 8 Temizlik + 7 Elektronik)
-- Not: Bazı gıdalar yakın SKT'li, bazı ürünler kritik stok altında eklenmiştir (rapor testleri için).
INSERT INTO dbo.Urunler
    (Barkod, UrunAdi, KategoriID, BirimFiyat, StokMiktari, KritikStok, KdvOrani, SonKullanmaTarihi, GarantiSuresiAy)
VALUES
-- GIDA ÜRÜNLERİ (KategoriID = 1, %1 temel gıda / %10 işlenmiş-içecek)
(N'8690001000011', N'Tam Yağlı Süt 1L',               1,  40.00, 48, 10,  1.00, '2026-12-20', NULL),
(N'8690001000028', N'Tam Buğday Ekmeği 400g',         1,  15.00, 28, 10,  1.00, '2026-12-06', NULL),
(N'8690001000035', N'Süzme Yoğurt 500g',              1,  65.00,  8, 10,  1.00, '2026-12-12', NULL),
(N'8690001000042', N'Beyaz Peynir 600g',              1, 145.00, 22,  8,  1.00, '2027-01-15', NULL),
(N'8690001000059', N'Gezen Tavuk Yumurtası 15li',     1,  95.00, 35, 10,  1.00, '2026-12-18', NULL),
(N'8690001000066', N'Burgu Makarna 500g',             1,  28.50, 60, 15,  1.00, '2027-11-30', NULL),
(N'8690001000073', N'Kırmızı Mercimek 1kg',           1,  54.00, 40, 10,  1.00, '2027-10-15', NULL),
(N'8690001000080', N'Sızma Zeytinyağı 1L',            1, 290.00, 18,  5,  1.00, '2027-09-01', NULL),
(N'8690001000097', N'Bitter Çikolata 80g',            1,  35.00, 45, 10, 10.00, '2027-06-20', NULL),
(N'8690001000103', N'Filtre Kahve 250g',              1, 175.00,  7, 10, 10.00, '2027-08-10', NULL),

-- TEMİZLİK ÜRÜNLERİ (KategoriID = 2, %20 KDV, SKT ve Garanti NULL)
(N'8690002000055', N'Sıvı Bulaşık Deterjanı 750ml',   2, 100.00, 29, 10, 20.00, NULL, NULL),
(N'8690002000062', N'Toz Çamaşır Deterjanı 4kg',      2, 240.00, 20,  6, 20.00, NULL, NULL),
(N'8690002000079', N'Yumuşatıcı 1.5L Lavanta',        2, 115.00, 25,  8, 20.00, NULL, NULL),
(N'8690002000086', N'Yüzey Temizleyici 1L Çam',       2,  68.00, 32, 10, 20.00, NULL, NULL),
(N'8690002000093', N'Çamaşır Suyu 2L',                2,  82.00,  6, 10, 20.00, NULL, NULL),
(N'8690002000109', N'Kağıt Havlu 12li Rulo',          2, 135.00, 19,  8, 20.00, NULL, NULL),
(N'8690002000116', N'Sıvı El Sabunu 500ml',           2,  58.00, 40, 10, 20.00, NULL, NULL),
(N'8690002000123', N'Mikrofiber Temizlik Bezi 3lü',   2,  49.90, 27, 10, 20.00, NULL, NULL),

-- ELEKTRONİK ÜRÜNLER (KategoriID = 3, %20 KDV, GarantiSuresiAy dolu)
(N'8690003000019', N'Kablosuz Optik Mouse',           3, 350.00, 14,  5, 20.00, NULL, 24),
(N'8690003000026', N'Type-C Hızlı Şarj Kablosu 1.5m', 3, 195.00, 25,  8, 20.00, NULL, 12),
(N'8690003000033', N'Bluetooth Kulak İçi Kulaklık',   3, 690.00,  4,  5, 20.00, NULL, 24),
(N'8690003000040', N'64 GB USB 3.2 Flash Bellek',     3, 220.00, 30,  8, 20.00, NULL, 24),
(N'8690003000057', N'10000 mAh Taşınabilir Powerbank',3, 580.00, 11,  5, 20.00, NULL, 24),
(N'8690003000064', N'LED Masa Lambası USB',           3, 310.00,  9,  5, 20.00, NULL, 12),
(N'8690003000071', N'Akım Korumalı 4lü Priz',         3, 275.00, 16,  5, 20.00, NULL, 24);
GO

-- 3.3. Örnek Satış Fişleri (2 Adet)
INSERT INTO dbo.Satislar (FisNo, SatisTarihi, AraToplam, ToplamKdv, IndirimTutari, GenelToplam, OdemeTuru) VALUES
(N'FIS-20261201-001', '2026-12-01 19:15:00', 180.00, 20.80, 0.00, 200.80, N'Kart'),
(N'FIS-20261201-002', '2026-12-01 19:40:00', 380.00, 70.30, 0.00, 450.30, N'Nakit');
GO

-- 3.4. Örnek Satış Kalemleri
INSERT INTO dbo.SatisKalemleri (SatisID, UrunID, Adet, BirimFiyat, KdvOrani, SatirToplam) VALUES
(1,  1, 2,  40.00,  1.00,  80.80), -- FIS-001: 2x Süt 1L
(1, 11, 1, 100.00, 20.00, 120.00), -- FIS-001: 1x Bulaşık Deterjanı
(2,  2, 2,  15.00,  1.00,  30.30), -- FIS-002: 2x Tam Buğday Ekmeği
(2, 19, 1, 350.00, 20.00, 420.00); -- FIS-002: 1x Kablosuz Mouse
GO

-- 3.5. Örnek Stok Hareketleri (Depo Girişi + Satış Çıkışları)
INSERT INTO dbo.StokHareketleri (UrunID, HareketTuru, Miktar, HareketTarihi, Aciklama) VALUES
( 1, N'GIRIS', 50, '2026-12-01 09:00:00', N'Sabah depo mal kabulü'),
(11, N'GIRIS', 30, '2026-12-01 09:05:00', N'Sabah depo mal kabulü'),
( 2, N'GIRIS', 30, '2026-12-01 09:10:00', N'Fırın teslimatı'),
(19, N'GIRIS', 15, '2026-12-01 09:30:00', N'Tedarikçi stok girişi'),
( 1, N'CIKIS',  2, '2026-12-01 19:15:00', N'Satış: FIS-20261201-001'),
(11, N'CIKIS',  1, '2026-12-01 19:15:00', N'Satış: FIS-20261201-001'),
( 2, N'CIKIS',  2, '2026-12-01 19:40:00', N'Satış: FIS-20261201-002'),
(19, N'CIKIS',  1, '2026-12-01 19:40:00', N'Satış: FIS-20261201-002');
GO

-- ============================================================
-- 4. DOĞRULAMA SORGULARI
-- ============================================================
SELECT K.KategoriAdi, COUNT(U.UrunID) AS UrunSayisi
FROM dbo.Kategoriler K
LEFT JOIN dbo.Urunler U ON K.KategoriID = U.KategoriID
GROUP BY K.KategoriAdi;

SELECT * FROM dbo.Urunler;

GO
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
END
GO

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
END
GO