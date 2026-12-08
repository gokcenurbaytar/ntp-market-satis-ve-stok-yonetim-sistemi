namespace MarketSatisStokSistemi.Forms
{
    partial class FrmUrunYonetim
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
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnSatisEkrani = new System.Windows.Forms.Button();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.btnTumu = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.txtBarkodAra = new System.Windows.Forms.TextBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.lblDurum = new System.Windows.Forms.Label();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.pnlUst.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.pnlUst.Controls.Add(this.lblAra);
            this.pnlUst.Controls.Add(this.txtBarkodAra);
            this.pnlUst.Controls.Add(this.btnAra);
            this.pnlUst.Controls.Add(this.btnTumu);
            // 
            // btnSatisEkrani
            // 
            this.btnSatisEkrani.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSatisEkrani.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnSatisEkrani.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatisEkrani.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSatisEkrani.ForeColor = System.Drawing.Color.White;
            this.btnSatisEkrani.Location = new System.Drawing.Point(842, 13);
            this.btnSatisEkrani.Name = "btnSatisEkrani";
            this.btnSatisEkrani.Size = new System.Drawing.Size(185, 34);
            this.btnSatisEkrani.TabIndex = 4;
            this.btnSatisEkrani.Text = "Satış / Kasa Ekranı";
            this.btnSatisEkrani.UseVisualStyleBackColor = false;
            this.btnSatisEkrani.Click += new System.EventHandler(this.BtnSatisEkrani_Click);
            this.pnlUst.Controls.Add(this.btnSatisEkrani);
            this.pnlUst.Controls.Add(this.btnRaporlar);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Padding = new System.Windows.Forms.Padding(15, 14, 15, 10);
            this.pnlUst.Size = new System.Drawing.Size(1044, 62);
            this.pnlUst.TabIndex = 0;
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRaporlar.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRaporlar.ForeColor = System.Drawing.Color.White;
            this.btnRaporlar.Location = new System.Drawing.Point(664, 13);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(168, 34);
            this.btnRaporlar.TabIndex = 5;
            this.btnRaporlar.Text = "Raporlar && Stok Uyarı";
            this.btnRaporlar.UseVisualStyleBackColor = false;
            this.btnRaporlar.Click += new System.EventHandler(this.BtnRaporlar_Click);
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAra.ForeColor = System.Drawing.Color.White;
            this.lblAra.Location = new System.Drawing.Point(16, 19);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(107, 19);
            this.lblAra.TabIndex = 0;
            this.lblAra.Text = "Barkod ile Ara:";
            // 
            // txtBarkodAra
            // 
            this.txtBarkodAra.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBarkodAra.Location = new System.Drawing.Point(135, 16);
            this.txtBarkodAra.Name = "txtBarkodAra";
            this.txtBarkodAra.Size = new System.Drawing.Size(240, 25);
            this.txtBarkodAra.TabIndex = 1;
            this.txtBarkodAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtBarkodAra_KeyDown);
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(385, 15);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(90, 30);
            this.btnAra.TabIndex = 2;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.BtnAra_Click);
            // 
            // btnTumu
            // 
            this.btnTumu.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnTumu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTumu.ForeColor = System.Drawing.Color.White;
            this.btnTumu.Location = new System.Drawing.Point(485, 15);
            this.btnTumu.Name = "btnTumu";
            this.btnTumu.Size = new System.Drawing.Size(125, 30);
            this.btnTumu.TabIndex = 3;
            this.btnTumu.Text = "Tümünü Göster";
            this.btnTumu.UseVisualStyleBackColor = false;
            this.btnTumu.Click += new System.EventHandler(this.BtnTumu_Click);
            // 
            // pnlAlt
            // 
            this.pnlAlt.BackColor = System.Drawing.Color.White;
            this.pnlAlt.Controls.Add(this.btnEkle);
            this.pnlAlt.Controls.Add(this.btnGuncelle);
            this.pnlAlt.Controls.Add(this.btnSil);
            this.pnlAlt.Controls.Add(this.lblDurum);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 519);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(1044, 62);
            this.pnlAlt.TabIndex = 1;
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(16, 13);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(150, 36);
            this.btnEkle.TabIndex = 0;
            this.btnEkle.Text = "+ Yeni Ürün Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.BtnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(176, 13);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(165, 36);
            this.btnGuncelle.TabIndex = 1;
            this.btnGuncelle.Text = "Seçili Ürünü Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.BtnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(351, 13);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(140, 36);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "Seçili Ürünü Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.BtnSil_Click);
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDurum.Location = new System.Drawing.Point(520, 22);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(165, 17);
            this.lblDurum.TabIndex = 3;
            this.lblDurum.Text = "Toplam Listelenen Ürün: 0";
            // 
            // dgvUrunler
            // 
            this.dgvUrunler.AllowUserToAddRows = false;
            this.dgvUrunler.AllowUserToDeleteRows = false;
            this.dgvUrunler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUrunler.BackgroundColor = System.Drawing.Color.White;
            this.dgvUrunler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUrunler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUrunler.Location = new System.Drawing.Point(0, 62);
            this.dgvUrunler.MultiSelect = false;
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.ReadOnly = true;
            this.dgvUrunler.RowHeadersVisible = false;
            this.dgvUrunler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUrunler.Size = new System.Drawing.Size(1044, 457);
            this.dgvUrunler.TabIndex = 2;
            this.dgvUrunler.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvUrunler_CellFormatting);
            // 
            // FrmUrunYonetim
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1044, 581);
            this.Controls.Add(this.dgvUrunler);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlAlt);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FrmUrunYonetim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Market Satış ve Stok Sistemi — Ürün Yönetimi";
            this.Load += new System.EventHandler(this.FrmUrunYonetim_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtBarkodAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnTumu;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.DataGridView dgvUrunler;
        private System.Windows.Forms.Button btnSatisEkrani;
        private System.Windows.Forms.Button btnRaporlar;

    }
}