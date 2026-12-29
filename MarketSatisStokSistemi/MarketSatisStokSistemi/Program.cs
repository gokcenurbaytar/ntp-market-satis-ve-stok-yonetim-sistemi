using System;
using System.Drawing;
using System.Windows.Forms;
using MarketSatisStokSistemi.Forms;
using MarketSatisStokSistemi.Models;
using MarketSatisStokSistemi.Services;

namespace MarketSatisStokSistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            KullaniciServisi kullaniciServisi = new KullaniciServisi();
            using (WebAuthnGirisServisi webAuthn = new WebAuthnGirisServisi(kullaniciServisi))
            {
                while (true)
                {
                    Kullanici aktifKullanici = null;
                    using (FrmGiris giris = new FrmGiris(kullaniciServisi, webAuthn))
                    {
                        if (giris.ShowDialog() != DialogResult.OK || giris.GirisYapanKullanici == null)
                            break;

                        aktifKullanici = giris.GirisYapanKullanici;
                    }

                    bool cikisYapildi = false;
                    using (FrmUrunYonetim anaForm = new FrmUrunYonetim())
                    {
                        string rolGorunen = RolGorunenAdi(aktifKullanici.Rol);
                        anaForm.Text = $"{anaForm.Text} — Kullanıcı: {aktifKullanici.AdSoyad} ({rolGorunen})";
                        KullaniciCubuguVeYetkiEkle(anaForm, aktifKullanici, kullaniciServisi, () =>
                        {
                            cikisYapildi = true;
                            anaForm.Close();
                        });
                        Application.Run(anaForm);
                    }

                    KullaniciServisi.AktifKullanici = null;
                    if (!cikisYapildi)
                        break;
                }
            }
        }

        private static string RolGorunenAdi(string rol)
        {
            if (string.Equals(rol, "Yonetici", StringComparison.OrdinalIgnoreCase)) return "Yönetici";
            if (string.Equals(rol, "Kasiyer", StringComparison.OrdinalIgnoreCase)) return "Kasiyer";
            if (string.Equals(rol, "Depo", StringComparison.OrdinalIgnoreCase)) return "Depo";
            return rol ?? "Bilinmeyen";
        }

        private static void KullaniciCubuguVeYetkiEkle(
            Form anaForm,
            Kullanici kullanici,
            KullaniciServisi kullaniciServisi,
            Action cikisIstegi)
        {
            anaForm.Load += (s, e) =>
            {
                const int barYukseklik = 50; 
                anaForm.SuspendLayout();
               

                foreach (Control c in anaForm.Controls)
                {
                    if (c.Dock != DockStyle.None) continue;

                    bool ustBagli = (c.Anchor & AnchorStyles.Top) != 0;
                    bool altBagli = (c.Anchor & AnchorStyles.Bottom) != 0;

                    if (ustBagli && altBagli)
                    {
                        c.Top += barYukseklik;
                        c.Height = Math.Max(50, c.Height - barYukseklik);
                    }
                    else if (ustBagli)
                    {
                        c.Top += barYukseklik;
                    }
                }

                string yetkiOzeti = RolYetkileriniUygula(anaForm, kullanici.Rol);
                string rolGorunen = RolGorunenAdi(kullanici.Rol);
                bool yoneticiMi = string.Equals(kullanici.Rol, "Yonetici", StringComparison.OrdinalIgnoreCase);

                Panel pnlBar = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = barYukseklik,
                    BackColor = Color.FromArgb(24, 43, 73)
                };

                Label lblAktif = new Label
                {
                    Text = $"Aktif Kullanıcı: {kullanici.AdSoyad} ({rolGorunen})  |  Yetki: {yetkiOzeti}",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    AutoSize = true,
                    Left = 12,
                    Top = 10
                };

                FlowLayoutPanel pnlSagButonlar = new FlowLayoutPanel
                {
                    Dock = DockStyle.Right,
                    FlowDirection = FlowDirection.RightToLeft,
                    AutoSize = true,
                    WrapContents = false,
                    Padding = new Padding(0, 5, 10, 5),
                    BackColor = Color.Transparent
                };

                Button btnCikis = new Button
                {
                    Text = "Çıkış Yap",
                    Width = 105,
                    Height = 30,
                    Margin = new Padding(6, 0, 0, 0),
                    BackColor = Color.FromArgb(220, 53, 69),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnCikis.FlatAppearance.BorderSize = 0;
                btnCikis.Click += (cs, ce) =>
                {
                    DialogResult onay = MessageBox.Show(
                        "Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?",
                        "Çıkış Yap",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (onay == DialogResult.Yes)
                        cikisIstegi();
                };

                pnlSagButonlar.Controls.Add(btnCikis);

                if (yoneticiMi)
                {
                    Button btnKullaniciYonetim = new Button
                    {
                        Text = "Kullanıcı Yönetimi",
                        Width = 155,
                        Height = 30,
                        Margin = new Padding(0, 0, 6, 0),
                        BackColor = Color.FromArgb(13, 110, 253),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                        Cursor = Cursors.Hand
                    };
                    btnKullaniciYonetim.FlatAppearance.BorderSize = 0;
                    btnKullaniciYonetim.Click += (ks, ke) =>
                    {
                        using (FrmKullaniciYonetim frm = new FrmKullaniciYonetim(kullaniciServisi))
                        {
                            frm.ShowDialog(anaForm);
                        }
                    };

                    pnlSagButonlar.Controls.Add(btnKullaniciYonetim);
                }

                pnlBar.Controls.Add(lblAktif);
                pnlBar.Controls.Add(pnlSagButonlar);
                anaForm.Controls.Add(pnlBar);
                pnlBar.SendToBack();
                anaForm.ResumeLayout(true);
                TemaYoneticisi.Uygula(anaForm);
            };
        }

        private static string RolYetkileriniUygula(Form anaForm, string rol)
        {
            bool satisIzni = false;
            bool raporIzni = false;
            bool urunDuzenleIzni = false;
            string yetkiOzeti = "Yalnızca Görüntüleme";

            if (string.Equals(rol, "Yonetici", StringComparison.OrdinalIgnoreCase))
            {
                satisIzni = true;
                raporIzni = true;
                urunDuzenleIzni = true;
                yetkiOzeti = "Tüm Modüller Açık";
            }
            else if (string.Equals(rol, "Kasiyer", StringComparison.OrdinalIgnoreCase))
            {
                satisIzni = true;
                raporIzni = false;
                urunDuzenleIzni = false;
                yetkiOzeti = "Satış / Kasa ve Ürün Listeleme";
            }
            else if (string.Equals(rol, "Depo", StringComparison.OrdinalIgnoreCase))
            {
                satisIzni = false;
                raporIzni = true;
                urunDuzenleIzni = true;
                yetkiOzeti = "Ürün Yönetimi ve Raporlar";
            }

            ButonYetkisiAyarla(anaForm, "btnSatisEkrani", satisIzni);
            ButonYetkisiAyarla(anaForm, "btnRaporlar", raporIzni);
            ButonYetkisiAyarla(anaForm, "btnEkle", urunDuzenleIzni);
            ButonYetkisiAyarla(anaForm, "btnGuncelle", urunDuzenleIzni);
            ButonYetkisiAyarla(anaForm, "btnSil", urunDuzenleIzni);

            return yetkiOzeti;
        }

        private static void ButonYetkisiAyarla(Form form, string kontrolAdi, bool izinli)
        {
            Control[] bulunan = form.Controls.Find(kontrolAdi, true);
            if (bulunan.Length == 0) return;

            Button btn = bulunan[0] as Button;
            if (btn == null) return;

            btn.Enabled = izinli;
            if (izinli)
            {
                btn.Cursor = Cursors.Hand;
            }
            else
            {
                btn.BackColor = Color.FromArgb(148, 163, 184);
                btn.ForeColor = Color.FromArgb(241, 245, 249);
                btn.Cursor = Cursors.No;
            }
        }
    }
}