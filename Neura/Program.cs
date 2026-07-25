using System;
using System.Threading;
using System.Windows.Forms;

namespace Neura
{
    internal static class Program
    {
        public static string UserApiKey;
        private static Mutex mutex;

        [STAThread]
        static void Main()
        {
            bool createdNew;
            mutex = new Mutex(true, "Neura_SingleInstance", out createdNew);

            if (!createdNew)
            {
                MessageBox.Show(
                    "The app is already running.",
                    "Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // بررسی وجود API Key
            UserApiKey = ApiKeyManager.GetApiKey();

            if (!string.IsNullOrEmpty(UserApiKey))
            {
                Application.Run(new ChatForm());
            }
            else
            {
                Application.Run(new LoginForm());
            }

            // آزاد کردن Mutex بعد از بسته شدن برنامه
            mutex.ReleaseMutex();
        }
    }
}