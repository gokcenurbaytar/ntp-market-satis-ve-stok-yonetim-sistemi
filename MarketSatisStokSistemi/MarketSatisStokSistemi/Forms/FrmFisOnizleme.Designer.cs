namespace MarketSatisStokSistemi.Forms
{
    partial class FrmFisOnizleme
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.lblLogBilgi = new System.Windows.Forms.Label();
            this.btnTxtKaydet = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.txtFisIcerik = new System.Windows.Forms.TextBox();
            this.pnlUst.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(27, 54, 93);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(540, 52);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(16, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(159, 20);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Satış Fişi Önizleme";
            // 
            // pnlAlt
            // 
            this.pnlAlt.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlAlt.Controls.Add(this.lblLogBilgi);
            this.pnlAlt.Controls.Add(this.btnTxtKaydet);
            this.pnlAlt.Controls.Add(this.btnKapat);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 444);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(540, 66);
            this.pnlAlt.TabIndex = 1;
            // 
            // lblLogBilgi
            // 
            this.lblLogBilgi.AutoSize = true;
            this.lblLogBilgi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblLogBilgi.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblLogBilgi.Location = new System.Drawing.Point(14, 7);
            this.lblLogBilgi.Name = "lblLogBilgi";
            this.lblLogBilgi.Size = new System.Drawing.Size(296, 15);
            this.lblLogBilgi.TabIndex = 0;
            this.lblLogBilgi.Text = "Fiş logu IDisposable ile Logs\\fis_log.txt dosyasına işlendi.";
            // 
            // btnTxtKaydet
            // 
            this.btnTxtKaydet.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.btnTxtKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTxtKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTxtKaydet.ForeColor = System.Drawing.Color.White;
            this.btnTxtKaydet.Location = new System.Drawing.Point(250, 27);
            this.btnTxtKaydet.Name = "btnTxtKaydet";
            this.btnTxtKaydet.Size = new System.Drawing.Size(165, 31);
            this.btnTxtKaydet.TabIndex = 1;
            this.btnTxtKaydet.Text = "Fişi Kaydet (.txt)";
            this.btnTxtKaydet.UseVisualStyleBackColor = false;
            this.btnTxtKaydet.Click += new System.EventHandler(this.BtnTxtKaydet_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(425, 27);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(100, 31);
            this.btnKapat.TabIndex = 2;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.BtnKapat_Click);
            // 
            // txtFisIcerik
            // 
            this.txtFisIcerik.BackColor = System.Drawing.Color.White;
            this.txtFisIcerik.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFisIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFisIcerik.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtFisIcerik.Location = new System.Drawing.Point(0, 52);
            this.txtFisIcerik.Multiline = true;
            this.txtFisIcerik.Name = "txtFisIcerik";
            this.txtFisIcerik.ReadOnly = true;
            this.txtFisIcerik.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFisIcerik.Size = new System.Drawing.Size(540, 392);
            this.txtFisIcerik.TabIndex = 2;
            // 
            // FrmFisOnizleme
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(540, 510);
            this.Controls.Add(this.txtFisIcerik);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmFisOnizleme";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Satış Fişi Önizleme";
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Label lblLogBilgi;
        private System.Windows.Forms.Button btnTxtKaydet;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.TextBox txtFisIcerik;
    }
}