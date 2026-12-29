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
        private readonly Timer _aramaTimer = new Timer();
        private bool _filtreYukleniyor;

        public FrmUrunYonetim()
        {
            InitializeComponent();
            CanliAramaHazirla();
        }

        private void CanliAramaHazirla()
        {
            _aramaTimer.Interval = 150;
            _aramaTimer.Tick += AramaTimer_Tick;
            txtBarkodAra.TextChanged += TxtBarkodAra_TextChanged;
        }

        private void TxtBarkodAra_TextChanged(object sender, EventArgs e)
        {
            if (_filtreYukleniyor) return;

            _aramaTimer.Stop();
            _aramaTimer.Start();
        }

        private void AramaTimer_Tick(object sender, EventArgs e)
        {
            _aramaTimer.Stop();
            if (_filtreYukleniyor || IsDisposed) return;

            UrunleriListele(txtBarkodAra.Text.Trim(), SeciliKategoriIdGetir());
        }

        private void FrmUrunYonetim_Load(object sender, EventArgs e)
        {
            KategorileriFiltreyeYukle();
            UrunleriListele();
        }

        private void KategorileriFiltreyeYukle()
        {
            try
            {
                _filtreYukleniyor = true;
                DataTable dt = _db.ExecuteQuery("SELECT KategoriID, KategoriAdi FROM dbo.Kategoriler ORDER BY KategoriID");

                DataRow tumuSatiri = dt.NewRow();
                tumuSatiri["KategoriID"] = 0;
                tumuSatiri["KategoriAdi"] = "Tüm Kategoriler";
                dt.Rows.InsertAt(tumuSatiri, 0);

                cmbKategoriFiltre.DataSource = dt;
                cmbKategoriFiltre.DisplayMember = "KategoriAdi";
                cmbKategoriFiltre.ValueMember = "KategoriID";
                cmbKategoriFiltre.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategoriler yüklenirken hata oluştu:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _filtreYukleniyor = false;
            }
        }

        private int SeciliKategoriIdGetir()
        {
            if (cmbKategoriFiltre.SelectedValue == null || cmbKategoriFiltre.SelectedValue is DataRowView)
                return 0;

            return Convert.ToInt32(cmbKategoriFiltre.SelectedValue);
        }

        private void UrunleriListele(string aramaMetni = "", int kategoriId = 0)
        {
            try
            {
                string sql = @"
                    SELECT U.UrunID, U.Barkod, U.UrunAdi AS [Ürün Adı], K.KategoriAdi AS [Kategori],
                           U.BirimFiyat AS [Fiyat (TL)], U.StokMiktari AS [Stok],
                           U.KritikStok AS [Kritik Stok], U.KdvOrani AS [KDV %],
                           U.SonKullanmaTarihi AS [SKT], U.GarantiSuresiAy AS [Garanti (Ay)]
                    FROM dbo.Urunler U
                    INNER JOIN dbo.Kategoriler K ON U.KategoriID = K.KategoriID
                    WHERE (@ara = '' OR U.Barkod LIKE @araLike OR U.UrunAdi LIKE @araLike)
                      AND (@katId = 0 OR U.KategoriID = @katId)
                    ORDER BY U.UrunID ASC";

                DataTable dt = _db.ExecuteQuery(sql,
                    new SqlParameter("@ara", aramaMetni),
                    new SqlParameter("@araLike", "%" + aramaMetni + "%"),
                    new SqlParameter("@katId", kategoriId));

                dgvUrunler.DataSource = dt;
                lblDurum.Text = $"Toplam Listelenen Ürün: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı listeleme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAra_Click(object sender, EventArgs e)
        {
            _aramaTimer.Stop();
            UrunleriListele(txtBarkodAra.Text.Trim(), SeciliKategoriIdGetir());
        }

        private void CmbKategoriFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filtreYukleniyor) return;
            _aramaTimer.Stop();
            UrunleriListele(txtBarkodAra.Text.Trim(), SeciliKategoriIdGetir());
        }

        private void BtnTumu_Click(object sender, EventArgs e)
        {
            _aramaTimer.Stop();
            _filtreYukleniyor = true;
            txtBarkodAra.Clear();
            if (cmbKategoriFiltre.Items.Count > 0)
                cmbKategoriFiltre.SelectedIndex = 0;
            _filtreYukleniyor = false;

            UrunleriListele();
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            using (FrmUrunForm frm = new FrmUrunForm())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    UrunleriListele(txtBarkodAra.Text.Trim(), SeciliKategoriIdGetir());
                }
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int seciliId = Convert.ToInt32(dgvUrunler.CurrentRow.Cells["UrunID"].Value);
            using (FrmUrunForm frm = new FrmUrunForm(seciliId))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    UrunleriListele(txtBarkodAra.Text.Trim(), SeciliKategoriIdGetir());
                }
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int seciliId = Convert.ToInt32(dgvUrunler.CurrentRow.Cells["UrunID"].Value);
            string urunAdi = dgvUrunler.CurrentRow.Cells["Ürün Adı"].Value.ToString();

            DialogResult onay = MessageBox.Show(
                $"'{urunAdi}' ürününü silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    _db.ExecuteNonQuery("DELETE FROM dbo.Urunler WHERE UrunID = @id", new SqlParameter("@id", seciliId));
                    UrunleriListele(txtBarkodAra.Text.Trim(), SeciliKategoriIdGetir());
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    MessageBox.Show("Bu ürün geçmiş satış veya stok hareketlerinde kullanıldığı için silinemez.", "Kayıt Koruma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnSatisEkrani_Click(object sender, EventArgs e)
        {
            using (FrmSatis frm = new FrmSatis())
            {
                frm.ShowDialog();
            }
            UrunleriListele(txtBarkodAra.Text.Trim(), SeciliKategoriIdGetir());
        }

        private void BtnRaporlar_Click(object sender, EventArgs e)
        {
            using (FrmRaporlar frm = new FrmRaporlar())
            {
                frm.ShowDialog();
            }
            UrunleriListele(txtBarkodAra.Text.Trim(), SeciliKategoriIdGetir());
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