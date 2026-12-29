using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using MarketSatisStokSistemi.Models;
using MarketSatisStokSistemi.Services;
using ZXing;
using ZXing.Common;

namespace MarketSatisStokSistemi.Forms
{
    public class FrmGiris : Form
    {
        private readonly KullaniciServisi _kullaniciServisi;
        private readonly WebAuthnGirisServisi _webAuthn;
        private readonly bool _disardanWebAuthn;

        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Button btnGiris;
        private Button btnTunel;
        private Button btnCihazKaydet;
        private Button btnParmakIziGiris;
        private Label lblTunelDurum;
        private Label lblQrBilgi;
        private PictureBox picQr;
        private Timer _sayacTimer;
        private int _kalanSaniye;

        public Kullanici GirisYapanKullanici { get; private set; }

        public FrmGiris() : this(null, null)
        {
        }

        public FrmGiris(KullaniciServisi kullaniciServisi, WebAuthnGirisServisi webAuthn)
        {
            _kullaniciServisi = kullaniciServisi ?? new KullaniciServisi();
            _disardanWebAuthn = webAuthn != null;
            _webAuthn = webAuthn ?? new WebAuthnGirisServisi(_kullaniciServisi);
            _webAuthn.OturumBasarili += WebAuthn_OturumBasarili;

            ArayuzuOlustur();
            this.Load += FrmGiris_Load;
            this.FormClosing += FrmGiris_FormClosing;
            TemaYoneticisi.Uygula(this);
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
            try
            {
                _kullaniciServisi.TablolariVeVarsayilanlariHazirla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı kullanıcı tabloları hazırlanırken hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (_webAuthn.TunelHazir)
            {
                TunelAktifArayuzuGuncelle(
                    "Tünel aktif — bağlantı koptuysa 'Tüneli Yenile'ye basıp yeni QR oluşturabilirsiniz.");
            }

            txtSifre.Clear();
            txtKullaniciAdi.Focus();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Market Satış ve Stok Sistemi — Giriş";
            this.Size = new Size(860, 520);
            this.MinimumSize = new Size(820, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(24, 43, 73)
            };

            Label lblBaslik = new Label
            {
                Text = "Market Satış ve Stok Sistemi",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                AutoSize = true,
                Left = 24,
                Top = 12
            };

            Label lblAltBaslik = new Label
            {
                Text = "Şifreli Standart Giriş veya Telefon Parmak İzi / Face ID (WebAuthn)",
                ForeColor = Color.FromArgb(190, 210, 235),
                Font = new Font("Segoe UI", 9.5f),
                AutoSize = true,
                Left = 26,
                Top = 42
            };

            pnlHeader.Controls.Add(lblBaslik);
            pnlHeader.Controls.Add(lblAltBaslik);

            // SOL PANEL: Standart Giriş
            Panel pnlSol = new Panel
            {
                Left = 24,
                Top = 90,
                Width = 370,
                Height = 365,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSolBaslik = new Label
            {
                Text = "Kullanıcı Girişi",
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73),
                Left = 22,
                Top = 20,
                AutoSize = true
            };

            Label lblKul = new Label
            {
                Text = "Kullanıcı Adı:",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Left = 22,
                Top = 68,
                AutoSize = true
            };

            txtKullaniciAdi = new TextBox
            {
                Left = 22,
                Top = 92,
                Width = 324,
                Font = new Font("Segoe UI", 11f),
                Text = "gokce"
            };

            Label lblSifre = new Label
            {
                Text = "Şifre (parmak izi girişinde gerekmez):",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Left = 22,
                Top = 138,
                AutoSize = true
            };

            txtSifre = new TextBox
            {
                Left = 22,
                Top = 162,
                Width = 324,
                Font = new Font("Segoe UI", 11f),
                UseSystemPasswordChar = true
            };
            txtSifre.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    BtnGiris_Click(s, e);
                }
            };

            btnGiris = new Button
            {
                Text = "Şifre ile Giriş Yap",
                Left = 22,
                Top = 216,
                Width = 324,
                Height = 42,
                BackColor = Color.FromArgb(24, 43, 73),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Click += BtnGiris_Click;

            Label lblDemo = new Label
            {
                Text = "Hazır hesaplar (demo):\n• gokce / 1234  (Yönetici)\n• kasiyer / 1234  (Kasiyer)\n• depo / 1234  (Depo)",
                Left = 22,
                Top = 278,
                Width = 324,
                Height = 72,
                ForeColor = Color.FromArgb(90, 100, 115),
                Font = new Font("Segoe UI", 9f)
            };

            pnlSol.Controls.Add(lblSolBaslik);
            pnlSol.Controls.Add(lblKul);
            pnlSol.Controls.Add(txtKullaniciAdi);
            pnlSol.Controls.Add(lblSifre);
            pnlSol.Controls.Add(txtSifre);
            pnlSol.Controls.Add(btnGiris);
            pnlSol.Controls.Add(lblDemo);

            // SAĞ PANEL: WebAuthn Biyometrik Giriş
            Panel pnlSag = new Panel
            {
                Left = 414,
                Top = 90,
                Width = 406,
                Height = 365,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSagBaslik = new Label
            {
                Text = "Telefon Parmak İzi / Biyometrik (WebAuthn)",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73),
                Left = 18,
                Top = 14,
                AutoSize = true
            };

            btnTunel = new Button
            {
                Text = "Tüneli Başlat (HTTPS)",
                Left = 18,
                Top = 44,
                Width = 178,
                Height = 32,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTunel.FlatAppearance.BorderSize = 0;
            btnTunel.Click += BtnTunel_Click;

            lblTunelDurum = new Label
            {
                Text = "Tünel kapalı",
                Left = 204,
                Top = 46,
                Width = 188,
                Height = 28,
                ForeColor = Color.FromArgb(160, 50, 50),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            btnCihazKaydet = new Button
            {
                Text = "1) Cihaz / Parmak İzi Kaydet",
                Left = 18,
                Top = 86,
                Width = 182,
                Height = 34,
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnCihazKaydet.FlatAppearance.BorderSize = 0;
            btnCihazKaydet.Click += BtnCihazKaydet_Click;

            btnParmakIziGiris = new Button
            {
                Text = "2) Parmak İzi ile Giriş",
                Left = 206,
                Top = 86,
                Width = 182,
                Height = 34,
                BackColor = Color.FromArgb(25, 135, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnParmakIziGiris.FlatAppearance.BorderSize = 0;
            btnParmakIziGiris.Click += BtnParmakIziGiris_Click;

            picQr = new PictureBox
            {
                Left = 108,
                Top = 132,
                Width = 190,
                Height = 190,
                BackColor = Color.FromArgb(245, 247, 250),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            lblQrBilgi = new Label
            {
                Text = "Önce 'Tüneli Başlat' butonuna basın.\nKayıtlı cihazlarda şifre yazmadan '2) Parmak İzi ile Giriş' seçin.",
                Left = 14,
                Top = 326,
                Width = 378,
                Height = 34,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(73, 80, 87),
                Font = new Font("Segoe UI", 8.5f)
            };

            pnlSag.Controls.Add(lblSagBaslik);
            pnlSag.Controls.Add(btnTunel);
            pnlSag.Controls.Add(lblTunelDurum);
            pnlSag.Controls.Add(btnCihazKaydet);
            pnlSag.Controls.Add(btnParmakIziGiris);
            pnlSag.Controls.Add(picQr);
            pnlSag.Controls.Add(lblQrBilgi);

            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSol);
            this.Controls.Add(pnlSag);

            _sayacTimer = new Timer { Interval = 1000 };
            _sayacTimer.Tick += SayacTimer_Tick;
        }

        private void TunelAktifArayuzuGuncelle(string bilgiMesaji)
        {
            string rp = _webAuthn.RpId ?? "";
            lblTunelDurum.ForeColor = Color.FromArgb(25, 135, 84);
            lblTunelDurum.Text = "Aktif: " + rp.Substring(0, Math.Min(22, rp.Length)) + (rp.Length > 22 ? "..." : "");
            btnCihazKaydet.Enabled = true;
            btnParmakIziGiris.Enabled = true;
            btnTunel.Enabled = true;
            btnTunel.Text = "Tüneli Yenile";
            lblQrBilgi.ForeColor = Color.FromArgb(73, 80, 87);
            lblQrBilgi.Text = bilgiMesaji;
        }

        private void QrTemizle()
        {
            _sayacTimer.Stop();
            if (picQr.Image != null)
            {
                Image eski = picQr.Image;
                picQr.Image = null;
                eski.Dispose();
            }
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            Kullanici kullanici = _kullaniciServisi.SifreIleDogrula(txtKullaniciAdi.Text, txtSifre.Text);
            if (kullanici == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş Başarısız",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.SelectAll();
                txtSifre.Focus();
                return;
            }

            GirisiTamamla(kullanici);
        }

        private async void BtnTunel_Click(object sender, EventArgs e)
        {
            btnTunel.Enabled = false;
            btnCihazKaydet.Enabled = false;
            btnParmakIziGiris.Enabled = false;
            QrTemizle();
            _webAuthn.AktifOturumuIptalEt();

            lblTunelDurum.ForeColor = Color.FromArgb(13, 110, 253);
            lblTunelDurum.Text = "Tünel açılıyor (5–10 sn)...";

            try
            {
                await _webAuthn.TuneliBaslatAsync(true);
                if (IsDisposed) return;

                TunelAktifArayuzuGuncelle(
                    "Hazır! İlk kez bağlanacaksanız şifrenizi girip '1) Cihaz Kaydet'e basın.");
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                lblTunelDurum.ForeColor = Color.FromArgb(180, 40, 40);
                lblTunelDurum.Text = "Tünel başlatılamadı";
                btnTunel.Enabled = true;
                btnTunel.Text = "Tüneli Başlat (HTTPS)";
                MessageBox.Show(ex.Message, "Tünel Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCihazKaydet_Click(object sender, EventArgs e)
        {
            Kullanici kullanici = _kullaniciServisi.SifreIleDogrula(txtKullaniciAdi.Text, txtSifre.Text);
            if (kullanici == null)
            {
                MessageBox.Show(
                    "Güvenlik için yeni bir telefonu kaydetmeden önce kullanıcı adı ve mevcut şifrenizi doğru girmelisiniz.\n\n(Örn: gokce / 1234)\n\nCihaz bir kez kaydedildikten sonra sonraki girişlerde şifre gerekmez.",
                    "İlk Cihaz Kaydı Doğrulaması", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSifre.Focus();
                return;
            }

            try
            {
                string url = _webAuthn.KayitOturumuOlustur(kullanici);
                QrGoster(url, "Kayıt QR hazır — telefon kamerasıyla okutun.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt QR Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnParmakIziGiris_Click(object sender, EventArgs e)
        {
            Kullanici kullanici = _kullaniciServisi.KullaniciGetir(txtKullaniciAdi.Text);
            if (kullanici == null)
            {
                MessageBox.Show("Lütfen geçerli bir kullanıcı adı yazın.", "Kullanıcı Bulunamadı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullaniciAdi.Focus();
                return;
            }

            try
            {
                string url = _webAuthn.GirisOturumuOlustur(kullanici);
                QrGoster(url, "Giriş QR hazır — telefondan okutup parmak izi/Face ID doğrulayın.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Biyometrik Giriş", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void QrGoster(string url, string bilgi)
        {
            BarcodeWriter writer = new BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new EncodingOptions
                {
                    Width = 240,
                    Height = 240,
                    Margin = 1
                }
            };

            Image eski = picQr.Image;
            picQr.Image = writer.Write(url);
            if (eski != null) eski.Dispose();

            _kalanSaniye = 120;
            lblQrBilgi.ForeColor = Color.FromArgb(13, 110, 253);
            lblQrBilgi.Text = $"{bilgi} ({_kalanSaniye} sn)";
            _sayacTimer.Start();
        }

        private void SayacTimer_Tick(object sender, EventArgs e)
        {
            _kalanSaniye--;
            if (_kalanSaniye <= 0)
            {
                QrTemizle();
                _webAuthn.AktifOturumuIptalEt();
                lblQrBilgi.ForeColor = Color.FromArgb(180, 40, 40);
                lblQrBilgi.Text = "QR kodun süresi doldu. Tekrar oluşturun.";
                return;
            }

            string mevcut = lblQrBilgi.Text;
            int p = mevcut.LastIndexOf('(');
            if (p > 0)
                lblQrBilgi.Text = mevcut.Substring(0, p) + $"({_kalanSaniye} sn)";
        }

        private void WebAuthn_OturumBasarili(BiyometrikOturumSonucu sonuc)
        {
            if (IsDisposed || !IsHandleCreated) return;

            BeginInvoke((Action)(() =>
            {
                if (IsDisposed) return;

                _sayacTimer.Stop();
                SystemSounds.Beep.Play();

                if (sonuc.KayitMi)
                {
                    QrTemizle();
                    txtSifre.Clear();
                    lblQrBilgi.ForeColor = Color.FromArgb(25, 135, 84);
                    lblQrBilgi.Text = $"✓ {sonuc.CihazNotu} kaydedildi! Artık şifresiz '2) Parmak İzi ile Giriş' yapabilirsiniz.";
                    MessageBox.Show(
                        $"{sonuc.Kullanici.AdSoyad} hesabına '{sonuc.CihazNotu}' cihazı başarıyla tanımlandı.\n\nŞimdi şifre yazmadan '2) Parmak İzi ile Giriş' butonuna basarak test edebilirsiniz.",
                        "Biyometrik Cihaz Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblQrBilgi.ForeColor = Color.FromArgb(25, 135, 84);
                    lblQrBilgi.Text = "✓ Doğrulandı! Sisteme giriş yapılıyor...";
                    GirisiTamamla(sonuc.Kullanici);
                }
            }));
        }

        private void GirisiTamamla(Kullanici kullanici)
        {
            _sayacTimer.Stop();
            GirisYapanKullanici = kullanici;
            KullaniciServisi.AktifKullanici = kullanici;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void FrmGiris_FormClosing(object sender, FormClosingEventArgs e)
        {
            QrTemizle();
            _sayacTimer.Dispose();
            _webAuthn.OturumBasarili -= WebAuthn_OturumBasarili;

            if (_disardanWebAuthn)
                _webAuthn.AktifOturumuIptalEt();
            else
                _webAuthn.Dispose();
        }
    }
}