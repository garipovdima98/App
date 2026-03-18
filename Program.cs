using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Приложение
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            
            
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                Start splash = new Start();

                if (splash.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new Form1());
                }
            

        }
    }
}
