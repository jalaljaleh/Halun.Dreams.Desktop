
using System;
using System.Windows.Controls;
using Halun.Dreams.Net;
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
