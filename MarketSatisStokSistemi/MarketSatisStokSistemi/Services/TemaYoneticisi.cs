using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace MarketSatisStokSistemi.Services
{
    public static class TemaYoneticisi
    {
        // Antrasit sol menü, soluk slate üst/alt barlar, yumuşak koyu-slate aksiyon butonları ve hafif turuncu vurgu
        public static readonly Color AnaYesil = Color.FromArgb(37, 43, 51);            // Koyu antrasit başlık / menü
        public static readonly Color TabBarRenk = Color.FromArgb(37, 43, 51);          // Sol menü zemini
        public static readonly Color FiltreSeritRenk = Color.FromArgb(104, 113, 126);  // Üst filtre şeridi (#68717E)
        public static readonly Color AltBarRenk = Color.FromArgb(104, 113, 126);      // Alt işlem barı (#68717E)
        public static readonly Color SeritYazi = Color.FromArgb(248, 250, 252);       // Şerit metin rengi
        public static readonly Color KolonVurguZemin = Color.FromArgb(244, 246, 248);  // Ürün No / Barkod hafif zemin

        public static readonly Color TabloBaslik = Color.FromArgb(224, 229, 235);       // Tablo başlığı
        public static readonly Color CanliYesil = Color.FromArgb(72, 81, 94);        // Soluk-koyu slate buton (#48515E)
        public static readonly Color SeritAcik = Color.FromArgb(255, 255, 255);       // Açık şerit
        public static readonly Color KenarGri = Color.FromArgb(148, 163, 184);
        public static readonly Color ArkaPlan = Color.FromArgb(236, 239, 241);
        public static readonly Color KartBeyaz = Color.White;
        public static readonly Color KoyuYazi = Color.FromArgb(20, 26, 33);
        public static readonly Color SatirAlternatif = Color.FromArgb(255, 255, 255);
        public static readonly Color SeciliSatirBg = Color.FromArgb(255, 234, 213);
        public static readonly Color SeciliSatirYazi = Color.FromArgb(124, 45, 18);
        public static readonly Color IzgaraCizgi = Color.FromArgb(88, 96, 108);

        public static readonly Color TuruncuVurgu = Color.FromArgb(234, 88, 12);       // Kampanya / uyarı / kaydet
        public static readonly Color KirmiziTehlike = Color.FromArgb(220, 38, 38);    // Sil / çıkış / iptal
        public static readonly Color MaviBilgi = Color.FromArgb(29, 78, 216);        // Biyometrik / kayıt aksiyonu
        public static readonly Color GuncelleMavi = Color.FromArgb(29, 78, 216);

        private static readonly Font NormalFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        private static readonly Font GirdiFont = new Font("Segoe UI", 10f, FontStyle.Regular);
        private static readonly Font KalinGirdiFont = new Font("Segoe UI", 10f, FontStyle.Bold);
        private static readonly Font BaslikFontu = new Font("Segoe UI", 10f, FontStyle.Bold);
        private static readonly Font TabloKalinFont = new Font("Segoe UI", 10f, FontStyle.Bold);
        private static readonly Font ButonFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        private static readonly Font MenuButonFont = new Font("Segoe UI", 10f, FontStyle.Bold);

        private const int SatirYuksekligi = 44;   // Boşluk dahil satır yüksekliği
        private const int SatirBoslugu = 6;       // Ürünler arasındaki boşluk
        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        public static void Uygula(Form form)
        {
            if (form == null) return;

            form.SuspendLayout();
            form.BackColor = ArkaPlan;
            form.Font = NormalFont;
            KontrolleriStillendir(form.Controls);
            form.ResumeLayout(true);
            AnaEkranDuzeni(form);
            form.Invalidate(true);

            form.Shown -= SonGecis;
            form.Shown += SonGecis;
        }

        private static void SonGecis(object sender, EventArgs e)
        {
            Form form = (Form)sender;
            KontrolleriStillendir(form.Controls);
            AnaEkranDuzeni(form);
            SatisPenceresiniGenislet(form);
            UrunFormunuDuzenle(form);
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

                if (KoyuMaviMi(c.BackColor))
                    SeritStillendir(c);
                else if (AcikMaviMi(c.BackColor))
                    c.BackColor = KartBeyaz;

                if (c is TextBox txt)
                {
                    txt.Font = GirdiFont;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox cmb)
                {
                    cmb.Font = GirdiFont;
                    cmb.FlatStyle = FlatStyle.Standard;
                }
                else if (c is NumericUpDown nud)
                {
                    nud.Font = KalinGirdiFont;
                }
                else if (c is GroupBox grp)
                {
                    grp.Font = BaslikFontu;
                    grp.ForeColor = KoyuYazi;
                }
                else if (c is TabControl tab)
                {
                    tab.Font = BaslikFontu;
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

        private static void SeritStillendir(Control serit)
        {
            bool filtreSeridi = GirdiIcerir(serit);
            serit.BackColor = filtreSeridi ? FiltreSeritRenk : AnaYesil;
            YaziRengiAyarla(serit, filtreSeridi ? SeritYazi : Color.White);

            if (filtreSeridi) return;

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

        private static Control KontrolBul(Form form, string ad)
        {
            Control[] bulunan = form.Controls.Find(ad, true);
            return bulunan.Length > 0 ? bulunan[0] : null;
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
            dgv.GridColor = Color.FromArgb(220, 226, 232);
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;

            DataGridViewCellStyle baslik = dgv.ColumnHeadersDefaultCellStyle;
            baslik.BackColor = TabloBaslik;
            baslik.ForeColor = KoyuYazi;
            baslik.SelectionBackColor = TabloBaslik;
            baslik.SelectionForeColor = KoyuYazi;
            baslik.Font = BaslikFontu;
            baslik.WrapMode = DataGridViewTriState.False;
            baslik.Padding = new Padding(8, 0, 8, 0);

            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.RowTemplate.Height = SatirYuksekligi;
            foreach (DataGridViewRow satir in dgv.Rows)
                satir.Height = SatirYuksekligi;

            dgv.DefaultCellStyle.Font = GirdiFont;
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

        private static void BoslukCiz(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            using (SolidBrush firca = new SolidBrush(dgv.BackgroundColor))
            {
                e.Graphics.FillRectangle(
                    firca,
                    e.RowBounds.Left,
                    e.RowBounds.Bottom - SatirBoslugu,
                    e.RowBounds.Width,
                    SatirBoslugu);
            }
        }

        private static void VeriBaglandi(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            SutunlariAyarla((DataGridView)sender);
        }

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
                bool idVeyaBarkod = ad == "urunid" || ad == "ürünno" || ad == "barkod";

                if (ad == "urunid" || ad == "ürünno")
                {
                    agirlik = 55;
                    sutun.MinimumWidth = 76;
                }
                else if (ad == "barkod")
                {
                    sutun.MinimumWidth = 140;
                }
                else if (ad == "urunadi" || ad == "ürünadi")
                {
                    agirlik = 230;
                }
                else if (ad.StartsWith("fiyat") || ad == "birimfiyat" || ad == "toplam" || ad == "kdvtutari")
                {
                    hiza = DataGridViewContentAlignment.MiddleRight;
                }
                else if (ad == "stok" || ad == "kritikstok" || ad == "adet" || ad.StartsWith("kdv") || ad.StartsWith("garanti"))
                {
                    agirlik = 78;
                    hiza = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (ad == "adsoyad")
                {
                    agirlik = 180;
                    sutun.MinimumWidth = 170;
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

                int baslikGenisligi = TextRenderer.MeasureText(sutun.HeaderText ?? "", BaslikFontu).Width + 20;
                sutun.MinimumWidth = Math.Max(sutun.MinimumWidth, baslikGenisligi);

                sutun.FillWeight = agirlik;
                bool vurgulu = ad == "urunadi" || ad == "ürünadi" || ad == "adsoyad" || ad.StartsWith("fiyat") || ad == "toplam";
                sutun.DefaultCellStyle.Font = vurgulu ? TabloKalinFont : GirdiFont;
                sutun.DefaultCellStyle.Alignment = hiza;
                sutun.HeaderCell.Style.Alignment = hiza;

                if (idVeyaBarkod)
                {
                    sutun.DefaultCellStyle.BackColor = KolonVurguZemin;
                    sutun.DefaultCellStyle.SelectionBackColor = SeciliSatirBg;
                    sutun.DefaultCellStyle.SelectionForeColor = SeciliSatirYazi;
                }
            }
        }

        private static string Sadelestir(string metin)
        {
            return (metin ?? "").ToLower(Tr).Replace('ı', 'i').Replace(" ", "");
        }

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

        private static void AnaEkranDuzeni(Form form)
        {
            Control satis = KontrolBul(form, "btnSatisEkrani");
            Control ekle = KontrolBul(form, "btnEkle");
            if (satis == null || ekle == null) return;

            if (!form.Controls.ContainsKey("pnlMenu"))
                AnaEkraniKur(form, satis, ekle);

            MenuyuBoya(form);
            SeritMetinleriniGuncelle(form);
        }

        private static void AnaEkraniKur(Form form, Control satis, Control ekle)
        {
            Control grid = Ilk(form, c => c is DataGridView);
            Control serit = satis.Parent;
            if (grid == null || serit == form) return;

            Rectangle ekran = Screen.FromControl(form).WorkingArea;
            form.MinimumSize = new Size(Math.Min(1240, ekran.Width), Math.Min(650, ekran.Height));

            Control rapor = KontrolBul(form, "btnRaporlar");
            Control guncelle = KontrolBul(form, "btnGuncelle");
            Control silButonu = KontrolBul(form, "btnSil");
            Control cikis = Ilk(form, c => c is Button && c.Text == "Çıkış Yap");
            Control yonetim = Ilk(form, c => c is Button && c.Text == "Kullanıcı Yönetimi");
            Control aktif = Ilk(form, c => c is Label && c.Text.StartsWith("Aktif Kullanıcı"));
            Control toplam = Ilk(form, c => c is Label && c.Text.StartsWith("Toplam Listelenen"));
            Control eskiUst = aktif == null ? null : EnUst(form, aktif);
            Control eskiAlt = EnUst(form, ekle);
            Control govde = EnUst(form, grid);

            form.SuspendLayout();
            Panel menu = new Panel
            {
                Name = "pnlMenu",
                Width = 200,
                Height = form.ClientSize.Height,
                BackColor = TabBarRenk
            };
            Panel alt = new Panel
            {
                Name = "pnlAlt",
                Height = 64,
                Width = form.ClientSize.Width,
                BackColor = AltBarRenk
            };
            alt.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = IzgaraCizgi
            });
            int h = menu.Height;

            menu.Controls.Add(new Label
            {
                Text = "Market",
                AutoSize = true,
                Location = new Point(16, 18),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold)
            });
            menu.Controls.Add(new Label
            {
                Text = "Satış ve stok sistemi",
                AutoSize = true,
                Location = new Point(18, 52),
                ForeColor = KenarGri,
                BackColor = Color.Transparent
            });
            Yerlestir(satis, menu, 12, 92, 176, 46);
            menu.Controls.Add(new Label
            {
                Text = "   Ürünler",
                Bounds = new Rectangle(12, 152, 176, 40),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(62, 70, 81),
                Font = MenuButonFont
            });
            Yerlestir(rapor, menu, 12, 196, 176, 40);
            Yerlestir(yonetim, menu, 12, 240, 176, 40);

            if (aktif != null)
            {
                string kisi = aktif.Text.Split('|')[0].Replace("Aktif Kullanıcı:", "").Trim().Replace(" (", "\n(");
                Label bilgi = new Label
                {
                    Text = kisi,
                    Bounds = new Rectangle(14, h - 112, 180, 48),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Left
                };
                menu.Controls.Add(bilgi);
            }
            Yerlestir(cikis, menu, 12, h - 54, 176, 40);
            if (cikis != null) cikis.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Üst bar: arama/barkod + Yeni Ürün Ekle şeridi
            serit.Parent = form;
            serit.Height = 66;
            serit.BackColor = FiltreSeritRenk;
            serit.Controls.Add(new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = IzgaraCizgi
            });
            List<Control> filtreler = new List<Control>();
            foreach (Control c in serit.Controls)
            {
                if (c != ekle && (c is Label || c is TextBox || c is ComboBox || c is Button))
                    filtreler.Add(c);
            }
            filtreler.Sort((x1, x2) => x1.Left.CompareTo(x2.Left));
            int x = 16;
            foreach (Control c in filtreler)
            {
                c.Font = GirdiFont;
                if (c is Label etiket)
                {
                    etiket.AutoSize = true;
                    etiket.BackColor = Color.Transparent;
                    etiket.ForeColor = SeritYazi;
                }
                else if (c is TextBox)
                {
                    c.Width = 200;
                }
                else if (c is ComboBox)
                {
                    c.Width = 170;
                }
                else
                {
                    c.Size = new Size(c.Text.Length > 6 ? 135 : 80, 34);
                    if (c is Button btn)
                        btn.FlatAppearance.BorderColor = Color.FromArgb(132, 142, 156);
                }

                int yukseklik = c is Label ? c.PreferredSize.Height : c.Height;
                c.Location = new Point(x, (serit.Height - yukseklik) / 2);
                x += c is Label ? c.PreferredSize.Width + 6 : c.Width + 12;
            }
            Yerlestir(ekle, serit, serit.Width - 176, 15, 160, 36);
            ekle.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Alt bar: seçili ürün işlemleri ve toplam
            Yerlestir(guncelle, alt, 16, 14, 180, 36);
            Yerlestir(silButonu, alt, 208, 14, 160, 36);
            if (toplam != null)
            {
                toplam.Parent = alt;
                toplam.Location = new Point(388, 22);
                toplam.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                toplam.BackColor = Color.Transparent;
                toplam.ForeColor = SeritYazi;
                toplam.Font = KalinGirdiFont;
            }

            if (eskiUst != null) eskiUst.Visible = false;
            if (eskiAlt != serit && eskiAlt != govde && eskiAlt != ekle) eskiAlt.Visible = false;

            form.Controls.Add(alt);
            form.Controls.Add(menu);
            govde.Dock = DockStyle.Fill;
            serit.Dock = DockStyle.Top;
            alt.Dock = DockStyle.Bottom;
            menu.Dock = DockStyle.Left;
            form.Controls.SetChildIndex(govde, 0);
            form.Controls.SetChildIndex(serit, 1);
            form.Controls.SetChildIndex(alt, 2);
            form.Controls.SetChildIndex(menu, 3);
            form.ResumeLayout(true);
        }

        private static void SeritMetinleriniGuncelle(Form form)
        {
            Control[] alt = form.Controls.Find("pnlAlt", false);
            if (alt.Length > 0)
            {
                alt[0].BackColor = AltBarRenk;
                Control toplam = Ilk(alt[0], c => c is Label && c.Text.StartsWith("Toplam Listelenen"));
                if (toplam != null)
                {
                    toplam.BackColor = Color.Transparent;
                    toplam.ForeColor = SeritYazi;
                }
            }
        }

        private static void MenuyuBoya(Form form)
        {
            Control[] menu = form.Controls.Find("pnlMenu", false);
            if (menu.Length == 0) return;

            foreach (Control c in menu[0].Controls)
            {
                if (!(c is Button b)) continue;

                b.Font = MenuButonFont;
                if (!b.Enabled) continue;

                b.FlatAppearance.BorderSize = 0;
                if (b.Name == "btnSatisEkrani" || b.Text == "Çıkış Yap") continue;

                b.BackColor = TabBarRenk;
                b.ForeColor = Color.FromArgb(209, 213, 219);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 70, 81);
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(75, 85, 99);
            }
        }

        private static void Yerlestir(Control c, Control hedef, int x, int y, int genislik, int yukseklik)
        {
            if (c == null) return;

            c.Parent = hedef;
            c.Dock = DockStyle.None;
            c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            c.Margin = Padding.Empty;
            c.MinimumSize = Size.Empty;
            c.Bounds = new Rectangle(x, y, genislik, yukseklik);
        }

        private static Control Ilk(Control kap, Predicate<Control> kosul)
        {
            foreach (Control c in kap.Controls)
            {
                if (kosul(c)) return c;
                Control alt = Ilk(c, kosul);
                if (alt != null) return alt;
            }
            return null;
        }

        private static Control EnUst(Form form, Control c)
        {
            while (c.Parent != null && c.Parent != form)
                c = c.Parent;
            return c;
        }

        private static void UrunFormunuDuzenle(Form form)
        {
            if (form.GetType().Name != "FrmUrunForm" || Ilk(form, c => c.Name == "pnlBaslik") != null) return;

            Control kaydet = Ilk(form, c => c is Button && (c.Text.Contains("Kaydet") || c.Text.Contains("Güncelle")));
            Control iptal = Ilk(form, c => c is Button && c.Text.Contains("İptal"));
            if (kaydet == null) return;

            Control kap = kaydet.Parent;
            List<Control> etiketler = new List<Control>();
            List<Control> girdiler = new List<Control>();
            foreach (Control c in kap.Controls)
            {
                if (c is Label) etiketler.Add(c);
                else if (c is TextBox || c is ComboBox || c is NumericUpDown || c is DateTimePicker) girdiler.Add(c);
            }
            girdiler.Sort((a, b) => a.Top.CompareTo(b.Top));

            const int genislik = 480, kenar = 24, yarim = 208, ustBosluk = 92, satirAraligi = 62;
            List<Tuple<Control, Control, int, int>> alanlar = new List<Tuple<Control, Control, int, int>>();
            int ekSatir = 5, sonSatir = 0;

            foreach (Control girdi in girdiler)
            {
                Control etiket = null;
                int enYakin = 20;
                foreach (Control e in etiketler)
                {
                    int fark = Math.Abs((e.Top + e.Height / 2) - (girdi.Top + girdi.Height / 2));
                    if (e.Left < girdi.Left && fark < enYakin) { etiket = e; enYakin = fark; }
                }

                string ad = etiket == null ? "" : etiket.Text.ToLower(Tr);
                int satir, sutun;
                if (ad.Contains("barkod")) { satir = 0; sutun = 0; }
                else if (ad.Contains("kategori")) { satir = 0; sutun = 1; }
                else if (ad.Contains("ürün adı")) { satir = 1; sutun = -1; }
                else if (ad.Contains("fiyat")) { satir = 2; sutun = 0; }
                else if (ad.Contains("kdv")) { satir = 2; sutun = 1; }
                else if (ad.Contains("kritik")) { satir = 3; sutun = 1; }
                else if (ad.Contains("stok")) { satir = 3; sutun = 0; }
                else if (ad.Contains("kullanma") || ad.Contains("skt")) { satir = 4; sutun = 0; }
                else if (ad.Contains("garanti")) { satir = 4; sutun = 1; }
                else { satir = ekSatir++; sutun = -1; }

                alanlar.Add(Tuple.Create(etiket, girdi, satir, sutun));
                sonSatir = Math.Max(sonSatir, satir);
            }

            int altY = ustBosluk + (sonSatir + 1) * satirAraligi + 6;
            form.SuspendLayout();
            form.AutoScroll = false;
            form.ClientSize = new Size(genislik, altY + 68);
            if (kap != form) kap.Dock = DockStyle.Fill;
            kap.BackColor = KartBeyaz;

            foreach (var alan in alanlar)
            {
                int x = alan.Item4 == 1 ? kenar + yarim + 16 : kenar;
                int y = ustBosluk + alan.Item3 * satirAraligi;
                if (alan.Item1 is Label etiket)
                {
                    etiket.AutoSize = true;
                    etiket.Text = etiket.Text.TrimEnd(':', ' ');
                    etiket.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                    etiket.ForeColor = Color.FromArgb(75, 85, 99);
                    etiket.Location = new Point(x, y);
                }
                Control girdi = alan.Item2;
                girdi.Font = new Font("Segoe UI", 11f);
                girdi.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                girdi.Location = new Point(x, y + 22);
                girdi.Width = alan.Item4 < 0 ? genislik - 2 * kenar : yarim;
                girdi.TabIndex = alan.Item3 * 2 + Math.Max(0, alan.Item4);
            }

            Panel baslik = new Panel { Name = "pnlBaslik", Bounds = new Rectangle(0, 0, genislik, 76), BackColor = AnaYesil };
            baslik.Controls.Add(new Label
            {
                Text = form.Text,
                AutoSize = true,
                Location = new Point(kenar - 2, 12),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold)
            });
            baslik.Controls.Add(new Label
            {
                Text = "Ürün bilgilerini girip kaydedin",
                AutoSize = true,
                Location = new Point(kenar, 46),
                ForeColor = KenarGri,
                BackColor = Color.Transparent
            });
            baslik.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 4, BackColor = TuruncuVurgu });
            kap.Controls.Add(baslik);

            Panel alt = new Panel { Bounds = new Rectangle(0, altY, genislik, 68), BackColor = AltBarRenk };
            alt.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = IzgaraCizgi });
            kap.Controls.Add(alt);
            Yerlestir(iptal, alt, genislik - kenar - 272, 15, 110, 38);
            Yerlestir(kaydet, alt, genislik - kenar - 150, 15, 150, 38);
            kaydet.BackColor = TuruncuVurgu;
            kaydet.ForeColor = Color.White;
            ((Button)kaydet).FlatAppearance.BorderSize = 0;
            ((Button)kaydet).FlatAppearance.MouseOverBackColor = Koyulastir(TuruncuVurgu, 0.92);
            if (iptal is Button vazgec)
            {
                vazgec.BackColor = KartBeyaz;
                vazgec.ForeColor = KoyuYazi;
                vazgec.FlatAppearance.BorderColor = KenarGri;
            }
            form.ResumeLayout(true);

            Rectangle hedef = form.Owner != null ? form.Owner.Bounds : Screen.FromControl(form).WorkingArea;
            form.Location = new Point(
                hedef.Left + (hedef.Width - form.Width) / 2,
                hedef.Top + (hedef.Height - form.Height) / 2);
        }

        private static void ButonStillendir(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;

            if (!btn.Enabled)
            {
                btn.FlatAppearance.BorderSize = 0;
                return;
            }

            string metin = " " + (btn.Text ?? "").ToLower(Tr) + " ";
            Color zemin = KartBeyaz;
            Color yazi = KoyuYazi;
            Color cerceve = KenarGri;
            int kenar = 1;

            if (Icerir(metin, "çıkış"))
            {
                zemin = KirmiziTehlike; yazi = Color.White; kenar = 0;
            }
            else if (Icerir(metin, " sil ", "iptal", "kaldır", "çıkar", "temizle"))
            {
                zemin = KartBeyaz; yazi = KirmiziTehlike; cerceve = KirmiziTehlike;
            }
            else if (Icerir(metin, "satış", "tamamla"))
            {
                zemin = TuruncuVurgu; yazi = Color.White; kenar = 0;
            }
            else if (Icerir(metin, "parmak", "biyometrik", "touch", "webauthn", "kayıt", "kaydol", "qr", "cihaz"))
            {
                zemin = MaviBilgi; yazi = Color.White; kenar = 0;
            }
            else if (Icerir(metin, "ekle", "kaydet", "giriş", "kamera", "barkod", "uygula", "%", "aktif", "şifre") || metin == " ara ")
            {
                zemin = CanliYesil; yazi = Color.White; kenar = 1; cerceve = Color.FromArgb(132, 142, 156);
            }

            btn.UseVisualStyleBackColor = false;
            btn.BackColor = zemin;
            btn.ForeColor = yazi;
            btn.Font = ButonFont;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = kenar;
            btn.FlatAppearance.BorderColor = cerceve;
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
            return Color.FromArgb(
                Math.Max(0, Math.Min(255, (int)(r.R * oran))),
                Math.Max(0, Math.Min(255, (int)(r.G * oran))),
                Math.Max(0, Math.Min(255, (int)(r.B * oran))));
        }
    }
}