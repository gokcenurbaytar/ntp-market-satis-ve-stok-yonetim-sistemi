using System;
using System.Data;
using System.Data.SqlClient;

namespace MarketSatisStokSistemi.Data
{
    public class VeriTabani
    {
        // Localhost üzerindeki MarketSatisStokDB veritabanına Windows Kimlik Doğrulaması ile bağlanır
        private readonly string _baglantiDizesi =
            "Server=localhost;Database=MarketSatisStokDB;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection BaglantiAl()
        {
            return new SqlConnection(_baglantiDizesi);
        }

        // SELECT sorgularını çalıştırıp DataGridView'e bağlanacak DataTable döndürür
        public DataTable ExecuteQuery(string sorgu, params SqlParameter[] parametreler)
        {
            DataTable dt = new DataTable();

            using (SqlConnection baglanti = BaglantiAl())
            using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                using (SqlDataAdapter da = new SqlDataAdapter(komut))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        // INSERT, UPDATE, DELETE sorgularını çalıştırır; etkilenen satır sayısını döndürür
        public int ExecuteNonQuery(string sorgu, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = BaglantiAl())
            using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                baglanti.Open();
                return komut.ExecuteNonQuery();
            }
        }

        // Tek bir değer döndüren sorgular için (ör. COUNT, yeni eklenen ID vb.)
        public object ExecuteScalar(string sorgu, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = BaglantiAl())
            using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                baglanti.Open();
                return komut.ExecuteScalar();
            }
        }
    }
}