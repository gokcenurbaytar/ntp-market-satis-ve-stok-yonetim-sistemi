using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using MarketSatisStokSistemi.Data;

namespace MarketSatisStokSistemi.Forms
{
    public partial class FrmUrunYonetim : Form
    {
        private readonly VeriTabani _db = new VeriTabani();
        private TextBox txtBarkodAra;
        private DataGridView dgvUrunler;
        private Label lblDurum;

        public FrmUrunYonetim()
        {
            InitializeComponent();
            ArayuzOlustur();
            UrunleriListele();
        }

        private void ArayuzOlustur()
        {
            Text = "Market Satış ve Stok Sistemi — Ürün Yönetimi";
            Size = new Size(1060, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 9.5f);

            // Üst Arama Paneli
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.FromArgb(27, 54, 93),
                Padding = new Padding(15, 14, 15, 10)
            };

            Label lblAra = new Label
            {
                Text = "Barkod ile Ara:",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(16, 19),
                AutoSize = true
            };

            txtBarkodAra = new TextBox
            {
                Location = new Point(135, 16),
                Width = 240,
                Font = new Font("Segoe UI", 10f)
            };
            txtBarkodAra.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    UrunleriListele(txtBarkodAra.Text.Trim());
                }
            };

            Button btnAra = new Button
            {
                Text = "Ara",
                Location = new Point(385, 15),
                Size = new Size(90, 30),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAra.Click += (s, e) => UrunleriListele(txtBarkodAra.Text.Trim());

            Button btnTumu = new Button
            {
                Text = "Tümünü Göster",
                Location = new Point(485, 15),
                Size = new Size(125, 30),
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTumu.Click += (s, e) =>
            {
                txtBarkodAra.Clear();
                UrunleriListele();
            };

            pnlUst.Controls.AddRange(new Control[] { lblAra, txtBarkodAra, btnAra, btnTumu });

            // Alt Buton Paneli
            Panel pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                BackColor = Color.White
            };

            Button btnEkle = new Button
            {
                Text = "+ Yeni Ürün Ekle",
                Location = new Point(16, 13),
                Size = new Size(150, 36),
                BackColor = Color.FromArgb(15, 118, 110),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEkle.Click += BtnEkle_Click;

            Button btnGuncelle = new Button
            {
                Text = "Seçili Ürünü Güncelle",
                Location = new Point(176, 13),
                Size = new Size(165, 36),
                BackColor = Color.FromArgb(30, 64, 175),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnGuncelle.Click += BtnGuncelle_Click;

            Button btnSil = new Button
            {
                Text = "Seçili Ürünü Sil",
                Location = new Point(351, 13),
                Size = new Size(140, 36),
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSil.Click += BtnSil_Click;

            lblDurum = new Label
            {
                AutoSize = true,
                Location = new Point(520, 22),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            pnlAlt.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, lblDurum });

            // Orta DataGridView
            dgvUrunler = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };

            Controls.Add(dgvUrunler);
            Controls.Add(pnlUst);
            Controls.Add(pnlAlt);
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
    }
}