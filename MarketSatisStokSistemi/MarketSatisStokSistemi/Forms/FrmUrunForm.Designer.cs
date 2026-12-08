namespace MarketSatisStokSistemi.Forms
{
    partial class FrmUrunForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {

            this.lblBarkod = new System.Windows.Forms.Label();
            this.txtBarkod = new System.Windows.Forms.TextBox();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.lblStok = new System.Windows.Forms.Label();
            this.nudStok = new System.Windows.Forms.NumericUpDown();
            this.lblKritikStok = new System.Windows.Forms.Label();
            this.nudKritikStok = new System.Windows.Forms.NumericUpDown();
            this.lblKdv = new System.Windows.Forms.Label();
            this.txtKdv = new System.Windows.Forms.TextBox();
            this.lblSkt = new System.Windows.Forms.Label();
            this.dtpSkt = new System.Windows.Forms.DateTimePicker();
            this.lblGaranti = new System.Windows.Forms.Label();
            this.nudGaranti = new System.Windows.Forms.NumericUpDown();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKritikStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGaranti)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBarkod
            // 
            this.lblBarkod.AutoSize = true;
            this.lblBarkod.Location = new System.Drawing.Point(25, 23);
            this.lblBarkod.Name = "lblBarkod";
            this.lblBarkod.Size = new System.Drawing.Size(52, 17);
            this.lblBarkod.TabIndex = 0;
            this.lblBarkod.Text = "Barkod:";
            // 
            // txtBarkod
            // 
            this.txtBarkod.Location = new System.Drawing.Point(165, 20);
            this.txtBarkod.Name = "txtBarkod";
            this.txtBarkod.Size = new System.Drawing.Size(230, 24);
            this.txtBarkod.TabIndex = 1;
            // 
            // lblUrunAdi
            // 
            this.lblUrunAdi.AutoSize = true;
            this.lblUrunAdi.Location = new System.Drawing.Point(25, 63);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(62, 17);
            this.lblUrunAdi.TabIndex = 2;
            this.lblUrunAdi.Text = "Ürün Adı:";
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Location = new System.Drawing.Point(165, 60);
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.Size = new System.Drawing.Size(230, 24);
            this.txtUrunAdi.TabIndex = 3;
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new System.Drawing.Point(25, 103);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(60, 17);
            this.lblKategori.TabIndex = 4;
            this.lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(165, 100);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(230, 25);
            this.cmbKategori.TabIndex = 5;
            this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.CmbKategori_SelectedIndexChanged);
            // 
            // lblFiyat
            // 
            this.lblFiyat.AutoSize = true;
            this.lblFiyat.Location = new System.Drawing.Point(25, 143);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(96, 17);
            this.lblFiyat.TabIndex = 6;
            this.lblFiyat.Text = "Birim Fiyat (TL):";
            // 
            // txtFiyat
            // 
            this.txtFiyat.Location = new System.Drawing.Point(165, 140);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.Size = new System.Drawing.Size(230, 24);
            this.txtFiyat.TabIndex = 7;
            // 
            // lblStok
            // 
            this.lblStok.AutoSize = true;
            this.lblStok.Location = new System.Drawing.Point(25, 183);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(83, 17);
            this.lblStok.TabIndex = 8;
            this.lblStok.Text = "Stok Miktarı:";
            // 
            // nudStok
            // 
            this.nudStok.Location = new System.Drawing.Point(165, 180);
            this.nudStok.Maximum = 100000m;
            this.nudStok.Minimum = 0m;
            this.nudStok.Name = "nudStok";
            this.nudStok.Size = new System.Drawing.Size(230, 24);
            this.nudStok.TabIndex = 9;
            // 
            // lblKritikStok
            // 
            this.lblKritikStok.AutoSize = true;
            this.lblKritikStok.Location = new System.Drawing.Point(25, 223);
            this.lblKritikStok.Name = "lblKritikStok";
            this.lblKritikStok.Size = new System.Drawing.Size(70, 17);
            this.lblKritikStok.TabIndex = 10;
            this.lblKritikStok.Text = "Kritik Stok:";
            // 
            // nudKritikStok
            // 
            this.nudKritikStok.Location = new System.Drawing.Point(165, 220);
            this.nudKritikStok.Maximum = 10000m;
            this.nudKritikStok.Minimum = 0m;
            this.nudKritikStok.Name = "nudKritikStok";
            this.nudKritikStok.Size = new System.Drawing.Size(230, 24);
            this.nudKritikStok.TabIndex = 11;
            this.nudKritikStok.Value = 10m;
            // 
            // lblKdv
            // 
            this.lblKdv.AutoSize = true;
            this.lblKdv.Location = new System.Drawing.Point(25, 263);
            this.lblKdv.Name = "lblKdv";
            this.lblKdv.Size = new System.Drawing.Size(93, 17);
            this.lblKdv.TabIndex = 12;
            this.lblKdv.Text = "KDV Oranı (%):";
            // 
            // txtKdv
            // 
            this.txtKdv.Location = new System.Drawing.Point(165, 260);
            this.txtKdv.Name = "txtKdv";
            this.txtKdv.Size = new System.Drawing.Size(230, 24);
            this.txtKdv.TabIndex = 13;
            this.txtKdv.Text = "20";
            // 
            // lblSkt
            // 
            this.lblSkt.AutoSize = true;
            this.lblSkt.Location = new System.Drawing.Point(25, 303);
            this.lblSkt.Name = "lblSkt";
            this.lblSkt.Size = new System.Drawing.Size(129, 17);
            this.lblSkt.TabIndex = 14;
            this.lblSkt.Text = "Son Kullanma Tarihi:";
            // 
            // dtpSkt
            // 
            this.dtpSkt.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSkt.Location = new System.Drawing.Point(165, 300);
            this.dtpSkt.Name = "dtpSkt";
            this.dtpSkt.Size = new System.Drawing.Size(230, 24);
            this.dtpSkt.TabIndex = 15;
            // 
            // lblGaranti
            // 
            this.lblGaranti.AutoSize = true;
            this.lblGaranti.Location = new System.Drawing.Point(25, 343);
            this.lblGaranti.Name = "lblGaranti";
            this.lblGaranti.Size = new System.Drawing.Size(119, 17);
            this.lblGaranti.TabIndex = 16;
            this.lblGaranti.Text = "Garanti Süresi (Ay):";
            // 
            // nudGaranti
            // 
            this.nudGaranti.Location = new System.Drawing.Point(165, 340);
            this.nudGaranti.Maximum = 120m;
            this.nudGaranti.Minimum = 0m;
            this.nudGaranti.Name = "nudGaranti";
            this.nudGaranti.Size = new System.Drawing.Size(230, 24);
            this.nudGaranti.TabIndex = 17;
            this.nudGaranti.Value = 24m;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(165, 390);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(110, 36);
            this.btnKaydet.TabIndex = 18;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.BtnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.ForeColor = System.Drawing.Color.Black;
            this.btnIptal.Location = new System.Drawing.Point(285, 390);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(110, 36);
            this.btnIptal.TabIndex = 19;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.Click += new System.EventHandler(this.BtnIptal_Click);
            // 
            // FrmUrunForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(424, 461);
            this.Controls.Add(this.lblBarkod);
            this.Controls.Add(this.txtBarkod);
            this.Controls.Add(this.lblUrunAdi);
            this.Controls.Add(this.txtUrunAdi);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.lblFiyat);
            this.Controls.Add(this.txtFiyat);
            this.Controls.Add(this.lblStok);
            this.Controls.Add(this.nudStok);
            this.Controls.Add(this.lblKritikStok);
            this.Controls.Add(this.nudKritikStok);
            this.Controls.Add(this.lblKdv);
            this.Controls.Add(this.txtKdv);
            this.Controls.Add(this.lblSkt);
            this.Controls.Add(this.dtpSkt);
            this.Controls.Add(this.lblGaranti);
            this.Controls.Add(this.nudGaranti);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmUrunForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni Ürün Ekle";
            this.Load += new System.EventHandler(this.FrmUrunForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudKritikStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGaranti)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBarkod;
        private System.Windows.Forms.TextBox txtBarkod;
        private System.Windows.Forms.Label lblUrunAdi;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.NumericUpDown nudStok;
        private System.Windows.Forms.Label lblKritikStok;
        private System.Windows.Forms.NumericUpDown nudKritikStok;
        private System.Windows.Forms.Label lblKdv;
        private System.Windows.Forms.TextBox txtKdv;
        private System.Windows.Forms.Label lblSkt;
        private System.Windows.Forms.DateTimePicker dtpSkt;
        private System.Windows.Forms.Label lblGaranti;
        private System.Windows.Forms.NumericUpDown nudGaranti;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
    }
}