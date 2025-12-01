using System;
using System.Windows.Forms;

namespace Alumnos
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new Form2()); 
        }
    }
}
