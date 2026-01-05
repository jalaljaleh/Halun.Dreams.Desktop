using Halun.Dreams.Desktop.Controls;
using Halun.Dreams.Net;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Halun.Dreams.Desktop.Pages
{
    public partial class UsersPage : Page
    {
        private readonly IDreamsClient _client;

        // Define an event so the MainWindow can handle the actual navigation
        public event Action<string, string> NavigationRequested;

        public UsersPage(IDreamsClient client)
        {
            InitializeComponent();
            _client = client;

            // Use the Loaded event for initial data fetch
            Loaded += async (s, e) => await Refresh();
        }

        public async Task Refresh()
        {
            try
            {
                PanelUsers.Children.Clear();
                // Show a loading state if you have a spinner
                var users = await _client.GetUsersAsync();

                if (users != null)
                {
                    foreach (var user in users)
                    {
                        AddUserControl(user);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load users: {ex.Message}");
            }
        }

        private void AddUserControl(UserProfile profile)
        {
            var userCtrl = new UserProfileControl(profile);

            // Using the event-driven approach we discussed for PostControl
            userCtrl.DreamsRequested += (p) =>
                OnNavigate("Dreams", p.Username);

            userCtrl.PostsRequested += (p) =>
                OnNavigate("Posts", p.Username);

            PanelUsers.Children.Add(userCtrl);
        }

        private void OnNavigate(string targetPage, string username)
        {
            // If the MainWindow is listening, it will handle the switch.
            // This keeps UsersPage "dumb" and reusable.
            NavigationRequested?.Invoke(targetPage, username);

            // Fallback: If not using events yet, use a cleaner reference
            if (App.Current.MainWindow is MainWindow mainWin)
            {
                if (targetPage == "Dreams")
                    mainWin.View.Content = new DreamsPage(username, _client, false);
                else
                    mainWin.View.Content = new PostsPage(username, _client, false);
            }
        }
    }
}