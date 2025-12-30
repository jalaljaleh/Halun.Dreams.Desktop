using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace Halun.Dreams.Desktop
{
    public partial class App : Application
    {
        public App()
        {
            //   FilesAssemblyResolver.Initialize();

        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            //  base.OnStartup(e);
            if (File.Exists(@"data.dream"))
                App.defaultusername = File.ReadAllText(@"data.dream") ?? "";

            IDreamsClient client = new DreamsClient();

            MainWindow = new MainWindow(client);

            var login = new LoginWindow(client);
            bool ok = login.ShowDialog() == true;

            if (!ok)
            {
                Application.Current.Shutdown();
                return;
            }

            (MainWindow as MainWindow).Init();
            MainWindow.WindowState = WindowState.Maximized;
            MainWindow.Show();
        }

        public static bool IsDebug() => Debugger.IsAttached;

        public static string defaultusername = "";
        public static string defaultpassword = "";
    }
}
