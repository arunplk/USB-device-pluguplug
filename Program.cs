using System;
using System.Windows.Forms;

namespace UsbPlugUnplugApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        private class MainForm : Form
        {
        }
    }
}