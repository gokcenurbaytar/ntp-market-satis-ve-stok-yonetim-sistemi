using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using MarketSatisStokSistemi.Data;
using MarketSatisStokSistemi.Models;

namespace MarketSatisStokSistemi.Forms
{
    public partial class FrmUrunForm : Form
    {
        private readonly VeriTabani _db = new VeriTabani();
        private readonly int? _duzenlenecekUrunId;

        private TextBox txtBarkod;
        private TextBox txtUrunAdi;
        private ComboBox cmbKategori;
        private TextBox txtFiyat;
        private NumericUpDown nudStok;
        private NumericUpDown nudKritikStok;
        private TextBox txtKdv;
        private DateTimePicker dtpSkt;
        private NumericUpDown nudGaranti;
        private Label lblSkt;
        private Label lblGaranti;

        // Yeni ürün ekleme modu için kurucu
        public FrmUrunForm() : this(null)
        {
        }

        // Güncelleme modu için aşırı yüklenmiş kurucu
        public FrmUrunForm(int? urunId)
        {
            InitializeComponent();
            _duzenlenecekUrunId = urunId;
            ArayuzOlustur();
            KategorileriYukle();

            if (_duzenlenecekUrunId.HasValue)
            {
                Text = "Ürün Güncelle";
                UrunBilgileriniYukle(_duzenlenecekUrunId.Value);
            }
            else
            {
                Text = "Yeni Ürün Ekle";
            }
        }

        private void ArayuzOlustur()
        {
            Size = new Size(440, 500);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            int y = 20;
            int lblX = 25, ctrlX = 165, ctrlW = 230;

            Controls.Add(new Label { Text = "Barkod:", Location = new Point(lblX, y + 3), AutoSize = true });
            txtBarkod = new TextBox { Location = new Point(ctrlX, y), Width = ctrlW };
            Controls.Add(txtBarkod);
            y += 40;

            Controls.Add(new Label { Text = "Ürün Adı:", Location = new Point(lblX, y + 3), AutoSize = true });
            txtUrunAdi = new TextBox { Location = new Point(ctrlX, y), Width = ctrlW };
            Controls.Add(txtUrunAdi);
            y += 40;

            Controls.Add(new Label { Text = "Kategori:", Location = new Point(lblX, y + 3), AutoSize = true });
            cmbKategori = new ComboBox { Location = new Point(ctrlX, y), Width = ctrlW, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbKategori.SelectedIndexChanged += CmbKategori_SelectedIndexChanged;
            Controls.Add(cmbKategori);
            y += 40;

            Controls.Add(new Label { Text = "Birim Fiyat (TL):", Location = new Point(lblX, y + 3), AutoSize = true });
            txtFiyat = new TextBox { Location = new Point(ctrlX, y), Width = ctrlW };
            Controls.Add(txtFiyat);
            y += 40;

            Controls.Add(new Label { Text = "Stok Miktarı:", Location = new Point(lblX, y + 3), AutoSize = true });
            nudStok = new NumericUpDown { Location = new Point(ctrlX, y), Width = ctrlW, Minimum = 0, Maximum = 100000 };
            Controls.Add(nudStok);
            y += 40;

            Controls.Add(new Label { Text = "Kritik Stok:", Location = new Point(lblX, y + 3), AutoSize = true });
            nudKritikStok = new NumericUpDown { Location = new Point(ctrlX, y), Width = ctrlW, Minimum = 0, Maximum = 10000, Value = 10 };
            Controls.Add(nudKritikStok);
            y += 40;

            Controls.Add(new Label { Text = "KDV Oranı (%):", Location = new Point(lblX, y + 3), AutoSize = true });
            txtKdv = new TextBox { Location = new Point(ctrlX, y), Width = ctrlW, Text = "20" };
            Controls.Add(txtKdv);
            y += 40;

            lblSkt = new Label { Text = "Son Kullanma Tarihi:", Location = new Point(lblX, y + 3), AutoSize = true };
            dtpSkt = new DateTimePicker { Location = new Point(ctrlX, y), Width = ctrlW, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(3) };
            Controls.Add(lblSkt);
            Controls.Add(dtpSkt);
            y += 40;

            lblGaranti = new Label { Text = "Garanti Süresi (Ay):", Location = new Point(lblX, y + 3), AutoSize = true };
            nudGaranti = new NumericUpDown { Location = new Point(ctrlX, y), Width = ctrlW, Minimum = 0, Maximum = 120, Value = 24 };
            Controls.Add(lblGaranti);
            Controls.Add(nudGaranti);
            y += 50;

            Button btnKaydet = new Button
            {
                Text = "Kaydet",
                Location = new Point(165, y),
                Size = new Size(110, 36),
                BackColor = Color.FromArgb(27, 54, 93),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnKaydet.Click += BtnKaydet_Click;

            Button btnIptal = new Button
            {
                Text = "İptal",
                Location = new Point(285, y),
                Size = new Size(110, 36),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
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

                // Urun sınıfı kurucusu üzerinden doğrulama (geçersiz veride ArgumentException fırlatır)
                Urun urun = new Urun(txtBarkod.Text, txtUrunAdi.Text, fiyat, stok, katId)
                {
                    KritikStok = (int)nudKritikStok.Value,
                    KdvOrani = kdv,
                    SonKullanmaTarihi = (katId == 1) ? (DateTime?)dtpSkt.Value.Date : null,
                    GarantiSuresiAy = (katId == 3) ? (int?)nudGaranti.Value : null
                };

                SqlParameter pSkt = new SqlParameter("@skt", SqlDbType.Date)
                {
                    Value = (object)urun.SonKullanmaTarihi ?? DBNull.Value
                };
                SqlParameter pGaranti = new SqlParameter("@garanti", SqlDbType.Int)
                {
                    Value = (object)urun.GarantiSuresiAy ?? DBNull.Value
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