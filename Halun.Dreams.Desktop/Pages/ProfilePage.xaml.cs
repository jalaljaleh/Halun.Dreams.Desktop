using System;
using System.Windows;
using System.Windows.Controls;
using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;

namespace Halun.Dreams.Desktop.Pages
{
    public partial class ProfilePage : Page
    {
        private readonly IDreamsClient _client;
        private UserProfile _userProfile;

        public ProfilePage(IDreamsClient client)
        {
            InitializeComponent();

            _client = client;
            // Always pull the latest reference from the client
            _userProfile = _client.Me;

            LoadProfileData();

            BtnChangePassword.Click += BtnChangePassword_Click;
        }

        private void LoadProfileData()
        {
            if (_userProfile == null) return;

            // Header info
            TxtUsername.Text = $"@{_userProfile.Username}";
            TxtId.Text = _userProfile.Id.ToString();
            TxtCreatedAt.Text = _userProfile.CreatedAt.ToString("yyyy-MM-dd HH:mm");

            // Editable/Information Fields
            InputDisplayName.Text = _userProfile.DisplayName;
            InputFirstName.Text = _userProfile.FirstName;
            InputLastName.Text = _userProfile.LastName;
            InputBirthday.Text = _userProfile.Birthday;
            TxtEmail.Text = _userProfile.Email;
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            // Open the window we refactored earlier
            var changePassWin = new ChangePasswordWindow(_client)
            {
                Owner = Window.GetWindow(this), // Keep window centered over the app
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (changePassWin.ShowDialog() == true)
            {
                // Show a brief success message
                MessageBox.Show("Password changed successfully.", "Security",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Optional: Call this if profile editing is implemented elsewhere
        public void RefreshProfile()
        {
            _userProfile = _client.Me;
            LoadProfileData();
        }
    }
}