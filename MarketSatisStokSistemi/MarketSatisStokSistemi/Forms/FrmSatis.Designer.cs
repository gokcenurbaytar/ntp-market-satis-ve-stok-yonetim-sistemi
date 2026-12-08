namespace MarketSatisStokSistemi.Forms
{
    partial class FrmSatis
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSatirCikar = new System.Windows.Forms.Button();
            this.btnSepeteEkle = new System.Windows.Forms.Button();
            this.nudAdet = new System.Windows.Forms.NumericUpDown();
            this.lblAdet = new System.Windows.Forms.Label();
            this.txtBarkod = new System.Windows.Forms.TextBox();
            this.lblBarkod = new System.Windows.Forms.Label();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.btnSatisiTamamla = new System.Windows.Forms.Button();
            this.cmbOdemeTuru = new System.Windows.Forms.ComboBox();
            this.lblOdemeTuru = new System.Windows.Forms.Label();
            this.lblGenelToplamDeger = new System.Windows.Forms.Label();
            this.lblGenelToplamBaslik = new System.Windows.Forms.Label();
            this.lblUygulananIndirim = new System.Windows.Forms.Label();
            this.btnKampanya10 = new System.Windows.Forms.Button();
            this.btnIndirimUygula = new System.Windows.Forms.Button();
            this.txtIndirim = new System.Windows.Forms.TextBox();
            this.lblIndirimBaslik = new System.Windows.Forms.Label();
            this.lblToplamKdvDeger = new System.Windows.Forms.Label();
            this.lblKdvBaslik = new System.Windows.Forms.Label();
            this.lblAraToplamDeger = new System.Windows.Forms.Label();
            this.lblAraToplamBaslik = new System.Windows.Forms.Label();
            this.lblOzetBaslik = new System.Windows.Forms.Label();
            this.pnlAltPolimorfik = new System.Windows.Forms.Panel();
            this.lstPolimorfikBilgi = new System.Windows.Forms.ListBox();
            this.lblPolimorfikBaslik = new System.Windows.Forms.Label();
            this.dgvSepet = new System.Windows.Forms.DataGridView();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).BeginInit();
            this.pnlSag.SuspendLayout();
            this.pnlAltPolimorfik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.pnlUst.Controls.Add(this.lblBarkod);
            this.pnlUst.Controls.Add(this.txtBarkod);
            this.pnlUst.Controls.Add(this.lblAdet);
            this.pnlUst.Controls.Add(this.nudAdet);
            this.pnlUst.Controls.Add(this.btnSepeteEkle);
            this.pnlUst.Controls.Add(this.btnSatirCikar);
            this.pnlUst.Controls.Add(this.btnTemizle);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1080, 68);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBarkod
            // 
            this.lblBarkod.AutoSize = true;
            this.lblBarkod.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBarkod.ForeColor = System.Drawing.Color.White;
            this.lblBarkod.Location = new System.Drawing.Point(16, 23);
            this.lblBarkod.Name = "lblBarkod";
            this.lblBarkod.Size = new System.Drawing.Size(58, 19);
            this.lblBarkod.TabIndex = 0;
            this.lblBarkod.Text = "Barkod:";
            // 
            // txtBarkod
            // 
            this.txtBarkod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBarkod.Location = new System.Drawing.Point(82, 20);
            this.txtBarkod.Name = "txtBarkod";
            this.txtBarkod.Size = new System.Drawing.Size(200, 25);
            this.txtBarkod.TabIndex = 1;
            this.txtBarkod.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtBarkod_KeyDown);
            // 
            // lblAdet
            // 
            this.lblAdet.AutoSize = true;
            this.lblAdet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAdet.ForeColor = System.Drawing.Color.White;
            this.lblAdet.Location = new System.Drawing.Point(296, 23);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Size = new System.Drawing.Size(43, 19);
            this.lblAdet.TabIndex = 2;
            this.lblAdet.Text = "Adet:";
            // 
            // nudAdet
            // 
            this.nudAdet.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudAdet.Location = new System.Drawing.Point(345, 20);
            this.nudAdet.Maximum = 1000m;
            this.nudAdet.Minimum = 1m;
            this.nudAdet.Name = "nudAdet";
            this.nudAdet.Size = new System.Drawing.Size(65, 25);
            this.nudAdet.TabIndex = 3;
            this.nudAdet.Value = 1m;
            // 
            // btnSepeteEkle
            // 
            this.btnSepeteEkle.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnSepeteEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSepeteEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSepeteEkle.ForeColor = System.Drawing.Color.White;
            this.btnSepeteEkle.Location = new System.Drawing.Point(425, 17);
            this.btnSepeteEkle.Name = "btnSepeteEkle";
            this.btnSepeteEkle.Size = new System.Drawing.Size(130, 32);
            this.btnSepeteEkle.TabIndex = 4;
            this.btnSepeteEkle.Text = "+ Sepete Ekle";
            this.btnSepeteEkle.UseVisualStyleBackColor = false;
            this.btnSepeteEkle.Click += new System.EventHandler(this.BtnSepeteEkle_Click);
            // 
            // btnSatirCikar
            // 
            this.btnSatirCikar.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnSatirCikar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatirCikar.ForeColor = System.Drawing.Color.White;
            this.btnSatirCikar.Location = new System.Drawing.Point(565, 17);
            this.btnSatirCikar.Name = "btnSatirCikar";
            this.btnSatirCikar.Size = new System.Drawing.Size(145, 32);
            this.btnSatirCikar.TabIndex = 5;
            this.btnSatirCikar.Text = "Seçili Satırı Çıkar";
            this.btnSatirCikar.UseVisualStyleBackColor = false;
            this.btnSatirCikar.Click += new System.EventHandler(this.BtnSatirCikar_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(720, 17);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(130, 32);
            this.btnTemizle.TabIndex = 6;
            this.btnTemizle.Text = "Sepeti Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
            // 
            // pnlSag
            // 
            this.pnlSag.BackColor = System.Drawing.Color.White;
            this.pnlSag.Controls.Add(this.lblOzetBaslik);
            this.pnlSag.Controls.Add(this.lblAraToplamBaslik);
            this.pnlSag.Controls.Add(this.lblAraToplamDeger);
            this.pnlSag.Controls.Add(this.lblKdvBaslik);
            this.pnlSag.Controls.Add(this.lblToplamKdvDeger);
            this.pnlSag.Controls.Add(this.lblIndirimBaslik);
            this.pnlSag.Controls.Add(this.txtIndirim);
            this.pnlSag.Controls.Add(this.btnIndirimUygula);
            this.pnlSag.Controls.Add(this.btnKampanya10);
            this.pnlSag.Controls.Add(this.lblUygulananIndirim);
            this.pnlSag.Controls.Add(this.lblGenelToplamBaslik);
            this.pnlSag.Controls.Add(this.lblGenelToplamDeger);
            this.pnlSag.Controls.Add(this.lblOdemeTuru);
            this.pnlSag.Controls.Add(this.cmbOdemeTuru);
            this.pnlSag.Controls.Add(this.btnSatisiTamamla);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSag.Location = new System.Drawing.Point(740, 68);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new System.Drawing.Size(340, 552);
            this.pnlSag.TabIndex = 1;
            // 
            // lblOzetBaslik
            // 
            this.lblOzetBaslik.AutoSize = true;
            this.lblOzetBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOzetBaslik.ForeColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.lblOzetBaslik.Location = new System.Drawing.Point(20, 18);
            this.lblOzetBaslik.Name = "lblOzetBaslik";
            this.lblOzetBaslik.Size = new System.Drawing.Size(96, 20);
            this.lblOzetBaslik.TabIndex = 0;
            this.lblOzetBaslik.Text = "SATIŞ ÖZETİ";
            // 
            // lblAraToplamBaslik
            // 
            this.lblAraToplamBaslik.AutoSize = true;
            this.lblAraToplamBaslik.Location = new System.Drawing.Point(20, 58);
            this.lblAraToplamBaslik.Name = "lblAraToplamBaslik";
            this.lblAraToplamBaslik.Size = new System.Drawing.Size(78, 17);
            this.lblAraToplamBaslik.TabIndex = 1;
            this.lblAraToplamBaslik.Text = "Ara Toplam:";
            // 
            // lblAraToplamDeger
            // 
            this.lblAraToplamDeger.AutoSize = true;
            this.lblAraToplamDeger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAraToplamDeger.Location = new System.Drawing.Point(175, 56);
            this.lblAraToplamDeger.Name = "lblAraToplamDeger";
            this.lblAraToplamDeger.Size = new System.Drawing.Size(55, 19);
            this.lblAraToplamDeger.TabIndex = 2;
            this.lblAraToplamDeger.Text = "0,00 TL";
            // 
            // lblKdvBaslik
            // 
            this.lblKdvBaslik.AutoSize = true;
            this.lblKdvBaslik.Location = new System.Drawing.Point(20, 92);
            this.lblKdvBaslik.Name = "lblKdvBaslik";
            this.lblKdvBaslik.Size = new System.Drawing.Size(83, 17);
            this.lblKdvBaslik.TabIndex = 3;
            this.lblKdvBaslik.Text = "Toplam KDV:";
            // 
            // lblToplamKdvDeger
            // 
            this.lblToplamKdvDeger.AutoSize = true;
            this.lblToplamKdvDeger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblToplamKdvDeger.Location = new System.Drawing.Point(175, 90);
            this.lblToplamKdvDeger.Name = "lblToplamKdvDeger";
            this.lblToplamKdvDeger.Size = new System.Drawing.Size(55, 19);
            this.lblToplamKdvDeger.TabIndex = 4;
            this.lblToplamKdvDeger.Text = "0,00 TL";
            // 
            // lblIndirimBaslik
            // 
            this.lblIndirimBaslik.AutoSize = true;
            this.lblIndirimBaslik.Location = new System.Drawing.Point(20, 132);
            this.lblIndirimBaslik.Name = "lblIndirimBaslik";
            this.lblIndirimBaslik.Size = new System.Drawing.Size(76, 17);
            this.lblIndirimBaslik.TabIndex = 5;
            this.lblIndirimBaslik.Text = "İndirim (TL):";
            // 
            // txtIndirim
            // 
            this.txtIndirim.Location = new System.Drawing.Point(102, 129);
            this.txtIndirim.Name = "txtIndirim";
            this.txtIndirim.Size = new System.Drawing.Size(60, 24);
            this.txtIndirim.TabIndex = 6;
            this.txtIndirim.Text = "0";
            // 
            // btnIndirimUygula
            // 
            this.btnIndirimUygula.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnIndirimUygula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIndirimUygula.Location = new System.Drawing.Point(168, 127);
            this.btnIndirimUygula.Name = "btnIndirimUygula";
            this.btnIndirimUygula.Size = new System.Drawing.Size(62, 28);
            this.btnIndirimUygula.TabIndex = 7;
            this.btnIndirimUygula.Text = "Uygula";
            this.btnIndirimUygula.UseVisualStyleBackColor = false;
            this.btnIndirimUygula.Click += new System.EventHandler(this.BtnIndirimUygula_Click);
            // 
            // btnKampanya10
            // 
            this.btnKampanya10.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnKampanya10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKampanya10.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnKampanya10.ForeColor = System.Drawing.Color.White;
            this.btnKampanya10.Location = new System.Drawing.Point(235, 127);
            this.btnKampanya10.Name = "btnKampanya10";
            this.btnKampanya10.Size = new System.Drawing.Size(90, 28);
            this.btnKampanya10.TabIndex = 8;
            this.btnKampanya10.Text = "%10 Kampanya";
            this.btnKampanya10.UseVisualStyleBackColor = false;
            this.btnKampanya10.Click += new System.EventHandler(this.BtnKampanya10_Click);
            // 
            // lblUygulananIndirim
            // 
            this.lblUygulananIndirim.AutoSize = true;
            this.lblUygulananIndirim.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblUygulananIndirim.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblUygulananIndirim.Location = new System.Drawing.Point(20, 163);
            this.lblUygulananIndirim.Name = "lblUygulananIndirim";
            this.lblUygulananIndirim.Size = new System.Drawing.Size(149, 15);
            this.lblUygulananIndirim.TabIndex = 9;
            this.lblUygulananIndirim.Text = "Uygulanan İndirim: 0,00 TL";
            // 
            // lblGenelToplamBaslik
            // 
            this.lblGenelToplamBaslik.AutoSize = true;
            this.lblGenelToplamBaslik.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGenelToplamBaslik.Location = new System.Drawing.Point(20, 200);
            this.lblGenelToplamBaslik.Name = "lblGenelToplamBaslik";
            this.lblGenelToplamBaslik.Size = new System.Drawing.Size(121, 19);
            this.lblGenelToplamBaslik.TabIndex = 10;
            this.lblGenelToplamBaslik.Text = "GENEL TOPLAM:";
            // 
            // lblGenelToplamDeger
            // 
            this.lblGenelToplamDeger.AutoSize = true;
            this.lblGenelToplamDeger.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblGenelToplamDeger.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblGenelToplamDeger.Location = new System.Drawing.Point(20, 226);
            this.lblGenelToplamDeger.Name = "lblGenelToplamDeger";
            this.lblGenelToplamDeger.Size = new System.Drawing.Size(96, 32);
            this.lblGenelToplamDeger.TabIndex = 11;
            this.lblGenelToplamDeger.Text = "0,00 TL";
            // 
            // lblOdemeTuru
            // 
            this.lblOdemeTuru.AutoSize = true;
            this.lblOdemeTuru.Location = new System.Drawing.Point(20, 285);
            this.lblOdemeTuru.Name = "lblOdemeTuru";
            this.lblOdemeTuru.Size = new System.Drawing.Size(85, 17);
            this.lblOdemeTuru.TabIndex = 12;
            this.lblOdemeTuru.Text = "Ödeme Türü:";
            // 
            // cmbOdemeTuru
            // 
            this.cmbOdemeTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeTuru.FormattingEnabled = true;
            this.cmbOdemeTuru.Items.AddRange(new object[] {
            "Nakit",
            "Kredi Kartı"});
            this.cmbOdemeTuru.Location = new System.Drawing.Point(20, 310);
            this.cmbOdemeTuru.Name = "cmbOdemeTuru";
            this.cmbOdemeTuru.Size = new System.Drawing.Size(300, 25);
            this.cmbOdemeTuru.TabIndex = 13;
            // 
            // btnSatisiTamamla
            // 
            this.btnSatisiTamamla.BackColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.btnSatisiTamamla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatisiTamamla.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSatisiTamamla.ForeColor = System.Drawing.Color.White;
            this.btnSatisiTamamla.Location = new System.Drawing.Point(20, 365);
            this.btnSatisiTamamla.Name = "btnSatisiTamamla";
            this.btnSatisiTamamla.Size = new System.Drawing.Size(300, 48);
            this.btnSatisiTamamla.TabIndex = 14;
            this.btnSatisiTamamla.Text = "SATIŞI TAMAMLA && FİŞ ÖNİZLE";
            this.btnSatisiTamamla.UseVisualStyleBackColor = false;
            this.btnSatisiTamamla.Click += new System.EventHandler(this.BtnSatisiTamamla_Click);
            // 
            // pnlAltPolimorfik
            // 
            this.pnlAltPolimorfik.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlAltPolimorfik.Controls.Add(this.lblPolimorfikBaslik);
            this.pnlAltPolimorfik.Controls.Add(this.lstPolimorfikBilgi);
            this.pnlAltPolimorfik.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAltPolimorfik.Location = new System.Drawing.Point(0, 485);
            this.pnlAltPolimorfik.Name = "pnlAltPolimorfik";
            this.pnlAltPolimorfik.Size = new System.Drawing.Size(740, 135);
            this.pnlAltPolimorfik.TabIndex = 2;
            // 
            // lblPolimorfikBaslik
            // 
            this.lblPolimorfikBaslik.AutoSize = true;
            this.lblPolimorfikBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPolimorfikBaslik.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblPolimorfikBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblPolimorfikBaslik.Name = "lblPolimorfikBaslik";
            this.lblPolimorfikBaslik.Size = new System.Drawing.Size(374, 15);
            this.lblPolimorfikBaslik.TabIndex = 0;
            this.lblPolimorfikBaslik.Text = "Polimorfik Ürün Bilgileri (Gida / Temizlik / Elektronik — BilgiYaz()):";
            // 
            // lstPolimorfikBilgi
            // 
            this.lstPolimorfikBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstPolimorfikBilgi.FormattingEnabled = true;
            this.lstPolimorfikBilgi.ItemHeight = 17;
            this.lstPolimorfikBilgi.Location = new System.Drawing.Point(12, 30);
            this.lstPolimorfikBilgi.Name = "lstPolimorfikBilgi";
            this.lstPolimorfikBilgi.Size = new System.Drawing.Size(715, 89);
            this.lstPolimorfikBilgi.TabIndex = 1;
            // 
            // dgvSepet
            // 
            this.dgvSepet.AllowUserToAddRows = false;
            this.dgvSepet.AllowUserToDeleteRows = false;
            this.dgvSepet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSepet.BackgroundColor = System.Drawing.Color.White;
            this.dgvSepet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSepet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSepet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSepet.Location = new System.Drawing.Point(0, 68);
            this.dgvSepet.MultiSelect = false;
            this.dgvSepet.Name = "dgvSepet";
            this.dgvSepet.ReadOnly = true;
            this.dgvSepet.RowHeadersVisible = false;
            this.dgvSepet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSepet.Size = new System.Drawing.Size(740, 417);
            this.dgvSepet.TabIndex = 3;
            // 
            // FrmSatis
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1080, 620);
            this.Controls.Add(this.dgvSepet);
            this.Controls.Add(this.pnlAltPolimorfik);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlUst);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FrmSatis";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Market Satış ve Stok Sistemi — Kasa / Satış Ekranı";
            this.Load += new System.EventHandler(this.FrmSatis_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).EndInit();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            this.pnlAltPolimorfik.ResumeLayout(false);
            this.pnlAltPolimorfik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBarkod;
        private System.Windows.Forms.TextBox txtBarkod;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.NumericUpDown nudAdet;
        private System.Windows.Forms.Button btnSepeteEkle;
        private System.Windows.Forms.Button btnSatirCikar;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Label lblOzetBaslik;
        private System.Windows.Forms.Label lblAraToplamBaslik;
        private System.Windows.Forms.Label lblAraToplamDeger;
        private System.Windows.Forms.Label lblKdvBaslik;
        private System.Windows.Forms.Label lblToplamKdvDeger;
        private System.Windows.Forms.Label lblIndirimBaslik;
        private System.Windows.Forms.TextBox txtIndirim;
        private System.Windows.Forms.Button btnIndirimUygula;
        private System.Windows.Forms.Button btnKampanya10;
        private System.Windows.Forms.Label lblUygulananIndirim;
        private System.Windows.Forms.Label lblGenelToplamBaslik;
        private System.Windows.Forms.Label lblGenelToplamDeger;
        private System.Windows.Forms.Label lblOdemeTuru;
        private System.Windows.Forms.ComboBox cmbOdemeTuru;
        private System.Windows.Forms.Button btnSatisiTamamla;
        private System.Windows.Forms.Panel pnlAltPolimorfik;
        private System.Windows.Forms.Label lblPolimorfikBaslik;
        private System.Windows.Forms.ListBox lstPolimorfikBilgi;
        private System.Windows.Forms.DataGridView dgvSepet;
    }
}