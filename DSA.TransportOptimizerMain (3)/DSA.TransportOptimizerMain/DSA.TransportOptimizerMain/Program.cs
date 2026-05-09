using System;
using System.Windows.Forms;
using DSA.TransportOptimizer.Forms;

namespace DSA.TransportOptimizer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain()); // ← mở FormMain khi chạy
        }
    }
}