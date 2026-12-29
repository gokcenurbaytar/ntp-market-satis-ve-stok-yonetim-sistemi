using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MarketSatisStokSistemi.Data;
using MarketSatisStokSistemi.Models;

namespace MarketSatisStokSistemi.Forms
{
    public partial class FrmUrunForm : Form
    {
        private readonly VeriTabani _db = new VeriTabani();
        private readonly int? _duzenlenecekUrunId;

        public FrmUrunForm() : this(null)
        {
        }

        public FrmUrunForm(int? urunId)
        {
            InitializeComponent();
            _duzenlenecekUrunId = urunId;
            Text = _duzenlenecekUrunId.HasValue ? "Ürün Güncelle" : "Yeni Ürün Ekle";
            MarketSatisStokSistemi.Services.TemaYoneticisi.Uygula(this);
        }

        private void FrmUrunForm_Load(object sender, EventArgs e)
        {
            dtpSkt.Value = DateTime.Today.AddMonths(3);
            KategorileriYukle();

            if (_duzenlenecekUrunId.HasValue)
            {
                UrunBilgileriniYukle(_duzenlenecekUrunId.Value);
            }
        }

        private void BtnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void KategorileriYukle()
        {
            DataTable dt = _db.ExecuteQuery("SELECT KategoriID, KategoriAdi, VarsayilanKdvOrani FROM dbo.Kategoriler ORDER BY KategoriID");
            cmbKategori.DataSource = dt;
            cmbKategori.DisplayMember = "KategoriAdi";
            cmbKategori.ValueMember = "KategoriID";
            AlanlariKategoriyeGoreAyarla();
        }

        private void CmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            AlanlariKategoriyeGoreAyarla();

            if (!_duzenlenecekUrunId.HasValue && cmbKategori.SelectedItem is DataRowView drv)
            {
                txtKdv.Text = Convert.ToDecimal(drv["VarsayilanKdvOrani"]).ToString("0.##");
            }
        }

        private void AlanlariKategoriyeGoreAyarla()
        {
            if (cmbKategori.SelectedValue == null || cmbKategori.SelectedValue is DataRowView)
                return;

            int katId = Convert.ToInt32(cmbKategori.SelectedValue);
            bool gidaMi = (katId == 1);
            bool elektronikMi = (katId == 3);

            lblSkt.Enabled = dtpSkt.Enabled = gidaMi;
            lblGaranti.Enabled = nudGaranti.Enabled = elektronikMi;
        }

        private void UrunBilgileriniYukle(int urunId)
        {
            DataTable dt = _db.ExecuteQuery(
                "SELECT * FROM dbo.Urunler WHERE UrunID = @id",
                new SqlParameter("@id", urunId));

            if (dt.Rows.Count == 0) return;

            DataRow row = dt.Rows[0];
            txtBarkod.Text = row["Barkod"].ToString();
            txtUrunAdi.Text = row["UrunAdi"].ToString();
            cmbKategori.SelectedValue = Convert.ToInt32(row["KategoriID"]);
            txtFiyat.Text = Convert.ToDecimal(row["BirimFiyat"]).ToString("0.00");
            nudStok.Value = Convert.ToInt32(row["StokMiktari"]);
            nudKritikStok.Value = Convert.ToInt32(row["KritikStok"]);
            txtKdv.Text = Convert.ToDecimal(row["KdvOrani"]).ToString("0.##");

            if (row["SonKullanmaTarihi"] != DBNull.Value)
                dtpSkt.Value = Convert.ToDateTime(row["SonKullanmaTarihi"]);

            if (row["GarantiSuresiAy"] != DBNull.Value)
                nudGaranti.Value = Convert.ToInt32(row["GarantiSuresiAy"]);

            AlanlariKategoriyeGoreAyarla();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtFiyat.Text.Replace(".", ","), out decimal fiyat))
                    throw new ArgumentException("Lütfen geçerli bir sayısal fiyat girin.");

                if (!decimal.TryParse(txtKdv.Text.Replace(".", ","), out decimal kdv) || kdv < 0)
                    throw new ArgumentException("Lütfen geçerli bir KDV oranı girin.");

                int katId = Convert.ToInt32(cmbKategori.SelectedValue);
                int stok = (int)nudStok.Value;

                Urun urun;
                if (katId == 1)
                    urun = new Gida(txtBarkod.Text, txtUrunAdi.Text, fiyat, stok, dtpSkt.Value.Date);
                else if (katId == 2)
                    urun = new Temizlik(txtBarkod.Text, txtUrunAdi.Text, fiyat, stok);
                else if (katId == 3)
                    urun = new Elektronik(txtBarkod.Text, txtUrunAdi.Text, fiyat, stok, (int)nudGaranti.Value);
                else
                    urun = new Urun(txtBarkod.Text, txtUrunAdi.Text, fiyat, stok, katId);

                urun.KritikStok = (int)nudKritikStok.Value;
                urun.KdvOrani = kdv;

                DateTime? skt = (urun is Gida gida) ? (DateTime?)gida.SonKullanmaTarihi : null;
                int? garanti = (urun is Elektronik elektronik) ? (int?)elektronik.GarantiSuresiAy : null;

                SqlParameter pSkt = new SqlParameter("@skt", SqlDbType.Date)
                {
                    Value = (object)skt ?? DBNull.Value
                };
                SqlParameter pGaranti = new SqlParameter("@garanti", SqlDbType.Int)
                {
                    Value = (object)garanti ?? DBNull.Value
                };

                if (_duzenlenecekUrunId.HasValue)
                {
                    string sqlUpdate = @"
                        UPDATE dbo.Urunler
                        SET Barkod = @barkod, UrunAdi = @ad, KategoriID = @katId,
                            BirimFiyat = @fiyat, StokMiktari = @stok, KritikStok = @kritik,
                            KdvOrani = @kdv, SonKullanmaTarihi = @skt, GarantiSuresiAy = @garanti
                        WHERE UrunID = @id";

                    _db.ExecuteNonQuery(sqlUpdate,
                        new SqlParameter("@barkod", urun.Barkod),
                        new SqlParameter("@ad", urun.UrunAdi),
                        new SqlParameter("@katId", urun.KategoriID),
                        new SqlParameter("@fiyat", urun.BirimFiyat),
                        new SqlParameter("@stok", urun.StokMiktari),
                        new SqlParameter("@kritik", urun.KritikStok),
                        new SqlParameter("@kdv", urun.KdvOrani),
                        pSkt, pGaranti,
                        new SqlParameter("@id", _duzenlenecekUrunId.Value));
                }
                else
                {
                    string sqlInsert = @"
                        INSERT INTO dbo.Urunler
                            (Barkod, UrunAdi, KategoriID, BirimFiyat, StokMiktari, KritikStok, KdvOrani, SonKullanmaTarihi, GarantiSuresiAy)
                        VALUES
                            (@barkod, @ad, @katId, @fiyat, @stok, @kritik, @kdv, @skt, @garanti)";

                    _db.ExecuteNonQuery(sqlInsert,
                        new SqlParameter("@barkod", urun.Barkod),
                        new SqlParameter("@ad", urun.UrunAdi),
                        new SqlParameter("@katId", urun.KategoriID),
                        new SqlParameter("@fiyat", urun.BirimFiyat),
                        new SqlParameter("@stok", urun.StokMiktari),
                        new SqlParameter("@kritik", urun.KritikStok),
                        new SqlParameter("@kdv", urun.KdvOrani),
                        pSkt, pGaranti);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Bu barkod numarası başka bir ürüne kayıtlı!", "Mükerrer Barkod", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}