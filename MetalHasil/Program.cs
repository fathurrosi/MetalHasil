using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MetalHasil.v2.Report;
using MetalHasil.v2.Transaction;

namespace MetalHasil.v2
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);                
                Login login = new Login();
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new frmMain());
                    //Application.Run(new frmSaleReturnList());
                }
            }
            catch (Exception ex)
            { 
#if DEBUG
                MessageBox.Show(ex.ToString());
#endif
                Logic.Log.Error(ex.ToString());
                Application.Restart();               
            }
        }
    }
}
