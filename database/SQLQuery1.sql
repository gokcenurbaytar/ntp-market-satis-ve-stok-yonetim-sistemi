USE MarketSatisStokDB;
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