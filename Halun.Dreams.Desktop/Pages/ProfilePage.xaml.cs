using Halun.Dreams.Desktop.Net;
using System;
using System.Windows.Controls;

namespace Halun.Dreams.Desktop.Pages
{
    public partial class ProfilePage : Page
    {
        private readonly UserProfile _userProfile;

        public ProfilePage(UserProfile userProfile)
        {
            InitializeComponent();
            _userProfile = userProfile;

            LoadProfile();
        }

        private void LoadProfile()
        {
            TxtDisplayName.Text = _userProfile.DisplayName;
            TxtUsername.Text = "@" + _userProfile.Username;

            TxtEmail.Text = _userProfile.Email;
            TxtCreatedAt.Text = _userProfile.CreatedAt.ToString("yyyy-MM-dd HH:mm");
            TxtTelegram.Text = _userProfile.TelegramId.ToString();

            TxtFirstName.Text = _userProfile.FirstName;
            TxtLastName.Text = _userProfile.LastName;

            TxtUpdatedAt.Text = _userProfile.UpdatedAt?.ToString("yyyy-MM-dd HH:mm") ?? "Never";

            TxtId.Text = _userProfile.Id.ToString();
            TxtUsername2.Text = _userProfile.Username;
        }
    }
}
