using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using MarketSatisStokSistemi.Data;
using MarketSatisStokSistemi.Models;

namespace MarketSatisStokSistemi.Forms
{
    public partial class FrmSatis : Form
    {
        private readonly VeriTabani _db = new VeriTabani();
        private readonly Sepet _sepet = new Sepet();

        public FrmSatis()
        {
            InitializeComponent();
        }

        private void FrmSatis_Load(object sender, EventArgs e)
        {
            cmbOdemeTuru.SelectedIndex = 0;
            SepetGorunumunuYenile();
            txtBarkod.Focus();
        }

        private void TxtBarkod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SepeteBarkodlaUrunEkle();
            }
        }

        private void BtnSepeteEkle_Click(object sender, EventArgs e)
        {
            SepeteBarkodlaUrunEkle();
        }

        private void SepeteBarkodlaUrunEkle()
        {
            string barkod = txtBarkod.Text.Trim();
            if (string.IsNullOrWhiteSpace(barkod))
            {
                MessageBox.Show("Lütfen bir barkod girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBarkod.Focus();
                return;
            }

            try
            {
                DataTable dt = _db.ExecuteQuery(
                    "SELECT * FROM dbo.Urunler WHERE Barkod = @barkod",
                    new SqlParameter("@barkod", barkod));

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show($"'{barkod}' barkoduna ait ürün bulunamadı.", "Ürün Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBarkod.SelectAll();
                    txtBarkod.Focus();
                    return;
                }

                Urun urun = VeritabanindanPolimorfikUrunOlustur(dt.Rows[0]);
                int adet = (int)nudAdet.Value;

                _sepet.UrunEkle(urun, adet);
                SepetGorunumunuYenile();

                txtBarkod.Clear();
                nudAdet.Value = 1;
                txtBarkod.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Sepet İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Urun VeritabanindanPolimorfikUrunOlustur(DataRow row)
        {
            int urunId = Convert.ToInt32(row["UrunID"]);
            string barkod = row["Barkod"].ToString();
            string ad = row["UrunAdi"].ToString();
            int kategoriId = Convert.ToInt32(row["KategoriID"]);
            decimal fiyat = Convert.ToDecimal(row["BirimFiyat"]);
            int stok = Convert.ToInt32(row["StokMiktari"]);
            int kritikStok = Convert.ToInt32(row["KritikStok"]);
            decimal dbKdv = Convert.ToDecimal(row["KdvOrani"]);

            Urun urun;
            if (kategoriId == 1)
            {
                DateTime skt = row["SonKullanmaTarihi"] != DBNull.Value
                    ? Convert.ToDateTime(row["SonKullanmaTarihi"])
                    : DateTime.Today.AddMonths(1);
                urun = new Gida(barkod, ad, fiyat, stok, skt);
            }
            else if (kategoriId == 2)
            {
                urun = new Temizlik(barkod, ad, fiyat, stok);
            }
            else if (kategoriId == 3)
            {
                int garanti = row["GarantiSuresiAy"] != DBNull.Value
                    ? Convert.ToInt32(row["GarantiSuresiAy"])
                    : 24;
                urun = new Elektronik(barkod, ad, fiyat, stok, garanti);
            }
            else
            {
                urun = new Urun(barkod, ad, fiyat, stok, kategoriId);
            }

            urun.UrunID = urunId;
            urun.KritikStok = kritikStok;
            urun.KdvOrani = dbKdv;
            return urun;
        }

        private void BtnSatirCikar_Click(object sender, EventArgs e)
        {
            if (dgvSepet.CurrentRow == null)
            {
                MessageBox.Show("Lütfen sepetten çıkarılacak satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int urunId = Convert.ToInt32(dgvSepet.CurrentRow.Cells["UrunID"].Value);
            _sepet.UrunCikar(urunId);
            SepetGorunumunuYenile();
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            _sepet.Temizle();
            txtIndirim.Text = "0";
            SepetGorunumunuYenile();
            txtBarkod.Focus();
        }

        private void BtnIndirimUygula_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtIndirim.Text.Replace(".", ","), out decimal indirim))
                    throw new ArgumentException("Lütfen geçerli bir indirim tutarı girin.");

                _sepet.IndirimUygula(indirim);
                SepetGorunumunuYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "İndirim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnKampanya10_Click(object sender, EventArgs e)
        {
            if (_sepet.BosMu)
            {
                MessageBox.Show("Kampanya uygulamak için önce sepete ürün ekleyin.", "Sepet Boş", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _sepet.KampanyaIndirimiUygula(0.10m);
            txtIndirim.Text = _sepet.IndirimTutari.Tutar.ToString("0.00");
            SepetGorunumunuYenile();
        }

        private void BtnSatisiTamamla_Click(object sender, EventArgs e)
        {
            if (_sepet.BosMu)
            {
                MessageBox.Show("Satışı tamamlamak için önce sepete ürün ekleyin.", "Sepet Boş", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                string odemeTuru = cmbOdemeTuru.SelectedItem?.ToString() ?? "Nakit";

                string fisNo;
                using (SatisIslem islem = new SatisIslem())
                {
                    fisNo = islem.SatisiTamamla(_sepet, odemeTuru);
                }

                string fisMetni = _sepet.FisMetniOlustur(fisNo, odemeTuru);
                using (FrmFisOnizleme frmOnizleme = new FrmFisOnizleme(fisMetni))
                {
                    frmOnizleme.ShowDialog();
                }

                _sepet.Temizle();
                txtIndirim.Text = "0";
                SepetGorunumunuYenile();
                txtBarkod.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış tamamlanırken hata oluştu (işlem geri alındı):\n" + ex.Message, "Satış Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SepetGorunumunuYenile()
        {
            dgvSepet.DataSource = _sepet.Kalemler.Select(k => new
            {
                UrunID = k.Urun.UrunID,
                Barkod = k.Urun.Barkod,
                UrunAdi = k.Urun.UrunAdi,
                Sinif = k.Urun.GetType().Name,
                Adet = k.Adet,
                BirimFiyat = k.BirimFiyat.ToString(),
                KdvOrani = $"%{k.Urun.KdvOrani:0.##}",
                KdvTutari = k.KdvTutari.ToString(),
                SatirToplam = k.SatirToplam.ToString()
            }).ToList();

            if (dgvSepet.Columns["UrunID"] != null)
            {
                dgvSepet.Columns["UrunID"].Visible = false;
            }

            lblAraToplamDeger.Text = _sepet.AraToplam.ToString();
            lblToplamKdvDeger.Text = _sepet.ToplamKdv.ToString();
            lblGenelToplamDeger.Text = _sepet.GenelToplam.ToString();

            if (_sepet.KampanyaOrani > 0m)
                lblUygulananIndirim.Text = $"Kampanya (%{_sepet.KampanyaOrani * 100:0.##}): -{_sepet.IndirimTutari}";
            else
                lblUygulananIndirim.Text = $"Uygulanan İndirim: -{_sepet.IndirimTutari}";

            lstPolimorfikBilgi.Items.Clear();
            foreach (string satir in _sepet.PolimorfikFisSatirlariGetir())
            {
                lstPolimorfikBilgi.Items.Add(satir);
            }
        }
    }
}