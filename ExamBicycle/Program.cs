using ExamBicycle.AppModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExamBicycle
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        public static BikeModelDb context = new BikeModelDb();
        [STAThread]
        static void Main()
        {
            if (!context.Database.Exists())
            {
                MessageBox.Show("Не удается установить соединение с базой данных");
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // глобальная обработка непредвиденных ошибок, чтобы приложение не завершалось аварийно
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;

            Application.Run(new RegistrationForm());
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            MessageBox.Show("Произошла непредвиденная ошибка: " + e.Exception.Message + "\nПовторите действие. Если ошибка повторяется, перезапустите приложение.",
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
