using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MarketSatisStokSistemi.Data;

namespace MarketSatisStokSistemi.Forms
{
    public partial class FrmUrunYonetim : Form
    {
        private readonly VeriTabani _db = new VeriTabani();

        public FrmUrunYonetim()
        {
            InitializeComponent();
        }

        private void FrmUrunYonetim_Load(object sender, EventArgs e)
        {
            UrunleriListele();
        }

        private void TxtBarkodAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UrunleriListele(txtBarkodAra.Text.Trim());
            }
        }

        private void BtnAra_Click(object sender, EventArgs e)
        {
            UrunleriListele(txtBarkodAra.Text.Trim());
        }

        private void BtnTumu_Click(object sender, EventArgs e)
        {
            txtBarkodAra.Clear();
            UrunleriListele();
        }

        private void UrunleriListele(string barkodFiltre = "")
        {
            try
            {
                string sql = @"
                    SELECT U.UrunID, U.Barkod, U.UrunAdi AS [Ürün Adı], K.KategoriAdi AS [Kategori],
                           U.BirimFiyat AS [Fiyat (TL)], U.StokMiktari AS [Stok],
                           U.KritikStok AS [Kritik Stok], U.KdvOrani AS [KDV %],
                           U.SonKullanmaTarihi AS [SKT], U.GarantiSuresiAy AS [Garanti (Ay)]
                    FROM dbo.Urunler U
                    INNER JOIN dbo.Kategoriler K ON U.KategoriID = K.KategoriID";

                DataTable dt;
                if (!string.IsNullOrWhiteSpace(barkodFiltre))
                {
                    sql += " WHERE U.Barkod LIKE @barkod ORDER BY U.UrunID";
                    dt = _db.ExecuteQuery(sql, new SqlParameter("@barkod", "%" + barkodFiltre + "%"));
                }
                else
                {
                    sql += " ORDER BY U.UrunID";
                    dt = _db.ExecuteQuery(sql);
                }

                dgvUrunler.DataSource = dt;
                lblDurum.Text = $"Toplam Listelenen Ürün: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler listelenirken hata oluştu:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            using (FrmUrunForm frm = new FrmUrunForm())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    UrunleriListele(txtBarkodAra.Text.Trim());
                }
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int urunId = Convert.ToInt32(dgvUrunler.CurrentRow.Cells["UrunID"].Value);
            using (FrmUrunForm frm = new FrmUrunForm(urunId))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    UrunleriListele(txtBarkodAra.Text.Trim());
                }
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int urunId = Convert.ToInt32(dgvUrunler.CurrentRow.Cells["UrunID"].Value);
            string urunAdi = dgvUrunler.CurrentRow.Cells["Ürün Adı"].Value.ToString();

            DialogResult onay = MessageBox.Show(
                $"'{urunAdi}' ürününü silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            try
            {
                _db.ExecuteNonQuery("DELETE FROM dbo.Urunler WHERE UrunID = @id", new SqlParameter("@id", urunId));
                UrunleriListele(txtBarkodAra.Text.Trim());
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "Bu ürüne ait geçmiş satış veya stok hareketi bulunduğu için veritabanı bütünlüğü gereği silinemez.",
                    "Silme Engellendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnSatisEkrani_Click(object sender, EventArgs e)
        {
            using (FrmSatis frm = new FrmSatis())
            {
                frm.ShowDialog();
            }
            UrunleriListele(txtBarkodAra.Text.Trim());
        }
        private void BtnRaporlar_Click(object sender, EventArgs e)
        {
            using (FrmRaporlar frm = new FrmRaporlar())
            {
                frm.ShowDialog();
            }
            UrunleriListele(txtBarkodAra.Text.Trim());
        }

        private void DgvUrunler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvUrunler.Rows[e.RowIndex];
            if (satir.Cells["Stok"].Value != null && satir.Cells["Kritik Stok"].Value != null)
            {
                int stok = Convert.ToInt32(satir.Cells["Stok"].Value);
                int kritik = Convert.ToInt32(satir.Cells["Kritik Stok"].Value);

                if (stok <= kritik)
                {
                    satir.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
                    satir.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(153, 27, 27);
                }
            }
        }
    }
}