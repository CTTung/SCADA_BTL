using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SCADA_BTL
{
    internal static class Program
    {

        public static string ConnectionString = @"Data Source=.ADMIN\SQLEXPRESS;Initial Catalog=TenDatabase;Integrated Security=True;TrustServerCertificate=True;";
        /// <summary>
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (Environment.OSVersion.Version.Major >= 6)
            {
                SetProcessDPIAware();
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmTrangChu());
        }
    }
}
