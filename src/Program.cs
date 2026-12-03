using System;
using System.Windows.Forms;

namespace AllpickAutoClicker
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            try
            {
                NativeInput.SetProcessDPIAware();
            }
            catch
            {
                // Ignore on older environments
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
