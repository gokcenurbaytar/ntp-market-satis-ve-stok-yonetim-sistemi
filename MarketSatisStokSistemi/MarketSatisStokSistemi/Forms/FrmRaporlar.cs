using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MarketSatisStokSistemi.Data;

namespace MarketSatisStokSistemi.Forms
{
    public partial class FrmRaporlar : Form
    {
        private readonly VeriTabani _db = new VeriTabani();

        public FrmRaporlar()
        {
            InitializeComponent();
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Today.AddDays(-7);
            dtpBitis.Value = DateTime.Today;
            TumVerileriYenile();
        }

        private void BtnYenile_Click(object sender, EventArgs e)
        {
            TumVerileriYenile();
        }

        private void TumVerileriYenile()
        {
            try
            {
                OzetKartlariYukle();
                KritikStoklariYukle();
                EnCokSatanlariYukle();
                SatislariYukle(false);
                StokHareketleriniYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor verileri yüklenirken hata oluştu:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OzetKartlariYukle()
        {
            DataTable dtCiro = _db.ExecuteQuery(@"
                SELECT ISNULL(SUM(GenelToplam), 0) AS Ciro
                FROM dbo.Satislar
                WHERE CAST(SatisTarihi AS DATE) = CAST(GETDATE() AS DATE)");
            decimal bugunCiro = Convert.ToDecimal(dtCiro.Rows[0]["Ciro"]);
            lblKartCiroDeger.Text = $"{bugunCiro:N2} TL";

            DataTable dtSatis = _db.ExecuteQuery("SELECT COUNT(*) AS Sayi FROM dbo.Satislar");
            lblKartSatisDeger.Text = $"{dtSatis.Rows[0]["Sayi"]} Adet";

            DataTable dtKritik = _db.ExecuteQuery("SELECT COUNT(*) AS Sayi FROM dbo.Urunler WHERE StokMiktari <= KritikStok");
            lblKartKritikDeger.Text = $"{dtKritik.Rows[0]["Sayi"]} Ürün";

            DataTable dtSkt = _db.ExecuteQuery(@"
                SELECT COUNT(*) AS Sayi
                FROM dbo.Urunler
                WHERE SonKullanmaTarihi IS NOT NULL
                  AND SonKullanmaTarihi <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE))");
            lblKartSktDeger.Text = $"{dtSkt.Rows[0]["Sayi"]} Ürün";
        }

        private void KritikStoklariYukle()
        {
            string sql = @"
                SELECT U.UrunID, U.Barkod, U.UrunAdi AS [Ürün Adı], K.KategoriAdi AS [Kategori],
                       U.StokMiktari AS [Mevcut Stok], U.KritikStok AS [Kritik Sınır],
                       U.SonKullanmaTarihi AS [SKT],
                       CASE
                           WHEN U.SonKullanmaTarihi IS NOT NULL AND U.SonKullanmaTarihi < CAST(GETDATE() AS DATE) THEN 'SKT GEÇMİŞ!'
                           WHEN U.StokMiktari = 0 THEN 'STOK TÜKENDİ'
                           WHEN U.StokMiktari <= U.KritikStok THEN 'KRİTİK STOK'
                           ELSE 'SKT YAKLAŞIYOR'
                       END AS [Uyarı Durumu]
                FROM dbo.Urunler U
                INNER JOIN dbo.Kategoriler K ON U.KategoriID = K.KategoriID
                WHERE U.StokMiktari <= U.KritikStok
                   OR (U.SonKullanmaTarihi IS NOT NULL AND U.SonKullanmaTarihi <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE)))
                ORDER BY U.StokMiktari ASC, U.SonKullanmaTarihi ASC";

            dgvKritikStok.DataSource = _db.ExecuteQuery(sql);
            if (dgvKritikStok.Columns["UrunID"] != null)
            {
                dgvKritikStok.Columns["UrunID"].Visible = false;
            }
        }

        private void EnCokSatanlariYukle()
        {
            string sql = @"
                SELECT TOP 15
                    U.Barkod,
                    U.UrunAdi AS [Ürün Adı],
                    K.KategoriAdi AS [Kategori],
                    SUM(SK.Adet) AS [Toplam Satış Adedi],
                    SUM(SK.SatirToplam) AS [Toplam Ciro (TL)],
                    U.StokMiktari AS [Kalan Stok]
                FROM dbo.SatisKalemleri SK
                INNER JOIN dbo.Urunler U ON SK.UrunID = U.UrunID
                INNER JOIN dbo.Kategoriler K ON U.KategoriID = K.KategoriID
                GROUP BY U.Barkod, U.UrunAdi, K.KategoriAdi, U.StokMiktari
                ORDER BY SUM(SK.Adet) DESC, SUM(SK.SatirToplam) DESC";

            dgvEnCokSatanlar.DataSource = _db.ExecuteQuery(sql);
        }

        private void BtnHizliStokEkle_Click(object sender, EventArgs e)
        {
            if (dgvKritikStok.CurrentRow == null)
            {
                MessageBox.Show("Lütfen stok girişi yapılacak ürünü tablodan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int urunId = Convert.ToInt32(dgvKritikStok.CurrentRow.Cells["UrunID"].Value);
            string urunAdi = dgvKritikStok.CurrentRow.Cells["Ürün Adı"].Value.ToString();
            int eklenecekAdet = (int)nudStokEkleMiktar.Value;

            try
            {
                _db.ExecuteNonQuery(
                    "UPDATE dbo.Urunler SET StokMiktari = StokMiktari + @miktar WHERE UrunID = @id",
                    new SqlParameter("@miktar", eklenecekAdet),
                    new SqlParameter("@id", urunId));

                _db.ExecuteNonQuery(@"
                    INSERT INTO dbo.StokHareketleri (UrunID, HareketTuru, Miktar, HareketTarihi, Aciklama)
                    VALUES (@id, 'GIRIS', @miktar, GETDATE(), @aciklama)",
                    new SqlParameter("@id", urunId),
                    new SqlParameter("@miktar", eklenecekAdet),
                    new SqlParameter("@aciklama", "Rapor Ekranından Hızlı Stok Girişi"));

                MessageBox.Show($"'{urunAdi}' ürününe +{eklenecekAdet} adet stok eklendi.", "Stok Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TumVerileriYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok girişi sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SatislariYukle(bool tarihFiltreli)
        {
            string sql = @"
                SELECT SatisID, FisNo AS [Fiş No], SatisTarihi AS [Tarih],
                       AraToplam AS [Ara Toplam], ToplamKdv AS [KDV],
                       IndirimTutari AS [İndirim], GenelToplam AS [Genel Toplam (TL)],
                       OdemeTuru AS [Ödeme Türü]
                FROM dbo.Satislar";

            DataTable dt;
            if (tarihFiltreli)
            {
                sql += " WHERE CAST(SatisTarihi AS DATE) BETWEEN @baslangic AND @bitis ORDER BY SatisTarihi DESC";
                dt = _db.ExecuteQuery(sql,
                    new SqlParameter("@baslangic", dtpBaslangic.Value.Date),
                    new SqlParameter("@bitis", dtpBitis.Value.Date));
            }
            else
            {
                sql += " ORDER BY SatisTarihi DESC";
                dt = _db.ExecuteQuery(sql);
            }

            dgvSatislar.DataSource = dt;
            if (dgvSatislar.Columns["SatisID"] != null)
            {
                dgvSatislar.Columns["SatisID"].Visible = false;
            }

            if (dt.Rows.Count == 0)
            {
                dgvSatisKalemleri.DataSource = null;
                lblFisDetayBaslik.Text = "Seçili Fişin Kalem Detayları:";
            }
        }

        private void DgvSatislar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSatislar.CurrentRow == null || dgvSatislar.CurrentRow.Cells["SatisID"].Value == null)
                return;

            int satisId = Convert.ToInt32(dgvSatislar.CurrentRow.Cells["SatisID"].Value);
            string fisNo = dgvSatislar.CurrentRow.Cells["Fiş No"].Value.ToString();
            lblFisDetayBaslik.Text = $"Seçili Fişin Kalem Detayları ({fisNo}):";

            string sql = @"
                SELECT U.Barkod, U.UrunAdi AS [Ürün Adı], SK.Adet,
                       SK.BirimFiyat AS [Birim Fiyat], SK.KdvOrani AS [KDV %],
                       SK.SatirToplam AS [Satır Toplam (TL)]
                FROM dbo.SatisKalemleri SK
                INNER JOIN dbo.Urunler U ON SK.UrunID = U.UrunID
                WHERE SK.SatisID = @satisId";

            dgvSatisKalemleri.DataSource = _db.ExecuteQuery(sql, new SqlParameter("@satisId", satisId));
        }

        private void BtnSatisFiltrele_Click(object sender, EventArgs e)
        {
            SatislariYukle(true);
        }

        private void BtnTumSatislar_Click(object sender, EventArgs e)
        {
            SatislariYukle(false);
        }

        private void StokHareketleriniYukle()
        {
            string sql = @"
                SELECT SH.HareketID AS [Kayıt No], U.Barkod, U.UrunAdi AS [Ürün Adı],
                       SH.HareketTuru AS [Hareket Türü], SH.Miktar,
                       SH.HareketTarihi AS [Tarih], SH.Aciklama AS [Açıklama]
                FROM dbo.StokHareketleri SH
                INNER JOIN dbo.Urunler U ON SH.UrunID = U.UrunID
                ORDER BY SH.HareketTarihi DESC";

            dgvStokHareketleri.DataSource = _db.ExecuteQuery(sql);
        }
    }
}