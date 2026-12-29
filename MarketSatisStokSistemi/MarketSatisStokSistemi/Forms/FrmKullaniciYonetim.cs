using System;
using System.Drawing;
using System.Windows.Forms;
using MarketSatisStokSistemi.Services;

namespace MarketSatisStokSistemi.Forms
{
    public class FrmKullaniciYonetim : Form
    {
        private class RolSecenegi
        {
            public string GorunenAd { get; set; }
            public string VeritabaniDegeri { get; set; }

            public override string ToString()
            {
                return GorunenAd;
            }
        }

        private readonly KullaniciServisi _kullaniciServisi;

        private TextBox txtKullaniciAdi;
        private TextBox txtAdSoyad;
        private ComboBox cmbRol;
        private TextBox txtSifre;
        private CheckBox chkSifreGoster;
        private Button btnEkle;
        private DataGridView dgvKullanicilar;
        private Button btnAktifPasif;
        private Button btnSifreSifirla;
        private Button btnYenile;
        private Button btnKapat;

        public FrmKullaniciYonetim() : this(new KullaniciServisi())
        {
        }

        public FrmKullaniciYonetim(KullaniciServisi kullaniciServisi)
        {
            _kullaniciServisi = kullaniciServisi ?? new KullaniciServisi();
            ArayuzuOlustur();
            this.Load += FrmKullaniciYonetim_Load;
            MarketSatisStokSistemi.Services.TemaYoneticisi.Uygula(this);
        }

        private void FrmKullaniciYonetim_Load(object sender, EventArgs e)
        {
            KullanicilariYukle();
            txtKullaniciAdi.Focus();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "Kullanıcı Yönetimi (Yönetici)";
            this.ClientSize = new Size(920, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.FromArgb(24, 43, 73)
            };

            Label lblBaslik = new Label
            {
                Text = "Kullanıcı Yönetimi",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
                AutoSize = true,
                Left = 20,
                Top = 10
            };

            Label lblAltBaslik = new Label
            {
                Text = "Yeni kullanıcı ekleyin, rol atayın ve kayıtlı hesapları yönetin (yalnızca Yönetici erişebilir).",
                ForeColor = Color.FromArgb(190, 210, 235),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Left = 21,
                Top = 36
            };

            pnlHeader.Controls.Add(lblBaslik);
            pnlHeader.Controls.Add(lblAltBaslik);

            // SOL PANEL: Yeni Kullanıcı Ekle
            Panel pnlSol = new Panel
            {
                Left = 16,
                Top = 78,
                Width = 310,
                Height = 406,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSolBaslik = new Label
            {
                Text = "Yeni Kullanıcı Ekle",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73),
                Left = 18,
                Top = 14,
                AutoSize = true
            };

            Label lblKul = new Label
            {
                Text = "Kullanıcı Adı (boşluksuz):",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Left = 18,
                Top = 50,
                AutoSize = true
            };

            txtKullaniciAdi = new TextBox
            {
                Left = 18,
                Top = 72,
                Width = 272,
                MaxLength = 50
            };

            Label lblAdSoyad = new Label
            {
                Text = "Ad Soyad:",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Left = 18,
                Top = 108,
                AutoSize = true
            };

            txtAdSoyad = new TextBox
            {
                Left = 18,
                Top = 130,
                Width = 272,
                MaxLength = 100
            };

            Label lblRol = new Label
            {
                Text = "Rol:",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Left = 18,
                Top = 166,
                AutoSize = true
            };

            cmbRol = new ComboBox
            {
                Left = 18,
                Top = 188,
                Width = 272,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRol.Items.Add(new RolSecenegi { GorunenAd = "Yönetici (Tüm Modüller)", VeritabaniDegeri = "Yonetici" });
            cmbRol.Items.Add(new RolSecenegi { GorunenAd = "Kasiyer (Satış ve Listeleme)", VeritabaniDegeri = "Kasiyer" });
            cmbRol.Items.Add(new RolSecenegi { GorunenAd = "Depo (Ürün Yönetimi ve Raporlar)", VeritabaniDegeri = "Depo" });
            cmbRol.SelectedIndex = 1;

            Label lblSifre = new Label
            {
                Text = "Şifre (en az 4 karakter):",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Left = 18,
                Top = 224,
                AutoSize = true
            };

            txtSifre = new TextBox
            {
                Left = 18,
                Top = 246,
                Width = 272,
                UseSystemPasswordChar = true
            };
            txtSifre.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    BtnEkle_Click(s, e);
                }
            };

            chkSifreGoster = new CheckBox
            {
                Text = "Şifreyi göster",
                Left = 18,
                Top = 275,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f)
            };
            chkSifreGoster.CheckedChanged += (s, e) =>
            {
                txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
            };

            btnEkle = new Button
            {
                Text = "+ Kullanıcı Ekle",
                Left = 18,
                Top = 304,
                Width = 272,
                Height = 36,
                BackColor = Color.FromArgb(15, 118, 110),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Click += BtnEkle_Click;

            Label lblIpucu = new Label
            {
                Text = "Yeni kullanıcı, çıkış yapıp kendi bilgileriyle giriş ekranından telefonunu kaydedebilir.",
                Left = 18,
                Top = 349,
                Width = 272,
                Height = 44,
                ForeColor = Color.FromArgb(90, 100, 115),
                Font = new Font("Segoe UI", 8.2f)
            };

            pnlSol.Controls.Add(lblSolBaslik);
            pnlSol.Controls.Add(lblKul);
            pnlSol.Controls.Add(txtKullaniciAdi);
            pnlSol.Controls.Add(lblAdSoyad);
            pnlSol.Controls.Add(txtAdSoyad);
            pnlSol.Controls.Add(lblRol);
            pnlSol.Controls.Add(cmbRol);
            pnlSol.Controls.Add(lblSifre);
            pnlSol.Controls.Add(txtSifre);
            pnlSol.Controls.Add(chkSifreGoster);
            pnlSol.Controls.Add(btnEkle);
            pnlSol.Controls.Add(lblIpucu);

            // SAĞ PANEL: Kayıtlı Kullanıcılar
            Panel pnlSag = new Panel
            {
                Left = 342,
                Top = 78,
                Width = 562,
                Height = 406,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSagBaslik = new Label
            {
                Text = "Kayıtlı Kullanıcılar",
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 43, 73),
                Left = 14,
                Top = 14,
                AutoSize = true
            };

            dgvKullanicilar = new DataGridView
            {
                Left = 14,
                Top = 44,
                Width = 532,
                Height = 302,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvKullanicilar.CellFormatting += DgvKullanicilar_CellFormatting;

            btnAktifPasif = new Button
            {
                Text = "Aktif / Pasif Yap",
                Left = 14,
                Top = 358,
                Width = 175,
                Height = 34,
                BackColor = Color.FromArgb(217, 119, 6),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAktifPasif.FlatAppearance.BorderSize = 0;
            btnAktifPasif.Click += BtnAktifPasif_Click;

            btnSifreSifirla = new Button
            {
                Text = "Şifre Sıfırla",
                Left = 197,
                Top = 358,
                Width = 135,
                Height = 34,
                BackColor = Color.FromArgb(29, 78, 216),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSifreSifirla.FlatAppearance.BorderSize = 0;
            btnSifreSifirla.Click += BtnSifreSifirla_Click;

            btnYenile = new Button
            {
                Text = "Yenile",
                Left = 340,
                Top = 358,
                Width = 98,
                Height = 34,
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Click += (s, e) => KullanicilariYukle();

            btnKapat = new Button
            {
                Text = "Kapat",
                Left = 446,
                Top = 358,
                Width = 100,
                Height = 34,
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => this.Close();

            pnlSag.Controls.Add(lblSagBaslik);
            pnlSag.Controls.Add(dgvKullanicilar);
            pnlSag.Controls.Add(btnAktifPasif);
            pnlSag.Controls.Add(btnSifreSifirla);
            pnlSag.Controls.Add(btnYenile);
            pnlSag.Controls.Add(btnKapat);

            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSol);
            this.Controls.Add(pnlSag);
        }

        private void KullanicilariYukle()
        {
            try
            {
                dgvKullanicilar.DataSource = _kullaniciServisi.TumKullanicilariGetir();

                if (dgvKullanicilar.Columns["KullaniciID"] != null)
                    dgvKullanicilar.Columns["KullaniciID"].Visible = false;
                if (dgvKullanicilar.Columns["Aktif"] != null)
                    dgvKullanicilar.Columns["Aktif"].Visible = false;

                if (dgvKullanicilar.Columns["Kullanıcı Adı"] != null)
                    dgvKullanicilar.Columns["Kullanıcı Adı"].FillWeight = 110;
                if (dgvKullanicilar.Columns["Ad Soyad"] != null)
                    dgvKullanicilar.Columns["Ad Soyad"].FillWeight = 160;
                if (dgvKullanicilar.Columns["Rol"] != null)
                    dgvKullanicilar.Columns["Rol"].FillWeight = 85;
                if (dgvKullanicilar.Columns["Durum"] != null)
                    dgvKullanicilar.Columns["Durum"].FillWeight = 65;
                if (dgvKullanicilar.Columns["Cihaz"] != null)
                    dgvKullanicilar.Columns["Cihaz"].FillWeight = 55;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı listesi yüklenirken hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvKullanicilar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            object durum = dgvKullanicilar.Rows[e.RowIndex].Cells["Durum"].Value;
            if (durum != null && durum.ToString() == "Pasif")
            {
                e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            RolSecenegi secilenRol = cmbRol.SelectedItem as RolSecenegi;
            if (secilenRol == null)
            {
                MessageBox.Show("Lütfen bir rol seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _kullaniciServisi.KullaniciEkle(
                    txtKullaniciAdi.Text,
                    txtAdSoyad.Text,
                    secilenRol.VeritabaniDegeri,
                    txtSifre.Text);

                string yeniKullaniciAdi = txtKullaniciAdi.Text.Trim();
                MessageBox.Show(
                    $"'{yeniKullaniciAdi}' kullanıcısı başarıyla eklendi.\n\nBu hesapla çıkış yapıp giriş ekranından telefon parmak izi / Face ID kaydı alabilirsiniz.",
                    "Kullanıcı Eklendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtKullaniciAdi.Clear();
                txtAdSoyad.Clear();
                txtSifre.Clear();
                cmbRol.SelectedIndex = 1;
                KullanicilariYukle();
                txtKullaniciAdi.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kullanıcı Eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAktifPasif_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen listeden bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int kullaniciId = Convert.ToInt32(dgvKullanicilar.CurrentRow.Cells["KullaniciID"].Value);
            string kullaniciAdi = dgvKullanicilar.CurrentRow.Cells["Kullanıcı Adı"].Value.ToString();
            bool aktif = Convert.ToBoolean(dgvKullanicilar.CurrentRow.Cells["Aktif"].Value);
            bool yeniDurum = !aktif;

            try
            {
                _kullaniciServisi.KullaniciAktiflikDegistir(kullaniciId, yeniDurum);
                MessageBox.Show(
                    $"'{kullaniciAdi}' hesabı {(yeniDurum ? "Aktif" : "Pasif")} duruma getirildi.",
                    "Durum Güncellendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                KullanicilariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSifreSifirla_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen listeden bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int kullaniciId = Convert.ToInt32(dgvKullanicilar.CurrentRow.Cells["KullaniciID"].Value);
            string kullaniciAdi = dgvKullanicilar.CurrentRow.Cells["Kullanıcı Adı"].Value.ToString();

            using (Form dlg = new Form())
            {
                dlg.Text = "Şifre Sıfırla";
                dlg.ClientSize = new Size(340, 155);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.Font = new Font("Segoe UI", 9.5f);

                Label lbl = new Label
                {
                    Text = $"'{kullaniciAdi}' için yeni şifre (en az 4 karakter):",
                    Left = 18,
                    Top = 18,
                    AutoSize = true
                };

                TextBox txtYeni = new TextBox
                {
                    Left = 18,
                    Top = 44,
                    Width = 304,
                    UseSystemPasswordChar = true
                };

                CheckBox chkGoster = new CheckBox
                {
                    Text = "Şifreyi göster",
                    Left = 18,
                    Top = 74,
                    AutoSize = true,
                    Font = new Font("Segoe UI", 8.5f)
                };
                chkGoster.CheckedChanged += (cs, ce) =>
                {
                    txtYeni.UseSystemPasswordChar = !chkGoster.Checked;
                };

                Button btnKaydet = new Button
                {
                    Text = "Kaydet",
                    Left = 136,
                    Top = 104,
                    Width = 90,
                    Height = 32,
                    BackColor = Color.FromArgb(29, 78, 216),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.OK
                };
                btnKaydet.FlatAppearance.BorderSize = 0;

                Button btnIptal = new Button
                {
                    Text = "İptal",
                    Left = 232,
                    Top = 104,
                    Width = 90,
                    Height = 32,
                    BackColor = Color.FromArgb(108, 117, 125),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.Cancel
                };
                btnIptal.FlatAppearance.BorderSize = 0;

                dlg.Controls.Add(lbl);
                dlg.Controls.Add(txtYeni);
                dlg.Controls.Add(chkGoster);
                dlg.Controls.Add(btnKaydet);
                dlg.Controls.Add(btnIptal);
                dlg.AcceptButton = btnKaydet;
                dlg.CancelButton = btnIptal;

                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    _kullaniciServisi.KullaniciSifreGuncelle(kullaniciId, txtYeni.Text);
                    MessageBox.Show($"'{kullaniciAdi}' kullanıcısının şifresi güncellendi.",
                        "Şifre Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Şifre Güncellenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}