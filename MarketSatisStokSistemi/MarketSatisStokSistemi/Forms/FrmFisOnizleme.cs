using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace MarketSatisStokSistemi.Forms
{
    public partial class FrmFisOnizleme : Form
    {
        public FrmFisOnizleme() : this(string.Empty)
        {
        }

        public FrmFisOnizleme(string fisMetni)
        {
            InitializeComponent();
            txtFisIcerik.Text = fisMetni;
            txtFisIcerik.SelectionStart = 0;
            txtFisIcerik.SelectionLength = 0;
        }

        private void BtnTxtKaydet_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"Fis_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, txtFisIcerik.Text, Encoding.UTF8);
                    MessageBox.Show("Fiş dosyası kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}