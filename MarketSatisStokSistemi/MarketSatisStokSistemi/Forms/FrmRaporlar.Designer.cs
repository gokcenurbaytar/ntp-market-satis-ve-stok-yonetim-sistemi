namespace MarketSatisStokSistemi.Forms
{
    partial class FrmRaporlar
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
            this.btnAiSekmeyeGit = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlOzetKartlar = new System.Windows.Forms.Panel();
            this.pnlKartSkt = new System.Windows.Forms.Panel();
            this.lblKartSktDeger = new System.Windows.Forms.Label();
            this.lblKartSktBaslik = new System.Windows.Forms.Label();
            this.pnlKartKritik = new System.Windows.Forms.Panel();
            this.lblKartKritikDeger = new System.Windows.Forms.Label();
            this.lblKartKritikBaslik = new System.Windows.Forms.Label();
            this.pnlKartSatisSayisi = new System.Windows.Forms.Panel();
            this.lblKartSatisDeger = new System.Windows.Forms.Label();
            this.lblKartSatisBaslik = new System.Windows.Forms.Label();
            this.pnlKartCiro = new System.Windows.Forms.Panel();
            this.lblKartCiroDeger = new System.Windows.Forms.Label();
            this.lblKartCiroBaslik = new System.Windows.Forms.Label();
            this.tabRaporlar = new System.Windows.Forms.TabControl();
            this.tpKritikStok = new System.Windows.Forms.TabPage();
            this.dgvKritikStok = new System.Windows.Forms.DataGridView();
            this.pnlStokGiris = new System.Windows.Forms.Panel();
            this.btnHizliStokEkle = new System.Windows.Forms.Button();
            this.nudStokEkleMiktar = new System.Windows.Forms.NumericUpDown();
            this.lblStokEkleBilgi = new System.Windows.Forms.Label();
            this.tpEnCokSatanlar = new System.Windows.Forms.TabPage();
            this.dgvEnCokSatanlar = new System.Windows.Forms.DataGridView();
            this.tpSatisGecmisi = new System.Windows.Forms.TabPage();
            this.dgvSatislar = new System.Windows.Forms.DataGridView();
            this.pnlFisDetay = new System.Windows.Forms.Panel();
            this.dgvSatisKalemleri = new System.Windows.Forms.DataGridView();
            this.lblFisDetayBaslik = new System.Windows.Forms.Label();
            this.pnlSatisFiltre = new System.Windows.Forms.Panel();
            this.btnTumSatislar = new System.Windows.Forms.Button();
            this.btnSatisFiltrele = new System.Windows.Forms.Button();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblBitis = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.tpStokHareketleri = new System.Windows.Forms.TabPage();
            this.dgvStokHareketleri = new System.Windows.Forms.DataGridView();
            this.tpYapayZeka = new System.Windows.Forms.TabPage();
            this.txtAiSonuc = new System.Windows.Forms.TextBox();
            this.pnlAiUst = new System.Windows.Forms.Panel();
            this.btnAiRaporKaydet = new System.Windows.Forms.Button();
            this.btnAiAnalizEt = new System.Windows.Forms.Button();
            this.txtApiKey = new System.Windows.Forms.TextBox();
            this.lblApiKey = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.pnlOzetKartlar.SuspendLayout();
            this.pnlKartSkt.SuspendLayout();
            this.pnlKartKritik.SuspendLayout();
            this.pnlKartSatisSayisi.SuspendLayout();
            this.pnlKartCiro.SuspendLayout();
            this.tabRaporlar.SuspendLayout();
            this.tpKritikStok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKritikStok)).BeginInit();
            this.pnlStokGiris.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStokEkleMiktar)).BeginInit();
            this.tpEnCokSatanlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCokSatanlar)).BeginInit();
            this.tpSatisGecmisi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).BeginInit();
            this.pnlFisDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisKalemleri)).BeginInit();
            this.pnlSatisFiltre.SuspendLayout();
            this.tpStokHareketleri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokHareketleri)).BeginInit();
            this.tpYapayZeka.SuspendLayout();
            this.pnlAiUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.btnAiSekmeyeGit);
            this.pnlUst.Controls.Add(this.btnYenile);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1080, 62);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(16, 19);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(344, 21);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Raporlar, Satış Geçmişi ve Stok Uyarıları";
            // 
            // btnAiSekmeyeGit
            // 
            this.btnAiSekmeyeGit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAiSekmeyeGit.BackColor = System.Drawing.Color.FromArgb(109, 40, 217);
            this.btnAiSekmeyeGit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAiSekmeyeGit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAiSekmeyeGit.ForeColor = System.Drawing.Color.White;
            this.btnAiSekmeyeGit.Location = new System.Drawing.Point(715, 14);
            this.btnAiSekmeyeGit.Name = "btnAiSekmeyeGit";
            this.btnAiSekmeyeGit.Size = new System.Drawing.Size(190, 34);
            this.btnAiSekmeyeGit.TabIndex = 1;
            this.btnAiSekmeyeGit.Text = "Yapay Zeka (AI) Analizi";
            this.btnAiSekmeyeGit.UseVisualStyleBackColor = false;
            this.btnAiSekmeyeGit.Click += new System.EventHandler(this.BtnAiSekmeyeGit_Click);
            // 
            // btnYenile
            // 
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(915, 14);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(145, 34);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Verileri Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.BtnYenile_Click);
            // 
            // pnlOzetKartlar
            // 
            this.pnlOzetKartlar.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlOzetKartlar.Controls.Add(this.pnlKartCiro);
            this.pnlOzetKartlar.Controls.Add(this.pnlKartSatisSayisi);
            this.pnlOzetKartlar.Controls.Add(this.pnlKartKritik);
            this.pnlOzetKartlar.Controls.Add(this.pnlKartSkt);
            this.pnlOzetKartlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOzetKartlar.Location = new System.Drawing.Point(0, 62);
            this.pnlOzetKartlar.Name = "pnlOzetKartlar";
            this.pnlOzetKartlar.Size = new System.Drawing.Size(1080, 84);
            this.pnlOzetKartlar.TabIndex = 1;
            // 
            // pnlKartCiro
            // 
            this.pnlKartCiro.BackColor = System.Drawing.Color.White;
            this.pnlKartCiro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartCiro.Controls.Add(this.lblKartCiroBaslik);
            this.pnlKartCiro.Controls.Add(this.lblKartCiroDeger);
            this.pnlKartCiro.Location = new System.Drawing.Point(16, 11);
            this.pnlKartCiro.Name = "pnlKartCiro";
            this.pnlKartCiro.Size = new System.Drawing.Size(250, 62);
            this.pnlKartCiro.TabIndex = 0;
            // 
            // lblKartCiroBaslik
            // 
            this.lblKartCiroBaslik.AutoSize = true;
            this.lblKartCiroBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKartCiroBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKartCiroBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblKartCiroBaslik.Name = "lblKartCiroBaslik";
            this.lblKartCiroBaslik.Size = new System.Drawing.Size(118, 15);
            this.lblKartCiroBaslik.TabIndex = 0;
            this.lblKartCiroBaslik.Text = "Bugünkü Toplam Ciro";
            // 
            // lblKartCiroDeger
            // 
            this.lblKartCiroDeger.AutoSize = true;
            this.lblKartCiroDeger.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblKartCiroDeger.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblKartCiroDeger.Location = new System.Drawing.Point(12, 27);
            this.lblKartCiroDeger.Name = "lblKartCiroDeger";
            this.lblKartCiroDeger.Size = new System.Drawing.Size(72, 25);
            this.lblKartCiroDeger.TabIndex = 1;
            this.lblKartCiroDeger.Text = "0,00 TL";
            // 
            // pnlKartSatisSayisi
            // 
            this.pnlKartSatisSayisi.BackColor = System.Drawing.Color.White;
            this.pnlKartSatisSayisi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartSatisSayisi.Controls.Add(this.lblKartSatisBaslik);
            this.pnlKartSatisSayisi.Controls.Add(this.lblKartSatisDeger);
            this.pnlKartSatisSayisi.Location = new System.Drawing.Point(282, 11);
            this.pnlKartSatisSayisi.Name = "pnlKartSatisSayisi";
            this.pnlKartSatisSayisi.Size = new System.Drawing.Size(250, 62);
            this.pnlKartSatisSayisi.TabIndex = 1;
            // 
            // lblKartSatisBaslik
            // 
            this.lblKartSatisBaslik.AutoSize = true;
            this.lblKartSatisBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKartSatisBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKartSatisBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblKartSatisBaslik.Name = "lblKartSatisBaslik";
            this.lblKartSatisBaslik.Size = new System.Drawing.Size(96, 15);
            this.lblKartSatisBaslik.TabIndex = 0;
            this.lblKartSatisBaslik.Text = "Toplam Satış Fişi";
            // 
            // lblKartSatisDeger
            // 
            this.lblKartSatisDeger.AutoSize = true;
            this.lblKartSatisDeger.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblKartSatisDeger.ForeColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.lblKartSatisDeger.Location = new System.Drawing.Point(12, 27);
            this.lblKartSatisDeger.Name = "lblKartSatisDeger";
            this.lblKartSatisDeger.Size = new System.Drawing.Size(67, 25);
            this.lblKartSatisDeger.TabIndex = 1;
            this.lblKartSatisDeger.Text = "0 Adet";
            // 
            // pnlKartKritik
            // 
            this.pnlKartKritik.BackColor = System.Drawing.Color.White;
            this.pnlKartKritik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartKritik.Controls.Add(this.lblKartKritikBaslik);
            this.pnlKartKritik.Controls.Add(this.lblKartKritikDeger);
            this.pnlKartKritik.Location = new System.Drawing.Point(548, 11);
            this.pnlKartKritik.Name = "pnlKartKritik";
            this.pnlKartKritik.Size = new System.Drawing.Size(250, 62);
            this.pnlKartKritik.TabIndex = 2;
            // 
            // lblKartKritikBaslik
            // 
            this.lblKartKritikBaslik.AutoSize = true;
            this.lblKartKritikBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKartKritikBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKartKritikBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblKartKritikBaslik.Name = "lblKartKritikBaslik";
            this.lblKartKritikBaslik.Size = new System.Drawing.Size(123, 15);
            this.lblKartKritikBaslik.TabIndex = 0;
            this.lblKartKritikBaslik.Text = "Kritik Stoktaki Ürünler";
            // 
            // lblKartKritikDeger
            // 
            this.lblKartKritikDeger.AutoSize = true;
            this.lblKartKritikDeger.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblKartKritikDeger.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblKartKritikDeger.Location = new System.Drawing.Point(12, 27);
            this.lblKartKritikDeger.Name = "lblKartKritikDeger";
            this.lblKartKritikDeger.Size = new System.Drawing.Size(66, 25);
            this.lblKartKritikDeger.TabIndex = 1;
            this.lblKartKritikDeger.Text = "0 Ürün";
            // 
            // pnlKartSkt
            // 
            this.pnlKartSkt.BackColor = System.Drawing.Color.White;
            this.pnlKartSkt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartSkt.Controls.Add(this.lblKartSktBaslik);
            this.pnlKartSkt.Controls.Add(this.lblKartSktDeger);
            this.pnlKartSkt.Location = new System.Drawing.Point(814, 11);
            this.pnlKartSkt.Name = "pnlKartSkt";
            this.pnlKartSkt.Size = new System.Drawing.Size(250, 62);
            this.pnlKartSkt.TabIndex = 3;
            // 
            // lblKartSktBaslik
            // 
            this.lblKartSktBaslik.AutoSize = true;
            this.lblKartSktBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKartSktBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKartSktBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblKartSktBaslik.Name = "lblKartSktBaslik";
            this.lblKartSktBaslik.Size = new System.Drawing.Size(166, 15);
            this.lblKartSktBaslik.TabIndex = 0;
            this.lblKartSktBaslik.Text = "SKT Yaklaşan / Geçen (7 Gün)";
            // 
            // lblKartSktDeger
            // 
            this.lblKartSktDeger.AutoSize = true;
            this.lblKartSktDeger.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblKartSktDeger.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblKartSktDeger.Location = new System.Drawing.Point(12, 27);
            this.lblKartSktDeger.Name = "lblKartSktDeger";
            this.lblKartSktDeger.Size = new System.Drawing.Size(66, 25);
            this.lblKartSktDeger.TabIndex = 1;
            this.lblKartSktDeger.Text = "0 Ürün";
            // 
            // tabRaporlar
            // 
            this.tabRaporlar.Controls.Add(this.tpKritikStok);
            this.tabRaporlar.Controls.Add(this.tpEnCokSatanlar);
            this.tabRaporlar.Controls.Add(this.tpSatisGecmisi);
            this.tabRaporlar.Controls.Add(this.tpStokHareketleri);
            this.tabRaporlar.Controls.Add(this.tpYapayZeka);
            this.tabRaporlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabRaporlar.Location = new System.Drawing.Point(0, 146);
            this.tabRaporlar.Name = "tabRaporlar";
            this.tabRaporlar.SelectedIndex = 0;
            this.tabRaporlar.Size = new System.Drawing.Size(1080, 504);
            this.tabRaporlar.TabIndex = 2;
            // 
            // tpKritikStok
            // 
            this.tpKritikStok.BackColor = System.Drawing.Color.White;
            this.tpKritikStok.Controls.Add(this.dgvKritikStok);
            this.tpKritikStok.Controls.Add(this.pnlStokGiris);
            this.tpKritikStok.Location = new System.Drawing.Point(4, 26);
            this.tpKritikStok.Name = "tpKritikStok";
            this.tpKritikStok.Padding = new System.Windows.Forms.Padding(3);
            this.tpKritikStok.Size = new System.Drawing.Size(1072, 474);
            this.tpKritikStok.TabIndex = 0;
            this.tpKritikStok.Text = "Kritik Stok ve SKT Uyarıları";
            // 
            // pnlStokGiris
            // 
            this.pnlStokGiris.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlStokGiris.Controls.Add(this.lblStokEkleBilgi);
            this.pnlStokGiris.Controls.Add(this.nudStokEkleMiktar);
            this.pnlStokGiris.Controls.Add(this.btnHizliStokEkle);
            this.pnlStokGiris.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStokGiris.Location = new System.Drawing.Point(3, 3);
            this.pnlStokGiris.Name = "pnlStokGiris";
            this.pnlStokGiris.Size = new System.Drawing.Size(1066, 52);
            this.pnlStokGiris.TabIndex = 0;
            // 
            // lblStokEkleBilgi
            // 
            this.lblStokEkleBilgi.AutoSize = true;
            this.lblStokEkleBilgi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStokEkleBilgi.Location = new System.Drawing.Point(14, 17);
            this.lblStokEkleBilgi.Name = "lblStokEkleBilgi";
            this.lblStokEkleBilgi.Size = new System.Drawing.Size(232, 17);
            this.lblStokEkleBilgi.TabIndex = 0;
            this.lblStokEkleBilgi.Text = "Seçili Ürüne Hızlı Stok Girişi (Adet):";
            // 
            // nudStokEkleMiktar
            // 
            this.nudStokEkleMiktar.Location = new System.Drawing.Point(258, 14);
            this.nudStokEkleMiktar.Maximum = 10000m;
            this.nudStokEkleMiktar.Minimum = 1m;
            this.nudStokEkleMiktar.Name = "nudStokEkleMiktar";
            this.nudStokEkleMiktar.Size = new System.Drawing.Size(85, 24);
            this.nudStokEkleMiktar.TabIndex = 1;
            this.nudStokEkleMiktar.Value = 10m;
            // 
            // btnHizliStokEkle
            // 
            this.btnHizliStokEkle.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnHizliStokEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHizliStokEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHizliStokEkle.ForeColor = System.Drawing.Color.White;
            this.btnHizliStokEkle.Location = new System.Drawing.Point(355, 11);
            this.btnHizliStokEkle.Name = "btnHizliStokEkle";
            this.btnHizliStokEkle.Size = new System.Drawing.Size(155, 30);
            this.btnHizliStokEkle.TabIndex = 2;
            this.btnHizliStokEkle.Text = "+ Stok Girişi Yap";
            this.btnHizliStokEkle.UseVisualStyleBackColor = false;
            this.btnHizliStokEkle.Click += new System.EventHandler(this.BtnHizliStokEkle_Click);
            // 
            // dgvKritikStok
            // 
            this.dgvKritikStok.AllowUserToAddRows = false;
            this.dgvKritikStok.AllowUserToDeleteRows = false;
            this.dgvKritikStok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKritikStok.BackgroundColor = System.Drawing.Color.White;
            this.dgvKritikStok.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvKritikStok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKritikStok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKritikStok.Location = new System.Drawing.Point(3, 55);
            this.dgvKritikStok.MultiSelect = false;
            this.dgvKritikStok.Name = "dgvKritikStok";
            this.dgvKritikStok.ReadOnly = true;
            this.dgvKritikStok.RowHeadersVisible = false;
            this.dgvKritikStok.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKritikStok.Size = new System.Drawing.Size(1066, 416);
            this.dgvKritikStok.TabIndex = 1;
            // 
            // tpEnCokSatanlar
            // 
            this.tpEnCokSatanlar.BackColor = System.Drawing.Color.White;
            this.tpEnCokSatanlar.Controls.Add(this.dgvEnCokSatanlar);
            this.tpEnCokSatanlar.Location = new System.Drawing.Point(4, 26);
            this.tpEnCokSatanlar.Name = "tpEnCokSatanlar";
            this.tpEnCokSatanlar.Padding = new System.Windows.Forms.Padding(3);
            this.tpEnCokSatanlar.Size = new System.Drawing.Size(1072, 474);
            this.tpEnCokSatanlar.TabIndex = 3;
            this.tpEnCokSatanlar.Text = "En Çok Satan Ürünler";
            // 
            // dgvEnCokSatanlar
            // 
            this.dgvEnCokSatanlar.AllowUserToAddRows = false;
            this.dgvEnCokSatanlar.AllowUserToDeleteRows = false;
            this.dgvEnCokSatanlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnCokSatanlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvEnCokSatanlar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEnCokSatanlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEnCokSatanlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEnCokSatanlar.Location = new System.Drawing.Point(3, 3);
            this.dgvEnCokSatanlar.MultiSelect = false;
            this.dgvEnCokSatanlar.Name = "dgvEnCokSatanlar";
            this.dgvEnCokSatanlar.ReadOnly = true;
            this.dgvEnCokSatanlar.RowHeadersVisible = false;
            this.dgvEnCokSatanlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnCokSatanlar.Size = new System.Drawing.Size(1066, 468);
            this.dgvEnCokSatanlar.TabIndex = 0;
            // 
            // tpSatisGecmisi
            // 
            this.tpSatisGecmisi.BackColor = System.Drawing.Color.White;
            this.tpSatisGecmisi.Controls.Add(this.dgvSatislar);
            this.tpSatisGecmisi.Controls.Add(this.pnlFisDetay);
            this.tpSatisGecmisi.Controls.Add(this.pnlSatisFiltre);
            this.tpSatisGecmisi.Location = new System.Drawing.Point(4, 26);
            this.tpSatisGecmisi.Name = "tpSatisGecmisi";
            this.tpSatisGecmisi.Padding = new System.Windows.Forms.Padding(3);
            this.tpSatisGecmisi.Size = new System.Drawing.Size(1072, 474);
            this.tpSatisGecmisi.TabIndex = 1;
            this.tpSatisGecmisi.Text = "Satış Geçmişi ve Fiş Detayları";
            // 
            // pnlSatisFiltre
            // 
            this.pnlSatisFiltre.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlSatisFiltre.Controls.Add(this.lblBaslangic);
            this.pnlSatisFiltre.Controls.Add(this.dtpBaslangic);
            this.pnlSatisFiltre.Controls.Add(this.lblBitis);
            this.pnlSatisFiltre.Controls.Add(this.dtpBitis);
            this.pnlSatisFiltre.Controls.Add(this.btnSatisFiltrele);
            this.pnlSatisFiltre.Controls.Add(this.btnTumSatislar);
            this.pnlSatisFiltre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSatisFiltre.Location = new System.Drawing.Point(3, 3);
            this.pnlSatisFiltre.Name = "pnlSatisFiltre";
            this.pnlSatisFiltre.Size = new System.Drawing.Size(1066, 50);
            this.pnlSatisFiltre.TabIndex = 0;
            // 
            // lblBaslangic
            // 
            this.lblBaslangic.AutoSize = true;
            this.lblBaslangic.Location = new System.Drawing.Point(14, 16);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(65, 17);
            this.lblBaslangic.TabIndex = 0;
            this.lblBaslangic.Text = "Başlangıç:";
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(86, 13);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(125, 24);
            this.dtpBaslangic.TabIndex = 1;
            // 
            // lblBitis
            // 
            this.lblBitis.AutoSize = true;
            this.lblBitis.Location = new System.Drawing.Point(225, 16);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(35, 17);
            this.lblBitis.TabIndex = 2;
            this.lblBitis.Text = "Bitiş:";
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(268, 13);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(125, 24);
            this.dtpBitis.TabIndex = 3;
            // 
            // btnSatisFiltrele
            // 
            this.btnSatisFiltrele.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSatisFiltrele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatisFiltrele.ForeColor = System.Drawing.Color.White;
            this.btnSatisFiltrele.Location = new System.Drawing.Point(408, 10);
            this.btnSatisFiltrele.Name = "btnSatisFiltrele";
            this.btnSatisFiltrele.Size = new System.Drawing.Size(145, 30);
            this.btnSatisFiltrele.TabIndex = 4;
            this.btnSatisFiltrele.Text = "Tarihe Göre Filtrele";
            this.btnSatisFiltrele.UseVisualStyleBackColor = false;
            this.btnSatisFiltrele.Click += new System.EventHandler(this.BtnSatisFiltrele_Click);
            // 
            // btnTumSatislar
            // 
            this.btnTumSatislar.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnTumSatislar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTumSatislar.ForeColor = System.Drawing.Color.White;
            this.btnTumSatislar.Location = new System.Drawing.Point(563, 10);
            this.btnTumSatislar.Name = "btnTumSatislar";
            this.btnTumSatislar.Size = new System.Drawing.Size(115, 30);
            this.btnTumSatislar.TabIndex = 5;
            this.btnTumSatislar.Text = "Tüm Satışlar";
            this.btnTumSatislar.UseVisualStyleBackColor = false;
            this.btnTumSatislar.Click += new System.EventHandler(this.BtnTumSatislar_Click);
            // 
            // pnlFisDetay
            // 
            this.pnlFisDetay.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlFisDetay.Controls.Add(this.lblFisDetayBaslik);
            this.pnlFisDetay.Controls.Add(this.dgvSatisKalemleri);
            this.pnlFisDetay.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFisDetay.Location = new System.Drawing.Point(3, 271);
            this.pnlFisDetay.Name = "pnlFisDetay";
            this.pnlFisDetay.Size = new System.Drawing.Size(1066, 200);
            this.pnlFisDetay.TabIndex = 1;
            // 
            // lblFisDetayBaslik
            // 
            this.lblFisDetayBaslik.AutoSize = true;
            this.lblFisDetayBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFisDetayBaslik.ForeColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.lblFisDetayBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblFisDetayBaslik.Name = "lblFisDetayBaslik";
            this.lblFisDetayBaslik.Size = new System.Drawing.Size(185, 17);
            this.lblFisDetayBaslik.TabIndex = 0;
            this.lblFisDetayBaslik.Text = "Seçili Fişin Kalem Detayları:";
            // 
            // dgvSatisKalemleri
            // 
            this.dgvSatisKalemleri.AllowUserToAddRows = false;
            this.dgvSatisKalemleri.AllowUserToDeleteRows = false;
            this.dgvSatisKalemleri.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSatisKalemleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSatisKalemleri.BackgroundColor = System.Drawing.Color.White;
            this.dgvSatisKalemleri.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSatisKalemleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSatisKalemleri.Location = new System.Drawing.Point(12, 32);
            this.dgvSatisKalemleri.MultiSelect = false;
            this.dgvSatisKalemleri.Name = "dgvSatisKalemleri";
            this.dgvSatisKalemleri.ReadOnly = true;
            this.dgvSatisKalemleri.RowHeadersVisible = false;
            this.dgvSatisKalemleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSatisKalemleri.Size = new System.Drawing.Size(1042, 158);
            this.dgvSatisKalemleri.TabIndex = 1;
            // 
            // dgvSatislar
            // 
            this.dgvSatislar.AllowUserToAddRows = false;
            this.dgvSatislar.AllowUserToDeleteRows = false;
            this.dgvSatislar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSatislar.BackgroundColor = System.Drawing.Color.White;
            this.dgvSatislar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSatislar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSatislar.Location = new System.Drawing.Point(3, 53);
            this.dgvSatislar.MultiSelect = false;
            this.dgvSatislar.Name = "dgvSatislar";
            this.dgvSatislar.ReadOnly = true;
            this.dgvSatislar.RowHeadersVisible = false;
            this.dgvSatislar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSatislar.Size = new System.Drawing.Size(1066, 218);
            this.dgvSatislar.TabIndex = 2;
            this.dgvSatislar.SelectionChanged += new System.EventHandler(this.DgvSatislar_SelectionChanged);
            // 
            // tpStokHareketleri
            // 
            this.tpStokHareketleri.BackColor = System.Drawing.Color.White;
            this.tpStokHareketleri.Controls.Add(this.dgvStokHareketleri);
            this.tpStokHareketleri.Location = new System.Drawing.Point(4, 26);
            this.tpStokHareketleri.Name = "tpStokHareketleri";
            this.tpStokHareketleri.Padding = new System.Windows.Forms.Padding(3);
            this.tpStokHareketleri.Size = new System.Drawing.Size(1072, 474);
            this.tpStokHareketleri.TabIndex = 2;
            this.tpStokHareketleri.Text = "Stok Hareketleri (Giriş / Çıkış)";
            // 
            // dgvStokHareketleri
            // 
            this.dgvStokHareketleri.AllowUserToAddRows = false;
            this.dgvStokHareketleri.AllowUserToDeleteRows = false;
            this.dgvStokHareketleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStokHareketleri.BackgroundColor = System.Drawing.Color.White;
            this.dgvStokHareketleri.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStokHareketleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStokHareketleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStokHareketleri.Location = new System.Drawing.Point(3, 3);
            this.dgvStokHareketleri.MultiSelect = false;
            this.dgvStokHareketleri.Name = "dgvStokHareketleri";
            this.dgvStokHareketleri.ReadOnly = true;
            this.dgvStokHareketleri.RowHeadersVisible = false;
            this.dgvStokHareketleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStokHareketleri.Size = new System.Drawing.Size(1066, 468);
            this.dgvStokHareketleri.TabIndex = 0;
            // 
            // tpYapayZeka
            // 
            this.tpYapayZeka.BackColor = System.Drawing.Color.White;
            this.tpYapayZeka.Controls.Add(this.txtAiSonuc);
            this.tpYapayZeka.Controls.Add(this.pnlAiUst);
            this.tpYapayZeka.Location = new System.Drawing.Point(4, 26);
            this.tpYapayZeka.Name = "tpYapayZeka";
            this.tpYapayZeka.Padding = new System.Windows.Forms.Padding(3);
            this.tpYapayZeka.Size = new System.Drawing.Size(1072, 474);
            this.tpYapayZeka.TabIndex = 4;
            this.tpYapayZeka.Text = "Yapay Zeka Analizi (Gemini)";
            // 
            // pnlAiUst
            // 
            this.pnlAiUst.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlAiUst.Controls.Add(this.lblApiKey);
            this.pnlAiUst.Controls.Add(this.txtApiKey);
            this.pnlAiUst.Controls.Add(this.btnAiAnalizEt);
            this.pnlAiUst.Controls.Add(this.btnAiRaporKaydet);
            this.pnlAiUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAiUst.Location = new System.Drawing.Point(3, 3);
            this.pnlAiUst.Name = "pnlAiUst";
            this.pnlAiUst.Size = new System.Drawing.Size(1066, 56);
            this.pnlAiUst.TabIndex = 0;
            // 
            // lblApiKey
            // 
            this.lblApiKey.AutoSize = true;
            this.lblApiKey.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblApiKey.Location = new System.Drawing.Point(14, 19);
            this.lblApiKey.Name = "lblApiKey";
            this.lblApiKey.Size = new System.Drawing.Size(134, 17);
            this.lblApiKey.TabIndex = 0;
            this.lblApiKey.Text = "Gemini API Anahtarı:";
            // 
            // txtApiKey
            // 
            this.txtApiKey.Location = new System.Drawing.Point(155, 16);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.PasswordChar = '*';
            this.txtApiKey.Size = new System.Drawing.Size(280, 24);
            this.txtApiKey.TabIndex = 1;
            // 
            // btnAiAnalizEt
            // 
            this.btnAiAnalizEt.BackColor = System.Drawing.Color.FromArgb(109, 40, 217);
            this.btnAiAnalizEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAiAnalizEt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAiAnalizEt.ForeColor = System.Drawing.Color.White;
            this.btnAiAnalizEt.Location = new System.Drawing.Point(448, 12);
            this.btnAiAnalizEt.Name = "btnAiAnalizEt";
            this.btnAiAnalizEt.Size = new System.Drawing.Size(235, 32);
            this.btnAiAnalizEt.TabIndex = 2;
            this.btnAiAnalizEt.Text = "Yapay Zeka ile Analiz Et";
            this.btnAiAnalizEt.UseVisualStyleBackColor = false;
            this.btnAiAnalizEt.Click += new System.EventHandler(this.BtnAiAnalizEt_Click);
            // 
            // btnAiRaporKaydet
            // 
            this.btnAiRaporKaydet.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnAiRaporKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAiRaporKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAiRaporKaydet.ForeColor = System.Drawing.Color.White;
            this.btnAiRaporKaydet.Location = new System.Drawing.Point(695, 12);
            this.btnAiRaporKaydet.Name = "btnAiRaporKaydet";
            this.btnAiRaporKaydet.Size = new System.Drawing.Size(175, 32);
            this.btnAiRaporKaydet.TabIndex = 3;
            this.btnAiRaporKaydet.Text = "Analizi Kaydet (.txt)";
            this.btnAiRaporKaydet.UseVisualStyleBackColor = false;
            this.btnAiRaporKaydet.Click += new System.EventHandler(this.BtnAiRaporKaydet_Click);
            // 
            // txtAiSonuc
            // 
            this.txtAiSonuc.BackColor = System.Drawing.Color.White;
            this.txtAiSonuc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAiSonuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAiSonuc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtAiSonuc.Location = new System.Drawing.Point(3, 59);
            this.txtAiSonuc.Multiline = true;
            this.txtAiSonuc.Name = "txtAiSonuc";
            this.txtAiSonuc.ReadOnly = true;
            this.txtAiSonuc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAiSonuc.Size = new System.Drawing.Size(1066, 412);
            this.txtAiSonuc.TabIndex = 1;
            this.txtAiSonuc.Text = "Gemini API anahtarınızı girip 'Yapay Zeka ile Analiz Et' butonuna bastığınızda kritik stoklar, yaklaşan SKT'ler ve en çok satan ürün verileri yapay zeka tarafından yorumlanacaktır.";
            // 
            // FrmRaporlar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1080, 650);
            this.Controls.Add(this.tabRaporlar);
            this.Controls.Add(this.pnlOzetKartlar);
            this.Controls.Add(this.pnlUst);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FrmRaporlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Market Satış ve Stok Sistemi — Raporlar ve Stok Takibi";
            this.Load += new System.EventHandler(this.FrmRaporlar_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlOzetKartlar.ResumeLayout(false);
            this.pnlKartCiro.ResumeLayout(false);
            this.pnlKartCiro.PerformLayout();
            this.pnlKartSatisSayisi.ResumeLayout(false);
            this.pnlKartSatisSayisi.PerformLayout();
            this.pnlKartKritik.ResumeLayout(false);
            this.pnlKartKritik.PerformLayout();
            this.pnlKartSkt.ResumeLayout(false);
            this.pnlKartSkt.PerformLayout();
            this.tabRaporlar.ResumeLayout(false);
            this.tpKritikStok.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKritikStok)).EndInit();
            this.pnlStokGiris.ResumeLayout(false);
            this.pnlStokGiris.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStokEkleMiktar)).EndInit();
            this.tpEnCokSatanlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCokSatanlar)).EndInit();
            this.tpSatisGecmisi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).EndInit();
            this.pnlFisDetay.ResumeLayout(false);
            this.pnlFisDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisKalemleri)).EndInit();
            this.pnlSatisFiltre.ResumeLayout(false);
            this.pnlSatisFiltre.PerformLayout();
            this.tpStokHareketleri.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokHareketleri)).EndInit();
            this.tpYapayZeka.ResumeLayout(false);
            this.tpYapayZeka.PerformLayout();
            this.pnlAiUst.ResumeLayout(false);
            this.pnlAiUst.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnAiSekmeyeGit;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Panel pnlOzetKartlar;
        private System.Windows.Forms.Panel pnlKartCiro;
        private System.Windows.Forms.Label lblKartCiroBaslik;
        private System.Windows.Forms.Label lblKartCiroDeger;
        private System.Windows.Forms.Panel pnlKartSatisSayisi;
        private System.Windows.Forms.Label lblKartSatisBaslik;
        private System.Windows.Forms.Label lblKartSatisDeger;
        private System.Windows.Forms.Panel pnlKartKritik;
        private System.Windows.Forms.Label lblKartKritikBaslik;
        private System.Windows.Forms.Label lblKartKritikDeger;
        private System.Windows.Forms.Panel pnlKartSkt;
        private System.Windows.Forms.Label lblKartSktBaslik;
        private System.Windows.Forms.Label lblKartSktDeger;
        private System.Windows.Forms.TabControl tabRaporlar;
        private System.Windows.Forms.TabPage tpKritikStok;
        private System.Windows.Forms.Panel pnlStokGiris;
        private System.Windows.Forms.Label lblStokEkleBilgi;
        private System.Windows.Forms.NumericUpDown nudStokEkleMiktar;
        private System.Windows.Forms.Button btnHizliStokEkle;
        private System.Windows.Forms.DataGridView dgvKritikStok;
        private System.Windows.Forms.TabPage tpEnCokSatanlar;
        private System.Windows.Forms.DataGridView dgvEnCokSatanlar;
        private System.Windows.Forms.TabPage tpSatisGecmisi;
        private System.Windows.Forms.Panel pnlSatisFiltre;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBitis;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnSatisFiltrele;
        private System.Windows.Forms.Button btnTumSatislar;
        private System.Windows.Forms.Panel pnlFisDetay;
        private System.Windows.Forms.Label lblFisDetayBaslik;
        private System.Windows.Forms.DataGridView dgvSatisKalemleri;
        private System.Windows.Forms.DataGridView dgvSatislar;
        private System.Windows.Forms.TabPage tpStokHareketleri;
        private System.Windows.Forms.DataGridView dgvStokHareketleri;
        private System.Windows.Forms.TabPage tpYapayZeka;
        private System.Windows.Forms.Panel pnlAiUst;
        private System.Windows.Forms.Label lblApiKey;
        private System.Windows.Forms.TextBox txtApiKey;
        private System.Windows.Forms.Button btnAiAnalizEt;
        private System.Windows.Forms.Button btnAiRaporKaydet;
        private System.Windows.Forms.TextBox txtAiSonuc;
    }
}