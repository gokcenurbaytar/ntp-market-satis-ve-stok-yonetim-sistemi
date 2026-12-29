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
                        anaForm.Text = $"{anaForm.Text} — Kullanıcı: {aktifKullanici.AdSoyad} ({aktifKullanici.Rol})";
                        KullaniciCubuguEkle(anaForm, aktifKullanici, () =>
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

        private static void KullaniciCubuguEkle(Form anaForm, Kullanici kullanici, Action cikisIstegi)
        {
            anaForm.Load += (s, e) =>
            {
                const int barYukseklik = 40;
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

                Panel pnlBar = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = barYukseklik,
                    BackColor = Color.FromArgb(24, 43, 73),
                    Padding = new Padding(12, 5, 12, 5)
                };

                Label lblAktif = new Label
                {
                    Text = $"Aktif Kullanıcı: {kullanici.AdSoyad} ({kullanici.Rol})",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    AutoSize = true,
                    Left = 12,
                    Top = 10
                };

                Button btnCikis = new Button
                {
                    Text = "Çıkış Yap",
                    Dock = DockStyle.Right,
                    Width = 110,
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

                pnlBar.Controls.Add(lblAktif);
                pnlBar.Controls.Add(btnCikis);
                anaForm.Controls.Add(pnlBar);
                pnlBar.SendToBack();
                anaForm.ResumeLayout(true);
            };
        }
    }
}