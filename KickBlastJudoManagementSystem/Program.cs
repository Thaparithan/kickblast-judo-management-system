using System;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.forms; // Ensure this matches your namespace structure

namespace KickBlastJudoManagementSystem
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

            // This forces the system gateway to start up at the Login Form screen
            Application.Run(new frmLogin());
        }
    }
}