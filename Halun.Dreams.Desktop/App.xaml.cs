using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;
using System;
using System.IO;
using System.Diagnostics;
using System.Windows;

namespace Halun.Dreams.Desktop
{
    public partial class App : Application
    {

        // Path constant for easy maintenance
        private const string SESSION_FILE = "settings.dream";
        public static Uri PathIcon { get; set; } = new Uri("pack://application:,,,/eye.ico", UriKind.RelativeOrAbsolute);

        public static string DefaultUsername { get; private set; } = string.Empty;

        protected async override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            LoadSavedSession();

            try
            {
                // IDreamsClient client = new DreamsClient();
                 IDreamsClient client = new LocalDreamsClinet();

                InitializeMainDashboard(client);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Critical Startup Error: {ex.Message}", "Startup Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }
        private void Application_Startup(object sender, StartupEventArgs e)
        {

        }
        private void InitializeMainDashboard(IDreamsClient client)
        {
            var mainWin = new MainWindow(client);

            // Set as Application MainWindow
            this.MainWindow = mainWin;

            if (client is not LocalDreamsClinet)
                if (!AuthenticateUser(client))
                {
                    Shutdown();
                    return;
                }

            // Initialize user data on the UI
            mainWin.Init();

            mainWin.WindowState = WindowState.Maximized;
            mainWin.Show();
        }

        public static bool IsDebug => Debugger.IsAttached;


        private void LoadSavedSession()
        {
            if (File.Exists(SESSION_FILE))
            {
                try
                {
                    DefaultUsername = File.ReadAllText(SESSION_FILE)?.Trim() ?? string.Empty;
                }
                catch { /* Handle file access errors silently or log them */ }
            }
        }

        private bool AuthenticateUser(IDreamsClient client)
        {
            var loginWindow = new LoginWindow(client);
            // Returns true only if login was successful
            return loginWindow.ShowDialog() == true;
        }



    }
}