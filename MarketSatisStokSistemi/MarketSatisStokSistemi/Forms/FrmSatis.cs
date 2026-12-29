using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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
        private readonly Timer _canliAramaTimer = new Timer();
        private FrmKameraBarkod _frmKamera;
        private ListBox _lstOneri;
        private bool _programatikBarkodDegisiyor;

        public FrmSatis()
        {
            InitializeComponent();
            MarketSatisStokSistemi.Services.TemaYoneticisi.Uygula(this);
            CanliAramaAltyapisiniKur();
        }

        private void CanliAramaAltyapisiniKur()
        {
            _canliAramaTimer.Interval = 150;
            _canliAramaTimer.Tick += CanliAramaTimer_Tick;

            txtBarkod.TextChanged += TxtBarkod_TextChanged;
            txtBarkod.KeyDown += TxtBarkod_KeyDown;

            _lstOneri = new ListBox
            {
                Name = "lstCanliOneri",
                Visible = false,
                Font = new Font("Segoe UI", 9.5f),
                Height = 165,
                Width = Math.Max(340, txtBarkod.Width + 120),
                IntegralHeight = false,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            _lstOneri.DoubleClick += (s, e) => SeciliOneriyiSepeteAktar();
            _lstOneri.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SeciliOneriyiSepeteAktar();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    _lstOneri.Visible = false;
                    txtBarkod.Focus();
                }
            };

            this.Controls.Add(_lstOneri);
            _lstOneri.BringToFront();

            this.MouseDown += (s, e) =>
            {
                if (!_lstOneri.Bounds.Contains(e.Location))
                    _lstOneri.Visible = false;
            };
        }

        private void OneriListesiniKonumlandir()
        {
            if (_lstOneri == null || txtBarkod == null) return;

            Point ekranKonumu = txtBarkod.PointToScreen(new Point(0, txtBarkod.Height + 2));
            Point formKonumu = this.PointToClient(ekranKonumu);

            _lstOneri.Left = Math.Max(8, formKonumu.X);
            _lstOneri.Top = Math.Max(8, formKonumu.Y);
            _lstOneri.Width = Math.Min(Math.Max(340, txtBarkod.Width + 120), this.ClientSize.Width - _lstOneri.Left - 16);
            _lstOneri.BringToFront();
        }

        private void TxtBarkod_TextChanged(object sender, EventArgs e)
        {
            if (_programatikBarkodDegisiyor) return;

            _canliAramaTimer.Stop();
            _canliAramaTimer.Start();
        }

        private void CanliAramaTimer_Tick(object sender, EventArgs e)
        {
            _canliAramaTimer.Stop();
            if (IsDisposed) return;

            string metin = txtBarkod.Text.Trim();
            if (metin.Length < 2)
            {
                _lstOneri.Visible = false;
                return;
            }

            try
            {
                string sql = @"
                    SELECT TOP 12 UrunID, Barkod, UrunAdi, BirimFiyat, StokMiktari
                    FROM dbo.Urunler
                    WHERE Barkod LIKE @arama OR UrunAdi LIKE @arama
                    ORDER BY CASE WHEN Barkod LIKE @baslangic THEN 0 ELSE 1 END, UrunAdi ASC";

                DataTable dt = _db.ExecuteQuery(
                    sql,
                    new SqlParameter("@arama", "%" + metin + "%"),
                    new SqlParameter("@baslangic", metin + "%"));

                if (dt.Rows.Count == 0)
                {
                    _lstOneri.DataSource = null;
                    _lstOneri.Visible = false;
                    return;
                }

                dt.Columns.Add("Gorunum", typeof(string));
                foreach (DataRow r in dt.Rows)
                {
                    r["Gorunum"] = $"{r["Barkod"]}  |  {r["UrunAdi"]}  ({Convert.ToDecimal(r["BirimFiyat"]):N2} TL, Stok: {r["StokMiktari"]})";
                }

                OneriListesiniKonumlandir();
                _lstOneri.DisplayMember = "Gorunum";
                _lstOneri.ValueMember = "UrunID";
                _lstOneri.DataSource = dt;
                _lstOneri.Visible = true;
                _lstOneri.BringToFront();
            }
            catch
            {
                _lstOneri.Visible = false;
            }
        }

        private void SeciliOneriyiSepeteAktar()
        {
            if (_lstOneri.SelectedItem is DataRowView row)
            {
                string barkod = Convert.ToString(row["Barkod"]);
                _lstOneri.Visible = false;

                int adet = (int)nudAdet.Value;
                string mesaj;
                if (UrunuBarkodlaSepeteEkle(barkod, adet, out mesaj))
                {
                    BarkodKutusunuTemizle();
                    nudAdet.Value = 1;
                    txtBarkod.Focus();
                }
                else
                {
                    MessageBox.Show(mesaj, "Sepet İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BarkodKutusunuTemizle()
        {
            _programatikBarkodDegisiyor = true;
            txtBarkod.Clear();
            _programatikBarkodDegisiyor = false;
        }

        private void FrmSatis_Load(object sender, EventArgs e)
        {
            KameraVeBarkodCubugunuEkle();
            this.FormClosing += FrmSatis_FormClosing;

            cmbOdemeTuru.SelectedIndex = 0;
            SepetGorunumunuYenile();
            txtBarkod.Focus();
        }

        private void KameraVeBarkodCubugunuEkle()
        {
            const int barYukseklik = 42;

            Dictionary<Control, AnchorStyles> eskiAnchorlar = new Dictionary<Control, AnchorStyles>();
            foreach (Control c in this.Controls)
            {
                if (c == _lstOneri) continue;
                eskiAnchorlar[c] = c.Anchor;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            if (this.WindowState == FormWindowState.Normal)
            {
                int hedefYukseklik = this.Height + barYukseklik;
                int ekranMax = Screen.FromControl(this).WorkingArea.Height;
                this.Height = Math.Min(hedefYukseklik, ekranMax);
            }

            foreach (Control c in this.Controls)
            {
                if (c == _lstOneri) continue;
                if (c.Dock == DockStyle.None)
                    c.Top += barYukseklik;
            }

            foreach (var kvp in eskiAnchorlar)
                kvp.Key.Anchor = kvp.Value;

            Panel ustBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = barYukseklik,
                BackColor = Color.FromArgb(236, 241, 247),
                Padding = new Padding(10, 6, 10, 6)
            };

            Button btnKamera = new Button
            {
                Text = "Kamera ile Barkod Okut",
                Width = 190,
                Height = 30,
                Left = 10,
                Top = 6,
                BackColor = Color.FromArgb(25, 135, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnKamera.FlatAppearance.BorderSize = 0;
            btnKamera.Click += BtnKameraAc_Click;

            Button btnBarkodlar = new Button
            {
                Text = "Barkod Oluştur / Göster",
                Width = 190,
                Height = 30,
                Left = 210,
                Top = 6,
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnBarkodlar.FlatAppearance.BorderSize = 0;
            btnBarkodlar.Click += BtnBarkodlarAc_Click;

            ustBar.Controls.Add(btnKamera);
            ustBar.Controls.Add(btnBarkodlar);
            this.Controls.Add(ustBar);

            if (_lstOneri != null)
                _lstOneri.BringToFront();
        }

        private void BtnKameraAc_Click(object sender, EventArgs e)
        {
            if (_frmKamera != null && !_frmKamera.IsDisposed)
            {
                _frmKamera.BringToFront();
                _frmKamera.Focus();
                return;
            }

            _frmKamera = new FrmKameraBarkod(KameraBarkodundanEkle);
            Rectangle alan = Screen.FromControl(this).WorkingArea;
            int hedefX = Math.Min(this.Right + 8, alan.Right - _frmKamera.Width);
            int hedefY = Math.Max(alan.Top, Math.Min(this.Top, alan.Bottom - _frmKamera.Height));
            _frmKamera.Location = new Point(Math.Max(alan.Left, hedefX), hedefY);
            _frmKamera.Show(this);
        }

        private void BtnBarkodlarAc_Click(object sender, EventArgs e)
        {
            using (FrmBarkodlar frm = new FrmBarkodlar())
            {
                frm.ShowDialog(this);
            }
        }

        private void FrmSatis_FormClosing(object sender, FormClosingEventArgs e)
        {
            _canliAramaTimer.Stop();
            if (_frmKamera != null && !_frmKamera.IsDisposed)
            {
                _frmKamera.Close();
            }
        }

        private bool KameraBarkodundanEkle(string barkod, out string mesaj)
        {
            _programatikBarkodDegisiyor = true;
            txtBarkod.Text = barkod;
            _programatikBarkodDegisiyor = false;

            bool eklendi = UrunuBarkodlaSepeteEkle(barkod, 1, out mesaj);
            if (eklendi)
            {
                BarkodKutusunuTemizle();
                nudAdet.Value = 1;
            }
            return eklendi;
        }

        private void TxtBarkod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && _lstOneri.Visible && _lstOneri.Items.Count > 0)
            {
                _lstOneri.Focus();
                _lstOneri.SelectedIndex = 0;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                _lstOneri.Visible = false;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (_lstOneri.Visible && _lstOneri.SelectedItem != null)
                    SeciliOneriyiSepeteAktar();
                else
                    SepeteBarkodlaUrunEkle();
            }
        }

        private void BtnSepeteEkle_Click(object sender, EventArgs e)
        {
            _lstOneri.Visible = false;
            SepeteBarkodlaUrunEkle();
        }

        private void SepeteBarkodlaUrunEkle()
        {
            string barkod = txtBarkod.Text.Trim();
            if (string.IsNullOrWhiteSpace(barkod))
            {
                MessageBox.Show("Lütfen bir barkod veya ürün adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBarkod.Focus();
                return;
            }

            int adet = (int)nudAdet.Value;
            string mesaj;
            if (UrunuBarkodlaSepeteEkle(barkod, adet, out mesaj))
            {
                BarkodKutusunuTemizle();
                nudAdet.Value = 1;
                txtBarkod.Focus();
            }
            else
            {
                MessageBox.Show(mesaj, "Sepet İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBarkod.SelectAll();
                txtBarkod.Focus();
            }
        }

        private bool UrunuBarkodlaSepeteEkle(string barkod, int adet, out string mesaj)
        {
            try
            {
                DataTable dt = _db.ExecuteQuery(
                    "SELECT * FROM dbo.Urunler WHERE Barkod = @barkod",
                    new SqlParameter("@barkod", barkod));

                if (dt.Rows.Count == 0)
                {
                    mesaj = $"'{barkod}' barkoduna ait ürün bulunamadı.";
                    return false;
                }

                Urun urun = VeritabanindanPolimorfikUrunOlustur(dt.Rows[0]);
                _sepet.UrunEkle(urun, adet);
                SepetGorunumunuYenile();

                mesaj = $"Sepete eklendi: {urun.UrunAdi} ({urun.Barkod})";
                return true;
            }
            catch (Exception ex)
            {
                mesaj = ex.Message;
                return false;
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