using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Personel_Kayit_Uygulamasi
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            FrmGiris frmGiris = new FrmGiris();
            frmGiris.ShowDialog();
            if (frmGiris.DialogResult == DialogResult.OK)
                Application.Run(new FrmAna());
        }
    }
}
