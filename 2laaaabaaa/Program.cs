using System;
using System.Windows.Forms;

namespace _2laaaabaaa // Убедитесь, что имя совпадает с названием вашего проекта!
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}