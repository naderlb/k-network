using System;
using System.Windows.Forms;

namespace KNetwork
{
    /// <summary>
    /// Main entry point for the K-Network application
    /// A comprehensive network monitoring and diagnostics tool
    /// By: Nader Barakat
    /// Website: https://www.naderb.org
    /// </summary>
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}


