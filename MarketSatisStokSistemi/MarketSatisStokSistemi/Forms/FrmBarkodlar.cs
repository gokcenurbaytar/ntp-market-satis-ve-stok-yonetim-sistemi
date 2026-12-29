using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using MarketSatisStokSistemi.Data;
using ZXing;
using ZXing.Common;

namespace MarketSatisStokSistemi.Forms
{
    public class FrmBarkodlar : Form
    {
        private readonly VeriTabani _db = new VeriTabani();
        private TextBox txtAra;
        private DataGridView dgvUrunler;
        private PictureBox picBarkod;
        private Label lblSeciliBilgi;
        private Label lblDurum;
        private Button btnKaydet;
        private Button btnTumunuKaydet;
        private Button btnBuyut;

        public FrmBarkodlar()
        {
            ArayuzuOlustur();
            UrunleriYukle("");
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Barkod Oluşturucu (CODE_128)";
            this.Size = new Size(1020, 580);
            this.MinimumSize = new Size(880, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(248, 249, 250);

            Panel pnlSol = new Panel
            {
                Dock = DockStyle.Left,
                Width = 500,
                Padding = new Padding(12)
            };

            Panel pnlUstAra = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                Width = 476
            };

            Label lblAra = new Label
            {
                Text = "Ürün / Barkod Ara:",
                Left = 0,
                Top = 6,
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            txtAra = new TextBox
            {
                Left = 132,
                Top = 3,
                Width = 344,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.5f)
            };
            txtAra.TextChanged += (s, e) => UrunleriYukle(txtAra.Text.Trim());

            pnlUstAra.Controls.Add(lblAra);
            pnlUstAra.Controls.Add(txtAra);

            dgvUrunler = new DataGridView
            {
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Both,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            dgvUrunler.SelectionChanged += DgvUrunler_SelectionChanged;
            dgvUrunler.CellDoubleClick += (s, e) => BuyukPencereAc();

            pnlSol.Controls.Add(dgvUrunler);
            pnlSol.Controls.Add(pnlUstAra);

            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };

            lblSeciliBilgi = new Label
            {
                Text = "Listeden bir ürün seçin.",
                Dock = DockStyle.Top,
                Height = 46,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            picBarkod = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 320,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            picBarkod.DoubleClick += (s, e) => BuyukPencereAc();

            Panel pnlButonlar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                Padding = new Padding(0, 10, 0, 0)
            };

            btnBuyut = new Button
            {
                Text = "Ekranda Büyük Göster",
                Left = 0,
                Top = 10,
                Width = 175,
                Height = 36,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBuyut.FlatAppearance.BorderSize = 0;
            btnBuyut.Click += (s, e) => BuyukPencereAc();

            btnKaydet = new Button
            {
                Text = "Seçili Barkodu Kaydet (.png)",
                Left = 185,
                Top = 10,
                Width = 220,
                Height = 36,
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            btnTumunuKaydet = new Button
            {
                Text = "Tüm Ürün Barkodlarını Klasöre Kaydet (PNG)",
                Left = 0,
                Top = 54,
                Width = 405,
                Height = 36,
                BackColor = Color.FromArgb(25, 135, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTumunuKaydet.FlatAppearance.BorderSize = 0;
            btnTumunuKaydet.Click += BtnTumunuKaydet_Click;

            pnlButonlar.Controls.Add(btnBuyut);
            pnlButonlar.Controls.Add(btnKaydet);
            pnlButonlar.Controls.Add(btnTumunuKaydet);

            lblDurum = new Label
            {
                Dock = DockStyle.Fill,
                Text = "İpucu: Kaydedilen PNG'leri telefona gönderip tam ekran açarak kameraya okutabilirsiniz.",
                ForeColor = Color.FromArgb(73, 80, 87),
                Font = new Font("Segoe UI", 9f),
                Padding = new Padding(0, 8, 0, 0)
            };

            pnlSag.Controls.Add(lblDurum);
            pnlSag.Controls.Add(pnlButonlar);
            pnlSag.Controls.Add(picBarkod);
            pnlSag.Controls.Add(lblSeciliBilgi);

            this.Controls.Add(pnlSag);
            this.Controls.Add(pnlSol);

            this.FormClosing += (s, e) =>
            {
                if (picBarkod.Image != null)
                {
                    Image eski = picBarkod.Image;
                    picBarkod.Image = null;
                    eski.Dispose();
                }
            };
        }

        private void UrunleriYukle(string arama)
        {
            string sql = @"
                SELECT UrunID, Barkod, UrunAdi,
                       CASE KategoriID WHEN 1 THEN N'Gıda' WHEN 2 THEN N'Temizlik' WHEN 3 THEN N'Elektronik' ELSE N'Diğer' END AS Kategori,
                       BirimFiyat, StokMiktari, SonKullanmaTarihi
                FROM dbo.Urunler
                WHERE (@ara = N'' OR Barkod LIKE @araLike OR UrunAdi LIKE @araLike)
                ORDER BY KategoriID, UrunAdi";

            DataTable dt = _db.ExecuteQuery(
                sql,
                new SqlParameter("@ara", arama),
                new SqlParameter("@araLike", "%" + arama + "%"));

            dgvUrunler.DataSource = dt;
            if (dgvUrunler.Columns["UrunID"] != null)
                dgvUrunler.Columns["UrunID"].Visible = false;
            if (dgvUrunler.Columns["SonKullanmaTarihi"] != null)
                dgvUrunler.Columns["SonKullanmaTarihi"].HeaderText = "SKT";
        }

        private void DgvUrunler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null) return;

            string barkod = dgvUrunler.CurrentRow.Cells["Barkod"].Value.ToString();
            string ad = dgvUrunler.CurrentRow.Cells["UrunAdi"].Value.ToString();
            decimal fiyat = Convert.ToDecimal(dgvUrunler.CurrentRow.Cells["BirimFiyat"].Value);
            string kategori = dgvUrunler.CurrentRow.Cells["Kategori"].Value.ToString();

            string sktBilgi = "";
            object sktObj = dgvUrunler.CurrentRow.Cells["SonKullanmaTarihi"].Value;
            if (sktObj != null && sktObj != DBNull.Value)
            {
                DateTime skt = Convert.ToDateTime(sktObj);
                sktBilgi = skt.Date < DateTime.Today
                    ? $" | SKT GEÇMİŞ ({skt:dd.MM.yyyy})"
                    : $" | SKT: {skt:dd.MM.yyyy}";
            }

            lblSeciliBilgi.Text = $"{ad}\n{kategori} | {fiyat:N2} TL{sktBilgi}";

            Image eski = picBarkod.Image;
            picBarkod.Image = BarkodGorseliOlustur(barkod, ad, fiyat);
            if (eski != null) eski.Dispose();
        }

        private Bitmap BarkodGorseliOlustur(string barkod, string urunAdi, decimal fiyat)
        {
            BarcodeWriter writer = new BarcodeWriter
            {
                Format = BarcodeFormat.CODE_128,
                Options = new EncodingOptions
                {
                    Width = 600,
                    Height = 190,
                    Margin = 20,
                    PureBarcode = true
                }
            };

            using (Bitmap hamBarkod = writer.Write(barkod))
            {
                Bitmap tuval = new Bitmap(760, 340);
                using (Graphics g = Graphics.FromImage(tuval))
                {
                    g.Clear(Color.White);

                    using (StringFormat ortala = new StringFormat { Alignment = StringAlignment.Center })
                    using (Font fBaslik = new Font("Segoe UI", 16f, FontStyle.Bold))
                    using (Font fBarkod = new Font("Consolas", 19f, FontStyle.Bold))
                    using (Font fAlt = new Font("Segoe UI", 11.5f, FontStyle.Regular))
                    {
                        g.DrawString(urunAdi, fBaslik, Brushes.Black, new RectangleF(20, 18, 720, 38), ortala);

                        int x = (tuval.Width - hamBarkod.Width) / 2;
                        g.DrawImageUnscaled(hamBarkod, x, 64);

                        g.DrawString(barkod, fBarkod, Brushes.Black, new RectangleF(20, 262, 720, 34), ortala);
                        g.DrawString($"{fiyat:N2} TL", fAlt, Brushes.DimGray, new RectangleF(20, 298, 720, 24), ortala);
                    }
                }
                return tuval;
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null || picBarkod.Image == null) return;

            string barkod = dgvUrunler.CurrentRow.Cells["Barkod"].Value.ToString();
            string ad = dgvUrunler.CurrentRow.Cells["UrunAdi"].Value.ToString();

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Görseli|*.png";
                sfd.FileName = DosyaAdiTemizle($"{barkod}_{ad}") + ".png";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    picBarkod.Image.Save(sfd.FileName, ImageFormat.Png);
                    lblDurum.Text = "Kaydedildi: " + sfd.FileName;
                }
            }
        }

        private void BtnTumunuKaydet_Click(object sender, EventArgs e)
        {
            string klasor = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Barkodlar");
            Directory.CreateDirectory(klasor);

            DataTable dt = _db.ExecuteQuery("SELECT Barkod, UrunAdi, BirimFiyat FROM dbo.Urunler ORDER BY KategoriID, UrunAdi");
            int sayac = 0;

            foreach (DataRow row in dt.Rows)
            {
                string barkod = row["Barkod"].ToString();
                string ad = row["UrunAdi"].ToString();
                decimal fiyat = Convert.ToDecimal(row["BirimFiyat"]);

                using (Bitmap bmp = BarkodGorseliOlustur(barkod, ad, fiyat))
                {
                    string dosyaAdi = DosyaAdiTemizle($"{barkod}_{ad}") + ".png";
                    bmp.Save(Path.Combine(klasor, dosyaAdi), ImageFormat.Png);
                    sayac++;
                }
            }

            lblDurum.Text = $"{sayac} adet barkod PNG olarak kaydedildi: {klasor}";
            Process.Start("explorer.exe", klasor);
        }

        private void BuyukPencereAc()
        {
            if (dgvUrunler.CurrentRow == null || picBarkod.Image == null) return;

            string ad = dgvUrunler.CurrentRow.Cells["UrunAdi"].Value.ToString();
            Bitmap kopya = new Bitmap(picBarkod.Image);

            using (Form buyuk = new Form())
            {
                buyuk.Text = "Barkod - " + ad;
                buyuk.Size = new Size(880, 440);
                buyuk.StartPosition = FormStartPosition.CenterParent;
                buyuk.BackColor = Color.White;

                PictureBox pb = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    Image = kopya,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.White
                };
                buyuk.Controls.Add(pb);
                buyuk.ShowDialog(this);
            }
            kopya.Dispose();
        }

        private string DosyaAdiTemizle(string metin)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                metin = metin.Replace(c, '_');
            return metin.Replace(' ', '_');
        }
    }
}