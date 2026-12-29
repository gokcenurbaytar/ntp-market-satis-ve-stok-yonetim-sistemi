using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace MarketSatisStokSistemi.Services
{
    public static class TemaYoneticisi
    {
        // Yeşil market yüzeyleri, kart görünümlü satırlar, işleve göre renkli tuşlar
        public static readonly Color AnaYesil = Color.FromArgb(20, 83, 45);          // Üst bar, yazı vurgusu
        public static readonly Color TabloBaslik = Color.FromArgb(22, 101, 52);      // Tablo başlığı
        public static readonly Color CanliYesil = Color.FromArgb(21, 128, 61);       // Ana işlem butonları
        public static readonly Color SeritAcik = Color.FromArgb(220, 238, 227);      // Filtre ve alt şerit
        public static readonly Color KenarGri = Color.FromArgb(74, 124, 96);
        public static readonly Color ArkaPlan = Color.FromArgb(232, 240, 235);
        public static readonly Color KartBeyaz = Color.White;
        public static readonly Color KoyuYazi = Color.FromArgb(30, 41, 59);
        public static readonly Color SatirAlternatif = Color.FromArgb(255, 255, 255);
        public static readonly Color SeciliSatirBg = Color.FromArgb(187, 237, 208);
        public static readonly Color SeciliSatirYazi = Color.FromArgb(6, 78, 59);
        public static readonly Color IzgaraCizgi = Color.FromArgb(229, 233, 231);

        public static readonly Color TuruncuVurgu = Color.FromArgb(194, 65, 12);      // Kampanya / uyarı
        public static readonly Color KirmiziTehlike = Color.FromArgb(220, 38, 38);   // Sil / çıkış / iptal
        public static readonly Color MaviBilgi = Color.FromArgb(15, 118, 110);       // Bilgi (yeşile yakın teal)

        public static readonly Color GuncelleMavi = Color.FromArgb(29, 78, 216);

        private static readonly Font BaslikFontu = new Font("Segoe UI", 10f, FontStyle.Bold);
        private const int SatirYuksekligi = 44;   // Boşluk dahil satır yüksekliği
        private const int SatirBoslugu = 6;       // Ürünler arasındaki boşluk
        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        public static void Uygula(Form form)
        {
            if (form == null) return;

            form.SuspendLayout();
            form.BackColor = ArkaPlan;
            form.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            KontrolleriStillendir(form.Controls);
            AltSeritHazirla(form);
            form.ResumeLayout(true);
            Dolgunlastir(form);
            form.Invalidate(true);

            // Uygula çağrıldıktan sonra eklenen kontroller de temayı alsın
            form.Shown -= SonGecis;
            form.Shown += SonGecis;
        }

        private static void SonGecis(object sender, EventArgs e)
        {
            KontrolleriStillendir(((Form)sender).Controls);
            Dolgunlastir((Form)sender);
            SatisPenceresiniGenislet((Form)sender);
        }

        private static void KontrolleriStillendir(Control.ControlCollection kontroller)
        {
            foreach (Control c in kontroller)
            {
                if (c is DataGridView dgv)
                {
                    GridStillendir(dgv);
                    continue;
                }
                if (c is Button btn)
                {
                    ButonStillendir(btn);
                    continue;
                }

                // Eski lacivert şeritleri (tonu ne olursa olsun) yeşil palete çevir
                if (KoyuMaviMi(c.BackColor))
                    SeritStillendir(c);
                else if (AcikMaviMi(c.BackColor))
                    c.BackColor = KartBeyaz;

                if (c is TextBox txt)
                {
                    txt.Font = new Font("Segoe UI", 10f);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox cmb)
                {
                    cmb.Font = new Font("Segoe UI", 10f);
                    cmb.FlatStyle = FlatStyle.Standard;   // Kenarlığı görünür tutar
                }
                else if (c is NumericUpDown nud)
                {
                    nud.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                }
                else if (c is GroupBox grp)
                {
                    grp.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                    grp.ForeColor = KoyuYazi;
                }
                else if (c is TabControl tab)
                {
                    tab.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                }

                if (c.HasChildren)
                    KontrolleriStillendir(c.Controls);
            }
        }

        private static bool KoyuMaviMi(Color r)
        {
            return r.A == 255 && r.R < 90 && r.G < 110 && r.B > r.R + 20 && r.B >= r.G;
        }

        private static bool AcikMaviMi(Color r)
        {
            return r.A == 255 && r.R > 220 && r.B - r.R >= 6 && r.B >= r.G;
        }

        // Giriş alanı içeren şerit açık yeşil, içermeyen (kullanıcı çubuğu) koyu yeşil olur
        private static void SeritStillendir(Control serit)
        {
            bool filtreSeridi = GirdiIcerir(serit);
            serit.BackColor = filtreSeridi ? SeritAcik : AnaYesil;
            YaziRengiAyarla(serit, filtreSeridi ? KoyuYazi : Color.White);

            if (filtreSeridi) return;

            // Üst çubuğu diğer şeritlerle aynı kenar boşluğuna hizala
            foreach (Control c in serit.Controls)
            {
                if (c is Label && c.Left < 20)
                    c.Left = 13;
                else if (c is FlowLayoutPanel akis && akis.Dock == DockStyle.Right)
                    akis.Padding = new Padding(0, 5, 16, 5);
            }
        }

        private static bool GirdiIcerir(Control kap)
        {
            foreach (Control c in kap.Controls)
            {
                if (c is TextBox || c is ComboBox || c is NumericUpDown || c is DateTimePicker)
                    return true;
                if (GirdiIcerir(c))
                    return true;
            }
            return false;
        }

        private static void YaziRengiAyarla(Control kap, Color renk)
        {
            foreach (Control c in kap.Controls)
            {
                if (c is Label || c is CheckBox || c is RadioButton)
                {
                    c.ForeColor = renk;
                    c.BackColor = Color.Transparent;
                }
                else if (c is Panel)
                {
                    YaziRengiAyarla(c, renk);
                }
            }
        }

        // Ana ürün ekranının alt işlem çubuğu (butonlar panelde de formda da olsa çalışır)
        private static void AltSeritHazirla(Form form)
        {
            Control ekle = KontrolBul(form, "btnEkle");
            if (ekle == null || KontrolBul(form, "btnSatisEkrani") == null) return;

            foreach (string ad in new[] { "btnEkle", "btnGuncelle", "btnSil" })
                Buyut(form, ad, 36);

            Control kap = ekle.Parent;
            bool formUzerinde = kap == form;

            if (formUzerinde)
            {
                form.Paint -= AltSeritCiz;
                form.Paint += AltSeritCiz;
                form.Resize -= YenidenCiz;
                form.Resize += YenidenCiz;
            }
            else
            {
                kap.BackColor = SeritAcik;
            }

            foreach (Control c in kap.Controls)
            {
                if (c is Label && (!formUzerinde || c.Top >= ekle.Top - 12))
                {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = KoyuYazi;
                    c.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                }
            }
        }

        private static Control KontrolBul(Form form, string ad)
        {
            Control[] bulunan = form.Controls.Find(ad, true);
            return bulunan.Length > 0 ? bulunan[0] : null;
        }

        private static void AltSeritCiz(object sender, PaintEventArgs e)
        {
            Form form = (Form)sender;
            Control ekle = KontrolBul(form, "btnEkle");
            if (ekle == null) return;

            int ust = ekle.Top - 12;
            using (SolidBrush firca = new SolidBrush(SeritAcik))
            {
                e.Graphics.FillRectangle(firca, 0, ust, form.ClientSize.Width, form.ClientSize.Height - ust);
            }
        }

        private static void YenidenCiz(object sender, EventArgs e)
        {
            ((Form)sender).Invalidate(true);
        }

        public static void GridStillendir(DataGridView dgv)
        {
            dgv.DataBindingComplete -= VeriBaglandi;
            dgv.DataBindingComplete += VeriBaglandi;

            dgv.BackgroundColor = ArkaPlan;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv.RowPostPaint -= BoslukCiz;
            dgv.RowPostPaint += BoslukCiz;
            dgv.GridColor = IzgaraCizgi;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;

            DataGridViewCellStyle baslik = dgv.ColumnHeadersDefaultCellStyle;
            baslik.BackColor = TabloBaslik;
            baslik.ForeColor = Color.White;
            baslik.SelectionBackColor = TabloBaslik;   // Mavi kalan "UrunID" başlığını düzeltir
            baslik.SelectionForeColor = Color.White;
            baslik.Font = BaslikFontu;
            baslik.WrapMode = DataGridViewTriState.False;
            baslik.Padding = new Padding(8, 0, 8, 0);

            // Satır yüksekliği hem yeni hem de önceden yüklenmiş satırlara uygulanır
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowTemplate.Height = SatirYuksekligi;
            foreach (DataGridViewRow satir in dgv.Rows)
                satir.Height = SatirYuksekligi;

            // Satır/hücre bazlı kritik stok ve SKT renkleri bu varsayılanları ezmeye devam eder
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgv.DefaultCellStyle.ForeColor = KoyuYazi;
            dgv.DefaultCellStyle.BackColor = KartBeyaz;
            dgv.DefaultCellStyle.SelectionBackColor = SeciliSatirBg;
            dgv.DefaultCellStyle.SelectionForeColor = SeciliSatirYazi;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, SatirBoslugu);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = SatirAlternatif;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = KoyuYazi;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = SeciliSatirBg;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = SeciliSatirYazi;

            SutunlariAyarla(dgv);
        }

        // Her satırın altını zemin rengiyle boyayarak satırları birbirinden ayırır
        private static void BoslukCiz(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            using (SolidBrush firca = new SolidBrush(dgv.BackgroundColor))
            {
                e.Graphics.FillRectangle(firca, e.RowBounds.Left, e.RowBounds.Bottom - SatirBoslugu,
                    e.RowBounds.Width, SatirBoslugu);
            }
        }

        private static void VeriBaglandi(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            SutunlariAyarla((DataGridView)sender);
        }

        // Ürün adına geniş yer aç, sayıları hizala
        private static void SutunlariAyarla(DataGridView dgv)
        {
            foreach (DataGridViewColumn sutun in dgv.Columns)
            {
                switch (Sadelestir(sutun.HeaderText))
                {
                    case "urunid": sutun.HeaderText = "Ürün No"; break;
                    case "urunadi": sutun.HeaderText = "Ürün Adı"; break;
                    case "sinif": sutun.HeaderText = "Sınıf"; break;
                    case "birimfiyat": sutun.HeaderText = "Birim Fiyat"; break;
                    case "kdvorani": sutun.HeaderText = "KDV %"; break;
                    case "kdvtutari": sutun.HeaderText = "KDV Tutarı"; break;
                    case "satirtoplam": sutun.HeaderText = "Toplam"; break;
                }
                string ad = Sadelestir(sutun.HeaderText);
                float agirlik = 100;
                DataGridViewContentAlignment hiza = DataGridViewContentAlignment.MiddleLeft;

                if (ad == "urunid" || ad == "ürünno")
                {
                    agirlik = 50;
                    sutun.MinimumWidth = 70;
                }
                else if (ad == "barkod")
                    sutun.MinimumWidth = 135;
                else if (ad == "urunadi" || ad == "ürünadi")
                    agirlik = 230;
                else if (ad.StartsWith("fiyat") || ad == "birimfiyat" || ad == "toplam" || ad == "kdvtutari")
                    hiza = DataGridViewContentAlignment.MiddleRight;
                else if (ad == "stok" || ad == "kritikstok" || ad == "adet" || ad.StartsWith("kdv") || ad.StartsWith("garanti"))
                {
                    agirlik = 75;
                    hiza = DataGridViewContentAlignment.MiddleCenter;
                }

                else if (ad == "adsoyad")
                {
                    agirlik = 180;
                    sutun.MinimumWidth = 170;   // "Depo Sorumlusu" kesilmesin
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                else if (ad == "kullaniciadi")
                    agirlik = 95;
                else if (ad == "rol")
                    agirlik = 85;
                else if (ad == "durum")
                    agirlik = 70;
                else if (ad == "cihaz")
                    agirlik = 60;

                // Hiçbir sütun kendi başlığından daha dar olamaz
                int baslikGenisligi = TextRenderer.MeasureText(sutun.HeaderText ?? "", BaslikFontu).Width + 18;
                sutun.MinimumWidth = Math.Max(sutun.MinimumWidth, baslikGenisligi);

                sutun.FillWeight = agirlik;
                sutun.DefaultCellStyle.Alignment = hiza;
                sutun.HeaderCell.Style.Alignment = hiza;
            }
        }

        private static void Dolgunlastir(Form form)
        {
            KullaniciCubugunuBuyut(form);
            YonetimButonunuTasi(form);
            FiltreSeridiniBuyut(form);
        }

        private static void KullaniciCubugunuBuyut(Form form)
        {
            foreach (Control bar in form.Controls)
            {
                if (!(bar is Panel) || bar.Dock != DockStyle.Top) continue;

                foreach (Control c in bar.Controls)
                {
                    if (!(c is FlowLayoutPanel akis) || akis.Dock != DockStyle.Right) continue;

                    akis.Padding = new Padding(0, Math.Max(0, (bar.Height - 34) / 2), 16, 0);
                    foreach (Control buton in akis.Controls)
                    {
                        buton.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                        buton.MinimumSize = new Size(buton.Text.Length > 12 ? 170 : 115, 34);
                    }

                    foreach (Control yazi in bar.Controls)
                    {
                        if (!(yazi is Label)) continue;
                        yazi.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
                        yazi.Location = new Point(13, (bar.Height - yazi.PreferredSize.Height) / 2);
                    }
                }
            }
        }

        // "Kullanıcı Yönetimi" butonunu üst çubuktan alt şeridin sağına taşır (tıklama olayı korunur)
        private static void YonetimButonunuTasi(Form form)
        {
            Control ekle = KontrolBul(form, "btnEkle");
            if (ekle == null) return;

            Control buton = null;
            foreach (Control bar in form.Controls)
            {
                if (!(bar is Panel) || bar.Dock != DockStyle.Top) continue;

                foreach (Control akis in bar.Controls)
                {
                    if (!(akis is FlowLayoutPanel) || akis.Dock != DockStyle.Right) continue;

                    foreach (Control c in akis.Controls)
                    {
                        if (c.Text == "Kullanıcı Yönetimi")
                            buton = c;
                    }
                }
            }
            if (buton == null) return;   // Yönetici değilse bu buton hiç oluşturulmaz

            Control kap = ekle.Parent;
            buton.Parent = kap;
            buton.Size = new Size(180, ekle.Height);
            buton.Location = new Point(kap.ClientSize.Width - buton.Width - 16, ekle.Top);
            buton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buton.BringToFront();
        }

        // Arama şeridindeki kontrolleri büyütüp çakışmadan yeniden dizer
        private static void FiltreSeridiniBuyut(Form form)
        {
            Control satis = KontrolBul(form, "btnSatisEkrani");
            if (satis == null || satis.Parent == form) return;

            // Pencere, arama şeridindeki butonların çakışacağı kadar daralamasın
            Rectangle ekran = Screen.FromControl(form).WorkingArea;
            form.MinimumSize = new Size(Math.Min(1240, ekran.Width), Math.Min(600, ekran.Height));

            Control serit = satis.Parent;
            Control rapor = KontrolBul(form, "btnRaporlar");

            List<Control> solGrup = new List<Control>();
            foreach (Control c in serit.Controls)
            {
                if (c != satis && c != rapor && (c is Label || c is TextBox || c is ComboBox || c is Button))
                    solGrup.Add(c);
            }
            solGrup.Sort((a, b) => a.Left.CompareTo(b.Left));

            int x = 16;
            foreach (Control c in solGrup)
            {
                bool girdi = c is TextBox || c is ComboBox;
                c.Font = new Font("Segoe UI", 10.5f, girdi ? FontStyle.Regular : FontStyle.Bold);

                if (c is Label etiket)
                    etiket.AutoSize = true;
                else if (c is TextBox)
                    c.Width = 200;
                else if (c is ComboBox)
                    c.Width = 175;
                else
                    c.Size = new Size(c.Text.Length > 6 ? 135 : 85, 34);

                int yukseklik = c is Label ? c.PreferredSize.Height : c.Height;
                c.Location = new Point(x, (serit.Height - yukseklik) / 2);
                x += c is Label ? c.PreferredSize.Width + 6 : c.Width + 12;
            }

            int sag = serit.ClientSize.Width - 16;
            foreach (Control buton in new[] { satis, rapor })
            {
                if (buton == null || buton.Parent != serit) continue;

                buton.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                buton.Size = new Size(buton == satis ? 180 : 200, 36);
                buton.Location = new Point(sag - buton.Width, (serit.Height - buton.Height) / 2);
                buton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                sag -= buton.Width + 12;
            }
        }

        private static string Sadelestir(string metin)
        {
            return (metin ?? "").ToLower(Tr).Replace('ı', 'i').Replace(" ", "");
        }

        // Satış ekranında 8 sütun rahat sığsın diye pencereyi genişletir
        private static void SatisPenceresiniGenislet(Form form)
        {
            if (form.WindowState != FormWindowState.Normal || !SatisTablosuVar(form)) return;

            Rectangle alan = Screen.FromControl(form).WorkingArea;
            int genislik = Math.Min(1360, alan.Width);
            if (form.Width >= genislik) return;

            form.Width = genislik;
            form.Left = alan.Left + (alan.Width - genislik) / 2;
        }

        private static bool SatisTablosuVar(Control kap)
        {
            foreach (Control c in kap.Controls)
            {
                if (c is DataGridView dgv)
                {
                    foreach (DataGridViewColumn sutun in dgv.Columns)
                    {
                        if (sutun.Name == "SatirToplam" || sutun.DataPropertyName == "SatirToplam")
                            return true;
                    }
                }
                if (SatisTablosuVar(c))
                    return true;
            }
            return false;
        }

        // Ana ekran tuşlarını dokunmatik kasa boyutuna büyütür (tekrar çağrılsa da kaymaz)
        private static void Buyut(Form form, string ad, int yukseklik)
        {
            Control c = KontrolBul(form, ad);
            if (c == null || c.Height >= yukseklik) return;

            c.Top -= (yukseklik - c.Height) / 2;
            c.Height = yukseklik;
        }

        private static void ButonStillendir(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;

            // RBAC ile kilitlenmiş butonun gri rengine dokunma
            if (!btn.Enabled)
            {
                btn.FlatAppearance.BorderSize = 0;
                return;
            }

            string metin = " " + (btn.Text ?? "").ToLower(Tr) + " ";
            Color zemin = KartBeyaz;    // Varsayılan: ikincil buton
            Color yazi = Color.White;
            int kenar = 0;

            if (Icerir(metin, " sil ", "iptal", "çıkış", "kaldır", "çıkar"))
                zemin = KirmiziTehlike;
            else if (Icerir(metin, "ekle", "kaydet", "tamamla", "giriş"))
                zemin = CanliYesil;
            else if (Icerir(metin, "güncelle", "düzenle"))
                zemin = GuncelleMavi;
            else if (Icerir(metin, "satış"))
                zemin = TuruncuVurgu;
            else if (Icerir(metin, "rapor"))
                zemin = MaviBilgi;
            else if (Icerir(metin, "kullanıcı yönetimi"))
            {
                zemin = GuncelleMavi;
            }
            else if (Icerir(metin, "kamera"))
                zemin = MaviBilgi;
            else if (Icerir(metin, "barkod", "aktif", "şifre"))
                zemin = GuncelleMavi;
            else if (Icerir(metin, "uygula"))
                zemin = AnaYesil;
            else if (Icerir(metin, "%"))
                zemin = TuruncuVurgu;
            else if (metin == " ara ")
                zemin = AnaYesil;
            else
            {
                yazi = Icerir(metin, "temizle") ? KirmiziTehlike : AnaYesil;
                kenar = 1;
            }

            btn.UseVisualStyleBackColor = false;
            btn.BackColor = zemin;
            btn.ForeColor = yazi;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = kenar;
            btn.FlatAppearance.BorderColor = KenarGri;
            btn.FlatAppearance.MouseOverBackColor = Koyulastir(zemin, 0.92);
            btn.FlatAppearance.MouseDownBackColor = Koyulastir(zemin, 0.84);
        }

        private static bool Icerir(string metin, params string[] anahtarlar)
        {
            foreach (string anahtar in anahtarlar)
            {
                if (metin.Contains(anahtar))
                    return true;
            }
            return false;
        }

        private static Color Koyulastir(Color r, double oran)
        {
            return Color.FromArgb((int)(r.R * oran), (int)(r.G * oran), (int)(r.B * oran));
        }
    }
}