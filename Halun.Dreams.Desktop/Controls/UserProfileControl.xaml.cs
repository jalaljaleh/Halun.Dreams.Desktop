using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Halun.Dreams.Desktop.Net;

namespace Halun.Dreams.Desktop.Controls
{
    /// <summary>
    /// Interaction logic for UserControl.xaml
    /// </summary>
    public partial class UserProfileControl : UserControl
    {
        public event Action<UserProfile>? DreamsRequested;
        public event Action<UserProfile>? PostsRequested;
        private readonly UserProfile _userProfile;
        public UserProfileControl(UserProfile profile)
        {
            _userProfile = profile;
            InitializeComponent();

            this.TxtDisplayName.Text = profile.DisplayName;
            this.TxtUsername.Text = "  " + profile.Username;

            this.BtnDreams.Click += BtnDreams_Click;
            this.BtnPosts.Click += BtnDreams_Click;
        }


        private void BtnDreams_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button).Name == "BtnDreams")
                DreamsRequested?.Invoke(this._userProfile);
            else
                PostsRequested?.Invoke(this._userProfile);

        }
    }
}
