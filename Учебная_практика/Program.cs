using System;
using System.Windows.Forms;
using Учебная_практика.Forms;

namespace Учебная_практика
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Показываем заставку
            SplashForm splash = new SplashForm();
            splash.ShowDialog();

            // Запускаем главную форму
            Application.Run(new MainForm());
        }
    }
}