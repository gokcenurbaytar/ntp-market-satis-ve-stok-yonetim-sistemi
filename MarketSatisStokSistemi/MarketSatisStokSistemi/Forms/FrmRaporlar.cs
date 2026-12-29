using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MarketSatisStokSistemi.Data;
using MarketSatisStokSistemi.Services;

namespace MarketSatisStokSistemi.Forms
{
    public partial class FrmRaporlar : Form
    {
        private readonly VeriTabani _db = new VeriTabani();
        private readonly GeminiAnalizServisi _aiServis = new GeminiAnalizServisi();
        private Button btnSktFireOnleme;

        public FrmRaporlar()
        {
            InitializeComponent();
            SktFireButonuEkle();
            MarketSatisStokSistemi.Services.TemaYoneticisi.Uygula(this);
        }

        private void SktFireButonuEkle()
        {
            if (btnAiRaporKaydet == null || btnAiRaporKaydet.Parent == null)
                return;

            if (txtApiKey != null && txtApiKey.Width > 180)
            {
                txtApiKey.Width -= 85;
                if (btnAiAnalizEt != null)
                    btnAiAnalizEt.Left = txtApiKey.Right + 8;
                btnAiRaporKaydet.Left = (btnAiAnalizEt != null ? btnAiAnalizEt.Right : txtApiKey.Right) + 8;
            }

            btnSktFireOnleme = new Button
            {
                Name = "btnSktFireOnleme",
                Text = "SKT AI İndirim",
                Size = new Size(135, btnAiRaporKaydet.Height),
                Location = new Point(btnAiRaporKaydet.Right + 8, btnAiRaporKaydet.Top),
                BackColor = Color.FromArgb(217, 119, 6),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = btnAiRaporKaydet.Font,
                Cursor = Cursors.Hand
            };
            btnSktFireOnleme.FlatAppearance.BorderSize = 0;
            btnSktFireOnleme.Click += BtnSktFireOnleme_Click;

            btnAiRaporKaydet.Parent.Controls.Add(btnSktFireOnleme);
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Today.AddDays(-7);
            dtpBitis.Value = DateTime.Today;
            txtApiKey.Text = _aiServis.KayitliApiAnahtariniGetir();
            TumVerileriYenile();
        }

        private void BtnYenile_Click(object sender, EventArgs e)
        {
            TumVerileriYenile();
        }

        private void BtnAiSekmeyeGit_Click(object sender, EventArgs e)
        {
            tabRaporlar.SelectedTab = tpYapayZeka;
        }

        private void TumVerileriYenile()
        {
            try
            {
                OzetKartlariYukle();
                KritikStoklariYukle();
                EnCokSatanlariYukle();
                SatislariYukle(false);
                StokHareketleriniYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor verileri yüklenirken hata oluştu:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OzetKartlariYukle()
        {
            DataTable dtCiro = _db.ExecuteQuery(@"
                SELECT ISNULL(SUM(GenelToplam), 0) AS Ciro
                FROM dbo.Satislar
                WHERE CAST(SatisTarihi AS DATE) = CAST(GETDATE() AS DATE)");
            decimal bugunCiro = Convert.ToDecimal(dtCiro.Rows[0]["Ciro"]);
            lblKartCiroDeger.Text = $"{bugunCiro:N2} TL";

            DataTable dtSatis = _db.ExecuteQuery("SELECT COUNT(*) AS Sayi FROM dbo.Satislar");
            lblKartSatisDeger.Text = $"{dtSatis.Rows[0]["Sayi"]} Adet";

            DataTable dtKritik = _db.ExecuteQuery("SELECT COUNT(*) AS Sayi FROM dbo.Urunler WHERE StokMiktari <= KritikStok");
            lblKartKritikDeger.Text = $"{dtKritik.Rows[0]["Sayi"]} Ürün";

            DataTable dtSkt = _db.ExecuteQuery(@"
                SELECT COUNT(*) AS Sayi
                FROM dbo.Urunler
                WHERE SonKullanmaTarihi IS NOT NULL
                  AND SonKullanmaTarihi <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE))");
            lblKartSktDeger.Text = $"{dtSkt.Rows[0]["Sayi"]} Ürün";
        }

        private void KritikStoklariYukle()
        {
            string sql = @"
                SELECT U.UrunID, U.Barkod, U.UrunAdi AS [Ürün Adı], K.KategoriAdi AS [Kategori],
                       U.StokMiktari AS [Mevcut Stok], U.KritikStok AS [Kritik Sınır],
                       U.SonKullanmaTarihi AS [SKT],
                       CASE
                           WHEN U.SonKullanmaTarihi IS NOT NULL AND U.SonKullanmaTarihi < CAST(GETDATE() AS DATE) THEN 'SKT GEÇMİŞ!'
                           WHEN U.StokMiktari = 0 THEN 'STOK TÜKENDİ'
                           WHEN U.StokMiktari <= U.KritikStok THEN 'KRİTİK STOK'
                           ELSE 'SKT YAKLAŞIYOR'
                       END AS [Uyarı Durumu]
                FROM dbo.Urunler U
                INNER JOIN dbo.Kategoriler K ON U.KategoriID = K.KategoriID
                WHERE U.StokMiktari <= U.KritikStok
                   OR (U.SonKullanmaTarihi IS NOT NULL AND U.SonKullanmaTarihi <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE)))
                ORDER BY U.StokMiktari ASC, U.SonKullanmaTarihi ASC";

            dgvKritikStok.DataSource = _db.ExecuteQuery(sql);
            if (dgvKritikStok.Columns["UrunID"] != null)
            {
                dgvKritikStok.Columns["UrunID"].Visible = false;
            }
        }

        private void EnCokSatanlariYukle()
        {
            string sql = @"
                SELECT TOP 15
                    U.Barkod,
                    U.UrunAdi AS [Ürün Adı],
                    K.KategoriAdi AS [Kategori],
                    SUM(SK.Adet) AS [Toplam Satış Adedi],
                    SUM(SK.SatirToplam) AS [Toplam Ciro (TL)],
                    U.StokMiktari AS [Kalan Stok]
                FROM dbo.SatisKalemleri SK
                INNER JOIN dbo.Urunler U ON SK.UrunID = U.UrunID
                INNER JOIN dbo.Kategoriler K ON U.KategoriID = K.KategoriID
                GROUP BY U.Barkod, U.UrunAdi, K.KategoriAdi, U.StokMiktari
                ORDER BY SUM(SK.Adet) DESC, SUM(SK.SatirToplam) DESC";

            dgvEnCokSatanlar.DataSource = _db.ExecuteQuery(sql);
        }

        private void BtnHizliStokEkle_Click(object sender, EventArgs e)
        {
            if (dgvKritikStok.CurrentRow == null)
            {
                MessageBox.Show("Lütfen stok girişi yapılacak ürünü tablodan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int urunId = Convert.ToInt32(dgvKritikStok.CurrentRow.Cells["UrunID"].Value);
            string urunAdi = dgvKritikStok.CurrentRow.Cells["Ürün Adı"].Value.ToString();
            int eklenecekAdet = (int)nudStokEkleMiktar.Value;

            try
            {
                _db.ExecuteNonQuery(
                    "UPDATE dbo.Urunler SET StokMiktari = StokMiktari + @miktar WHERE UrunID = @id",
                    new SqlParameter("@miktar", eklenecekAdet),
                    new SqlParameter("@id", urunId));

                _db.ExecuteNonQuery(@"
                    INSERT INTO dbo.StokHareketleri (UrunID, HareketTuru, Miktar, HareketTarihi, Aciklama)
                    VALUES (@id, 'GIRIS', @miktar, GETDATE(), @aciklama)",
                    new SqlParameter("@id", urunId),
                    new SqlParameter("@miktar", eklenecekAdet),
                    new SqlParameter("@aciklama", "Rapor Ekranından Hızlı Stok Girişi"));

                MessageBox.Show($"'{urunAdi}' ürününe +{eklenecekAdet} adet stok eklendi.", "Stok Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TumVerileriYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok girişi sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SatislariYukle(bool tarihFiltreli)
        {
            string sql = @"
                SELECT SatisID, FisNo AS [Fiş No], SatisTarihi AS [Tarih],
                       AraToplam AS [Ara Toplam], ToplamKdv AS [KDV],
                       IndirimTutari AS [İndirim], GenelToplam AS [Genel Toplam (TL)],
                       OdemeTuru AS [Ödeme Türü]
                FROM dbo.Satislar";

            DataTable dt;
            if (tarihFiltreli)
            {
                sql += " WHERE CAST(SatisTarihi AS DATE) BETWEEN @baslangic AND @bitis ORDER BY SatisTarihi DESC";
                dt = _db.ExecuteQuery(sql,
                    new SqlParameter("@baslangic", dtpBaslangic.Value.Date),
                    new SqlParameter("@bitis", dtpBitis.Value.Date));
            }
            else
            {
                sql += " ORDER BY SatisTarihi DESC";
                dt = _db.ExecuteQuery(sql);
            }

            dgvSatislar.DataSource = dt;
            if (dgvSatislar.Columns["SatisID"] != null)
            {
                dgvSatislar.Columns["SatisID"].Visible = false;
            }

            if (dt.Rows.Count == 0)
            {
                dgvSatisKalemleri.DataSource = null;
                lblFisDetayBaslik.Text = "Seçili Fişin Kalem Detayları:";
            }
        }

        private void DgvSatislar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSatislar.CurrentRow == null || dgvSatislar.CurrentRow.Cells["SatisID"].Value == null)
                return;

            int satisId = Convert.ToInt32(dgvSatislar.CurrentRow.Cells["SatisID"].Value);
            string fisNo = dgvSatislar.CurrentRow.Cells["Fiş No"].Value.ToString();
            lblFisDetayBaslik.Text = $"Seçili Fişin Kalem Detayları ({fisNo}):";

            string sql = @"
                SELECT U.Barkod, U.UrunAdi AS [Ürün Adı], SK.Adet,
                       SK.BirimFiyat AS [Birim Fiyat], SK.KdvOrani AS [KDV %],
                       SK.SatirToplam AS [Satır Toplam (TL)]
                FROM dbo.SatisKalemleri SK
                INNER JOIN dbo.Urunler U ON SK.UrunID = U.UrunID
                WHERE SK.SatisID = @satisId";

            dgvSatisKalemleri.DataSource = _db.ExecuteQuery(sql, new SqlParameter("@satisId", satisId));
        }

        private void BtnSatisFiltrele_Click(object sender, EventArgs e)
        {
            SatislariYukle(true);
        }

        private void BtnTumSatislar_Click(object sender, EventArgs e)
        {
            SatislariYukle(false);
        }

        private void StokHareketleriniYukle()
        {
            string sql = @"
                SELECT SH.HareketID AS [Kayıt No], U.Barkod, U.UrunAdi AS [Ürün Adı],
                       SH.HareketTuru AS [Hareket Türü], SH.Miktar,
                       SH.HareketTarihi AS [Tarih], SH.Aciklama AS [Açıklama]
                FROM dbo.StokHareketleri SH
                INNER JOIN dbo.Urunler U ON SH.UrunID = U.UrunID
                ORDER BY SH.HareketTarihi DESC";

            dgvStokHareketleri.DataSource = _db.ExecuteQuery(sql);
        }

        private string FiyatKolonunuBul()
        {
            DataTable dt = _db.ExecuteQuery("SELECT TOP 1 * FROM dbo.Urunler");
            if (dt.Columns.Contains("SatisFiyati")) return "SatisFiyati";
            if (dt.Columns.Contains("BirimFiyat")) return "BirimFiyat";
            return "Fiyat";
        }

        private Dictionary<int, int> IndirimOranlariniDuzenleDialog(
            List<Tuple<int, string, decimal, decimal, int>> oneriler)
        {
            using (Form dlg = new Form())
            {
                dlg.Text = "AI İndirim Oranını Düzenle ve Onayla";
                dlg.Size = new Size(560, 360);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                DataGridView grid = new DataGridView
                {
                    Dock = DockStyle.Top,
                    Height = 250,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    RowHeadersVisible = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White
                };

                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "UrunID", HeaderText = "ID", ReadOnly = true, Width = 50 });
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "UrunAdi", HeaderText = "Ürün", ReadOnly = true, FillWeight = 180 });
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "EskiFiyat", HeaderText = "Mevcut", ReadOnly = true, Width = 80 });
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Indirim", HeaderText = "İndirim %", ReadOnly = false, Width = 80 });

                foreach (var item in oneriler)
                {
                    grid.Rows.Add(item.Item1, item.Item2, $"{item.Item3:N2} TL", item.Item5);
                }

                Label lblNot = new Label
                {
                    Text = "İndirim % sütununa çift tıklayıp 0–70 arası değer girebilirsin (0 = atla).",
                    Location = new Point(12, 258),
                    Size = new Size(520, 22)
                };

                Button btnUygula = new Button
                {
                    Text = "Uygula",
                    DialogResult = DialogResult.OK,
                    Location = new Point(356, 288),
                    Size = new Size(90, 30),
                    BackColor = Color.FromArgb(217, 119, 6),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                Button btnIptal = new Button
                {
                    Text = "İptal",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(454, 288),
                    Size = new Size(80, 30)
                };

                dlg.Controls.Add(grid);
                dlg.Controls.Add(lblNot);
                dlg.Controls.Add(btnUygula);
                dlg.Controls.Add(btnIptal);
                dlg.AcceptButton = btnUygula;
                dlg.CancelButton = btnIptal;

                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return null;

                Dictionary<int, int> sonuc = new Dictionary<int, int>();
                foreach (DataGridViewRow row in grid.Rows)
                {
                    int id = Convert.ToInt32(row.Cells["UrunID"].Value);
                    string raw = Convert.ToString(row.Cells["Indirim"].Value).Replace("%", "").Trim();
                    if (!int.TryParse(raw, out int oran)) oran = 0;
                    if (oran < 0) oran = 0;
                    if (oran > 70) oran = 70;
                    sonuc[id] = oran;
                }
                return sonuc;
            }
        }

        private async void BtnSktFireOnleme_Click(object sender, EventArgs e)
        {
            string apiKey = txtApiKey.Text.Trim();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                MessageBox.Show("Lütfen üst kutuya Gemini API anahtarınızı yapıştırın.", "API Anahtarı Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApiKey.Focus();
                return;
            }

            try
            {
                btnSktFireOnleme.Enabled = false;
                btnAiAnalizEt.Enabled = false;
                btnSktFireOnleme.Text = "Hesaplanıyor...";
                txtAiSonuc.Text = "SKT'si yaklaşan/geçen ürünler taranıyor ve Gemini AI dinamik fire önleme indirimi hesaplıyor...";

                _aiServis.ApiAnahtariniKaydet(apiKey);
                string fiyatKolonu = FiyatKolonunuBul();

                string sql = $@"
                    SELECT UrunID, UrunAdi, {fiyatKolonu} AS MevcutFiyat, StokMiktari, SonKullanmaTarihi,
                           DATEDIFF(DAY, CAST(GETDATE() AS DATE), SonKullanmaTarihi) AS KalanGun
                    FROM dbo.Urunler
                    WHERE SonKullanmaTarihi IS NOT NULL
                      AND StokMiktari > 0
                      AND SonKullanmaTarihi <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
                    ORDER BY SonKullanmaTarihi ASC";

                DataTable dtSkt = _db.ExecuteQuery(sql);
                if (dtSkt.Rows.Count == 0)
                {
                    txtAiSonuc.Text = "Önümüzdeki 30 gün içinde son kullanma tarihi dolacak stoklu ürün bulunmuyor. Fire riski yok.";
                    return;
                }

                StringBuilder urunMetni = new StringBuilder();
                Dictionary<int, DataRow> urunSozluk = new Dictionary<int, DataRow>();
                foreach (DataRow row in dtSkt.Rows)
                {
                    int id = Convert.ToInt32(row["UrunID"]);
                    urunSozluk[id] = row;
                    urunMetni.AppendLine($"{id}|{row["UrunAdi"]}|{Convert.ToDecimal(row["MevcutFiyat"]):F2}|{row["StokMiktari"]}|{row["KalanGun"]}");
                }

                List<SktIndirimOnerisi> oneriler = await Task.Run(() =>
                    _aiServis.SktIndirimOnerisiAl(apiKey, urunMetni.ToString()));

                if (oneriler.Count == 0)
                {
                    txtAiSonuc.Text = "Yapay zeka yanıtından uygulanabilir indirim önerisi çıkarılamadı. Lütfen tekrar deneyin.";
                    return;
                }

                StringBuilder rapor = new StringBuilder();
                rapor.AppendLine("=== SKT FİRE ÖNLEME & DİNAMİK İNDİRİM PLANI (GEMINI AI) ===");
                rapor.AppendLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}");
                rapor.AppendLine();

                List<Tuple<int, string, decimal, decimal, int>> uygulanacaklar = new List<Tuple<int, string, decimal, decimal, int>>();

                foreach (SktIndirimOnerisi oneri in oneriler)
                {
                    if (!urunSozluk.TryGetValue(oneri.UrunID, out DataRow row)) continue;

                    string ad = row["UrunAdi"].ToString();
                    decimal eskiFiyat = Convert.ToDecimal(row["MevcutFiyat"]);
                    int kalanGun = Convert.ToInt32(row["KalanGun"]);
                    int stok = Convert.ToInt32(row["StokMiktari"]);
                    DateTime skt = Convert.ToDateTime(row["SonKullanmaTarihi"]);

                    if (oneri.IndirimYuzdesi > 0 && kalanGun >= 0)
                    {
                        decimal yeniFiyat = Math.Round(eskiFiyat * (100 - oneri.IndirimYuzdesi) / 100m, 2);
                        uygulanacaklar.Add(Tuple.Create(oneri.UrunID, ad, eskiFiyat, yeniFiyat, oneri.IndirimYuzdesi));
                        rapor.AppendLine($"• {ad} (Stok: {stok} | SKT: {skt:dd.MM.yyyy}, {kalanGun} gün kaldı)");
                        rapor.AppendLine($"  Öneri: %{oneri.IndirimYuzdesi} İndirim → {eskiFiyat:N2} TL yerine {yeniFiyat:N2} TL");
                        rapor.AppendLine($"  Gerekçe: {oneri.Gerekce}");
                    }
                    else
                    {
                        rapor.AppendLine($"• [UYARI] {ad} (Stok: {stok} | SKT: {skt:dd.MM.yyyy})");
                        rapor.AppendLine($"  Aksiyon: İndirim uygulanmaz — {oneri.Gerekce}");
                    }
                    rapor.AppendLine();
                }

                txtAiSonuc.Text = rapor.ToString();

                if (uygulanacaklar.Count > 0)
                {
                    Dictionary<int, int> ozelOranlar = IndirimOranlariniDuzenleDialog(uygulanacaklar);
                    if (ozelOranlar != null)
                    {
                        int guncellenenSayi = 0;
                        foreach (var item in uygulanacaklar)
                        {
                            int oran = ozelOranlar.TryGetValue(item.Item1, out int o) ? o : item.Item5;
                            if (oran <= 0) continue;

                            decimal yeniFiyat = Math.Round(item.Item3 * (100 - oran) / 100m, 2);

                            string temizAd = item.Item2;
                            int etiketIdx = temizAd.IndexOf(" [▼", StringComparison.Ordinal);
                            if (etiketIdx > 0)
                                temizAd = temizAd.Substring(0, etiketIdx).Trim();

                            string etiketliAd = $"{temizAd} [▼ %{oran} İNDİRİM]";

                            _db.ExecuteNonQuery(
                                $"UPDATE dbo.Urunler SET {fiyatKolonu} = @yeniFiyat, UrunAdi = @yeniAd WHERE UrunID = @id",
                                new SqlParameter("@yeniFiyat", yeniFiyat),
                                new SqlParameter("@yeniAd", etiketliAd),
                                new SqlParameter("@id", item.Item1));
                            guncellenenSayi++;
                        }

                        txtAiSonuc.AppendText($"\r\n✓ ONAYLANDI: {guncellenenSayi} ürünün fiyatı ve indirim etiketi veritabanında güncellendi.");
                        MessageBox.Show($"{guncellenenSayi} ürünün fiyatı seçtiğiniz indirim oranlarına göre güncellendi!\n\nÜrünler ekranında görmek için 'Tümünü Göster'e basabilirsiniz.", "İndirim Uygulandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TumVerileriYenile();
                    }
                }
            }
            catch (Exception ex)
            {
                txtAiSonuc.Text = "SKT fire önleme analizi sırasında hata oluştu:\r\n" + ex.Message;
                MessageBox.Show(ex.Message, "AI Fire Önleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSktFireOnleme.Enabled = true;
                btnAiAnalizEt.Enabled = true;
                btnSktFireOnleme.Text = "SKT AI İndirim";
            }
        }

        private string MarketVeriOzetiHazirla()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Bugünkü Toplam Ciro: {lblKartCiroDeger.Text}");
            sb.AppendLine($"Toplam Satış Fişi Sayısı: {lblKartSatisDeger.Text}");
            sb.AppendLine($"Kritik Stoktaki Ürün Sayısı: {lblKartKritikDeger.Text}");
            sb.AppendLine($"SKT Yaklaşan / Geçen Ürün Sayısı: {lblKartSktDeger.Text}");
            sb.AppendLine();

            sb.AppendLine("[KRİTİK STOK VE SKT UYARI LİSTESİ]");
            if (dgvKritikStok.DataSource is DataTable dtKritik && dtKritik.Rows.Count > 0)
            {
                foreach (DataRow r in dtKritik.Rows)
                {
                    string sktBilgi = r["SKT"] != DBNull.Value
                        ? Convert.ToDateTime(r["SKT"]).ToString("dd.MM.yyyy")
                        : "Yok";
                    sb.AppendLine($"- {r["Ürün Adı"]} ({r["Kategori"]}) | Mevcut Stok: {r["Mevcut Stok"]} | Kritik Sınır: {r["Kritik Sınır"]} | SKT: {sktBilgi} | Durum: {r["Uyarı Durumu"]}");
                }
            }
            else
            {
                sb.AppendLine("- Kritik stok veya SKT uyarısı bulunan ürün yok.");
            }

            sb.AppendLine();
            sb.AppendLine("[EN ÇOK SATAN ÜRÜNLER]");
            if (dgvEnCokSatanlar.DataSource is DataTable dtCokSatan && dtCokSatan.Rows.Count > 0)
            {
                foreach (DataRow r in dtCokSatan.Rows)
                {
                    sb.AppendLine($"- {r["Ürün Adı"]} ({r["Kategori"]}) | Satış Adedi: {r["Toplam Satış Adedi"]} | Ciro: {r["Toplam Ciro (TL)"]} TL | Kalan Stok: {r["Kalan Stok"]}");
                }
            }
            else
            {
                sb.AppendLine("- Henüz satış kaydı bulunmuyor.");
            }

            return sb.ToString();
        }

        private async void BtnAiAnalizEt_Click(object sender, EventArgs e)
        {
            string apiKey = txtApiKey.Text.Trim();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                MessageBox.Show("Lütfen üst kutuya Gemini API anahtarınızı yapıştırın.", "API Anahtarı Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApiKey.Focus();
                return;
            }

            try
            {
                btnAiAnalizEt.Enabled = false;
                if (btnSktFireOnleme != null) btnSktFireOnleme.Enabled = false;
                btnAiAnalizEt.Text = "Analiz Ediliyor...";
                txtAiSonuc.Text = "Veritabanı kayıtları derleniyor ve Gemini 2.5 Flash modelinden stok/satış yorumu alınıyor, lütfen bekleyin...";

                _aiServis.ApiAnahtariniKaydet(apiKey);
                string veriOzeti = MarketVeriOzetiHazirla();

                string sonuc = await Task.Run(() => _aiServis.PazarVeStokAnaliziYap(apiKey, veriOzeti));
                txtAiSonuc.Text = sonuc;
            }
            catch (Exception ex)
            {
                txtAiSonuc.Text = "Analiz sırasında hata oluştu:\r\n" + ex.Message;
                MessageBox.Show(ex.Message, "Yapay Zeka Analiz Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAiAnalizEt.Enabled = true;
                if (btnSktFireOnleme != null) btnSktFireOnleme.Enabled = true;
                btnAiAnalizEt.Text = "Yapay Zeka ile Analiz Et";
            }
        }

        private void BtnAiRaporKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAiSonuc.Text))
                return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"AI_Stok_Satis_Analizi_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, txtAiSonuc.Text, Encoding.UTF8);
                    MessageBox.Show("Yapay zeka analiz raporu kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}