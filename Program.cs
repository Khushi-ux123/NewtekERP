using System;
using System.Windows.Forms;
using NewtekERP.Forms;

namespace NewtekERP
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
