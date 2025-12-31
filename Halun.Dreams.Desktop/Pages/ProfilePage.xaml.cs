
using System;
using System.Windows.Controls;
using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;
namespace Halun.Dreams.Desktop.Pages
{
    public partial class ProfilePage : Page
    {
        private readonly UserProfile _userProfile;
        private readonly IDreamsClient _client;

        public ProfilePage(IDreamsClient client)
        {
            InitializeComponent();
            _client = client;
            _userProfile = _client.Me;
            LoadProfile();
            this.BtnChangePassword.Click += BtnChangePassword_Click;
        }

        private void BtnChangePassword_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var win = new ChangePasswordWindow(this._client);
            var res = win.ShowDialog();
        }

        private void LoadProfile()
        {
            TxtUsername.Text = "@" + _userProfile.Username;

            InputDisplayName.Text = _userProfile.DisplayName;
            InputFirstName.Text = _userProfile.FirstName;
            InputLastName.Text = _userProfile.LastName;
            InputBirthday.Text = _userProfile.Birthday;


            TxtEmail.Text = _userProfile.Email;
            TxtCreatedAt.Text = _userProfile.CreatedAt.ToString("yyyy-MM-dd HH:mm");

            TxtId.Text = _userProfile.Id.ToString();

        }
    }
}
