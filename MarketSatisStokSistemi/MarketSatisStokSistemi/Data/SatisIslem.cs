using System;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using MarketSatisStokSistemi.Models;

namespace MarketSatisStokSistemi.Data
{
    public class SatisIslem : IDisposable
    {
        private readonly string _connectionString =
            @"Server=localhost;Database=MarketSatisStokDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private SqlConnection _connection;
        private SqlTransaction _transaction;
        private bool _tamamlandi;
        private bool _disposed;
        private string _fisLogMetni;

        public string SonFisMetni => _fisLogMetni;

        public SatisIslem()
        {
            _connection = new SqlConnection(_connectionString);
            _connection.Open();
            _transaction = _connection.BeginTransaction();
        }

        public string SatisiTamamla(Sepet sepet, string odemeTuru = "Nakit")
        {
            if (sepet == null || sepet.BosMu)
                throw new InvalidOperationException("Boş sepet ile satış işlemi yapılamaz.");

            string fisNo = $"FIS-{DateTime.Now:yyyyMMdd-HHmmss}";

            string sqlSatis = @"
                INSERT INTO dbo.Satislar
                    (FisNo, SatisTarihi, AraToplam, ToplamKdv, IndirimTutari, GenelToplam, OdemeTuru)
                VALUES
                    (@fisNo, GETDATE(), @araToplam, @toplamKdv, @indirim, @genelToplam, @odemeTuru);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int satisId;
            using (SqlCommand cmdSatis = new SqlCommand(sqlSatis, _connection, _transaction))
            {
                cmdSatis.Parameters.AddWithValue("@fisNo", fisNo);
                cmdSatis.Parameters.AddWithValue("@araToplam", sepet.AraToplam.Tutar);
                cmdSatis.Parameters.AddWithValue("@toplamKdv", sepet.ToplamKdv.Tutar);
                cmdSatis.Parameters.AddWithValue("@indirim", sepet.IndirimTutari.Tutar);
                cmdSatis.Parameters.AddWithValue("@genelToplam", sepet.GenelToplam.Tutar);
                cmdSatis.Parameters.AddWithValue("@odemeTuru", odemeTuru);

                satisId = Convert.ToInt32(cmdSatis.ExecuteScalar());
            }

            foreach (SepetKalemi kalem in sepet.Kalemler)
            {
                string sqlKalem = @"
                    INSERT INTO dbo.SatisKalemleri
                        (SatisID, UrunID, Adet, BirimFiyat, KdvOrani, SatirToplam)
                    VALUES
                        (@satisId, @urunId, @adet, @birimFiyat, @kdvOrani, @satirToplam);";

                using (SqlCommand cmdKalem = new SqlCommand(sqlKalem, _connection, _transaction))
                {
                    cmdKalem.Parameters.AddWithValue("@satisId", satisId);
                    cmdKalem.Parameters.AddWithValue("@urunId", kalem.Urun.UrunID);
                    cmdKalem.Parameters.AddWithValue("@adet", kalem.Adet);
                    cmdKalem.Parameters.AddWithValue("@birimFiyat", kalem.BirimFiyat.Tutar);
                    cmdKalem.Parameters.AddWithValue("@kdvOrani", kalem.Urun.KdvOrani);
                    cmdKalem.Parameters.AddWithValue("@satirToplam", kalem.SatirToplam.Tutar);
                    cmdKalem.ExecuteNonQuery();
                }

                string sqlStokDus = @"
                    UPDATE dbo.Urunler
                    SET StokMiktari = StokMiktari - @adet
                    WHERE UrunID = @urunId AND StokMiktari >= @adet;";

                using (SqlCommand cmdStok = new SqlCommand(sqlStokDus, _connection, _transaction))
                {
                    cmdStok.Parameters.AddWithValue("@adet", kalem.Adet);
                    cmdStok.Parameters.AddWithValue("@urunId", kalem.Urun.UrunID);

                    int etkilenen = cmdStok.ExecuteNonQuery();
                    if (etkilenen == 0)
                        throw new InvalidOperationException($"'{kalem.Urun.UrunAdi}' için güncel stok yetersiz, satış iptal edildi.");
                }

                string sqlHareket = @"
                    INSERT INTO dbo.StokHareketleri
                        (UrunID, HareketTuru, Miktar, HareketTarihi, Aciklama)
                    VALUES
                        (@urunId, 'CIKIS', @miktar, GETDATE(), @aciklama);";

                using (SqlCommand cmdHareket = new SqlCommand(sqlHareket, _connection, _transaction))
                {
                    cmdHareket.Parameters.AddWithValue("@urunId", kalem.Urun.UrunID);
                    cmdHareket.Parameters.AddWithValue("@miktar", kalem.Adet);
                    cmdHareket.Parameters.AddWithValue("@aciklama", $"Satış Fişi: {fisNo}");
                    cmdHareket.ExecuteNonQuery();
                }
            }

            _transaction.Commit();
            _tamamlandi = true;
            _fisLogMetni = sepet.FisMetniOlustur(fisNo, odemeTuru);
            return fisNo;
        }

        private void FisLoguDosyayaYaz()
        {
            if (string.IsNullOrWhiteSpace(_fisLogMetni))
                return;

            string logKlasoru = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            if (!Directory.Exists(logKlasoru))
            {
                Directory.CreateDirectory(logKlasoru);
            }

            string logDosyasi = Path.Combine(logKlasoru, "fis_log.txt");
            File.AppendAllText(logDosyasi, _fisLogMetni + Environment.NewLine, Encoding.UTF8);
        }

        public void Dispose()
        {
            if (_disposed) return;

            try
            {
                if (_tamamlandi)
                {
                    FisLoguDosyayaYaz();
                }
                else if (_transaction != null)
                {
                    _transaction.Rollback();
                }
            }
            catch
            {
            }
            finally
            {
                _transaction?.Dispose();
                if (_connection != null)
                {
                    if (_connection.State != System.Data.ConnectionState.Closed)
                        _connection.Close();
                    _connection.Dispose();
                }
                _disposed = true;
            }
        }
    }
}