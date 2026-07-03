using System;
using System.Windows.Forms;

namespace FlightApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm()); // Sửa Form1 thành MainForm
        }
    }
}