using System;
using System.Collections.Generic;
using System.Drawing;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing;
using ZXing.Common;

namespace MarketSatisStokSistemi.Forms
{
    public delegate bool BarkodIslemeDelegate(string barkod, out string mesaj);

    public class FrmKameraBarkod : Form
    {
        private readonly BarkodIslemeDelegate _barkodIsle;
        private FilterInfoCollection _kameralar;
        private VideoCaptureDevice _kamera;
        private readonly BarcodeReader _okuyucu;

        private ComboBox cmbKameralar;
        private Button btnBaslat;
        private Button btnDurdur;
        private PictureBox picKamera;
        private Label lblDurum;

        private volatile bool _kapatiliyor;
        private volatile bool _onizlemeBekliyor;
        private volatile bool _taramaCalisiyor;
        private DateTime _sonTaramaZamani = DateTime.MinValue;
        private string _sonBarkod = "";
        private DateTime _sonOkumaZamani = DateTime.MinValue;

        public FrmKameraBarkod(BarkodIslemeDelegate barkodIsle)
        {
            _barkodIsle = barkodIsle ?? throw new ArgumentNullException(nameof(barkodIsle));

            _okuyucu = new BarcodeReader
            {
                AutoRotate = true,
                Options = new DecodingOptions
                {
                    TryHarder = true,
                    TryInverted = true,
                    PossibleFormats = new List<BarcodeFormat>
                    {
                        BarcodeFormat.CODE_128,
                        BarcodeFormat.EAN_13,
                        BarcodeFormat.EAN_8,
                        BarcodeFormat.CODE_39,
                        BarcodeFormat.UPC_A
                    }
                }
            };

            ArayuzuOlustur();
            KameralariListele();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Kameradan Barkod Okut";
            this.Size = new Size(560, 480);
            this.MinimumSize = new Size(460, 400);
            this.StartPosition = FormStartPosition.Manual;
            this.BackColor = Color.FromArgb(33, 37, 41);

            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Color.FromArgb(248, 249, 250),
                Padding = new Padding(10, 9, 10, 9)
            };

            cmbKameralar = new ComboBox
            {
                Left = 10,
                Top = 11,
                Width = 310,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };

            btnBaslat = new Button
            {
                Text = "Başlat",
                Left = 330,
                Top = 9,
                Width = 95,
                Height = 30,
                BackColor = Color.FromArgb(25, 135, 84),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBaslat.FlatAppearance.BorderSize = 0;
            btnBaslat.Click += (s, e) => KamerayiBaslat();

            btnDurdur = new Button
            {
                Text = "Durdur",
                Left = 433,
                Top = 9,
                Width = 95,
                Height = 30,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            btnDurdur.FlatAppearance.BorderSize = 0;
            btnDurdur.Click += (s, e) => KamerayiDurdur();

            pnlUst.Controls.Add(cmbKameralar);
            pnlUst.Controls.Add(btnBaslat);
            pnlUst.Controls.Add(btnDurdur);

            lblDurum = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                Text = "Barkodu kameraya doğru tutun (çizgiler dikey olursa daha hızlı okur).",
                ForeColor = Color.White,
                BackColor = Color.FromArgb(52, 58, 64),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(8, 4, 8, 4)
            };

            picKamera = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black
            };

            this.Controls.Add(picKamera);
            this.Controls.Add(lblDurum);
            this.Controls.Add(pnlUst);

            this.Shown += (s, e) =>
            {
                if (cmbKameralar.Items.Count > 0)
                    KamerayiBaslat();
            };

            this.FormClosing += (s, e) =>
            {
                _kapatiliyor = true;
                KamerayiDurdur();
                if (picKamera.Image != null)
                {
                    Image eski = picKamera.Image;
                    picKamera.Image = null;
                    eski.Dispose();
                }
            };
        }

        private void KameralariListele()
        {
            _kameralar = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            cmbKameralar.Items.Clear();

            foreach (FilterInfo cihaz in _kameralar)
                cmbKameralar.Items.Add(cihaz.Name);

            if (cmbKameralar.Items.Count > 0)
            {
                cmbKameralar.SelectedIndex = 0;
                btnBaslat.Enabled = true;
            }
            else
            {
                btnBaslat.Enabled = false;
                lblDurum.Text = "Bilgisayarda kamera bulunamadı!";
                lblDurum.BackColor = Color.FromArgb(180, 40, 40);
            }
        }

        private void KamerayiBaslat()
        {
            if (_kameralar == null || _kameralar.Count == 0 || cmbKameralar.SelectedIndex < 0)
                return;

            KamerayiDurdur();
            _kapatiliyor = false;

            try
            {
                VideoCaptureDevice yeniKamera = new VideoCaptureDevice(_kameralar[cmbKameralar.SelectedIndex].MonikerString);

                if (yeniKamera.VideoCapabilities != null && yeniKamera.VideoCapabilities.Length > 0)
                {
                    VideoCapabilities secilen = null;
                    foreach (VideoCapabilities cap in yeniKamera.VideoCapabilities)
                    {
                        if (cap.FrameSize.Width == 1280 && cap.FrameSize.Height == 720)
                        {
                            secilen = cap;
                            break;
                        }
                        if (cap.FrameSize.Width >= 640 && cap.FrameSize.Width <= 1280)
                        {
                            if (secilen == null || cap.FrameSize.Width > secilen.FrameSize.Width)
                                secilen = cap;
                        }
                    }
                    if (secilen != null)
                        yeniKamera.VideoResolution = secilen;
                }

                yeniKamera.NewFrame += Kamera_NewFrame;
                yeniKamera.Start();
                _kamera = yeniKamera;

                btnBaslat.Enabled = false;
                btnDurdur.Enabled = true;
                cmbKameralar.Enabled = false;
                lblDurum.Text = "Kamera aktif — barkodu ekrana/kameraya yaklaştırın.";
                lblDurum.BackColor = Color.FromArgb(13, 110, 253);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Kamera başlatılamadı: " + ex.Message;
                lblDurum.BackColor = Color.FromArgb(180, 40, 40);
            }
        }

        private void KamerayiDurdur()
        {
            VideoCaptureDevice eskiKamera = _kamera;
            _kamera = null;

            if (eskiKamera != null)
            {
                eskiKamera.NewFrame -= Kamera_NewFrame;
                try
                {
                    if (eskiKamera.IsRunning)
                    {
                        eskiKamera.SignalToStop();
                        Task.Run(() =>
                        {
                            try { eskiKamera.WaitForStop(); } catch { }
                        });
                    }
                }
                catch { }
            }

            if (!IsDisposed && IsHandleCreated)
            {
                btnBaslat.Enabled = cmbKameralar.Items.Count > 0;
                btnDurdur.Enabled = false;
                cmbKameralar.Enabled = true;
            }
        }

        private void Kamera_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            if (_kapatiliyor || IsDisposed || !IsHandleCreated) return;

            if (!_onizlemeBekliyor)
            {
                Bitmap onizleme = (Bitmap)eventArgs.Frame.Clone();
                _onizlemeBekliyor = true;
                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        try
                        {
                            if (!_kapatiliyor && !IsDisposed)
                            {
                                Image eski = picKamera.Image;
                                picKamera.Image = onizleme;
                                if (eski != null) eski.Dispose();
                            }
                            else
                            {
                                onizleme.Dispose();
                            }
                        }
                        finally
                        {
                            _onizlemeBekliyor = false;
                        }
                    }));
                }
                catch
                {
                    onizleme.Dispose();
                    _onizlemeBekliyor = false;
                }
            }

            if (!_taramaCalisiyor && (DateTime.UtcNow - _sonTaramaZamani).TotalMilliseconds >= 150)
            {
                _taramaCalisiyor = true;
                _sonTaramaZamani = DateTime.UtcNow;
                Bitmap taramaKopyasi = (Bitmap)eventArgs.Frame.Clone();

                Task.Run(() =>
                {
                    try
                    {
                        Result sonuc = _okuyucu.Decode(taramaKopyasi);
                        if (sonuc != null && !string.IsNullOrWhiteSpace(sonuc.Text))
                        {
                            string okunanKod = sonuc.Text.Trim();
                            double gecenSn = (DateTime.UtcNow - _sonOkumaZamani).TotalSeconds;
                            double bekleme = okunanKod == _sonBarkod ? 2.5 : 0.8;

                            if (gecenSn >= bekleme)
                            {
                                _sonBarkod = okunanKod;
                                _sonOkumaZamani = DateTime.UtcNow;
                                BarkoduSatisaGonder(okunanKod);
                            }
                        }
                    }
                    catch { }
                    finally
                    {
                        taramaKopyasi.Dispose();
                        _taramaCalisiyor = false;
                    }
                });
            }
        }

        private void BarkoduSatisaGonder(string barkod)
        {
            if (_kapatiliyor || IsDisposed || !IsHandleCreated) return;

            try
            {
                BeginInvoke((Action)(() =>
                {
                    if (_kapatiliyor || IsDisposed) return;

                    string mesaj;
                    bool basarili = _barkodIsle(barkod, out mesaj);

                    if (basarili)
                    {
                        SystemSounds.Beep.Play();
                        lblDurum.Text = "✓ " + mesaj;
                        lblDurum.BackColor = Color.FromArgb(25, 135, 84);
                    }
                    else
                    {
                        SystemSounds.Exclamation.Play();
                        lblDurum.Text = "⚠ " + mesaj;
                        lblDurum.BackColor = Color.FromArgb(200, 60, 40);
                    }
                }));
            }
            catch { }
        }
    }
}