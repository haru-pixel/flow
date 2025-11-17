using System;
using System.Windows.Forms;

namespace JMCMedtech
{
    static class Program
    {
        /// <summary>
        /// Application entry
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }
    }
}
