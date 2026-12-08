using System;
using System.Windows.Forms;
using MarketSatisStokSistemi.Forms;

namespace MarketSatisStokSistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmUrunYonetim());
        }
    }
}