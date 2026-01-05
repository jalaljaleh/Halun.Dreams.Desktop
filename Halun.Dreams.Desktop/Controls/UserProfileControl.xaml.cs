using System;
using System.Windows;
using System.Windows.Controls;
using Halun.Dreams.Net;

namespace Halun.Dreams.Desktop.Controls
{
    public partial class UserProfileControl : UserControl
    {
        // Expose events for the parent page to handle navigation
        public event Action<UserProfile>? DreamsRequested;
        public event Action<UserProfile>? PostsRequested;

        private readonly UserProfile _userProfile;

        public UserProfileControl(UserProfile profile)
        {
            InitializeComponent();
            _userProfile = profile ?? throw new ArgumentNullException(nameof(profile));

            LoadData();

            // Wire events explicitly
            BtnDreams.Click += (s, e) => DreamsRequested?.Invoke(_userProfile);
            BtnPosts.Click += (s, e) => PostsRequested?.Invoke(_userProfile);
        }

        private void LoadData()
        {
            TxtDisplayName.Text = _userProfile.DisplayName;
            // Use string interpolation for cleaner formatting
            TxtUsername.Text = $" @{_userProfile.Username}";

            // Set ToolTips for better UX
            BtnDreams.ToolTip = $"View dreams by {_userProfile.DisplayName}";
            BtnPosts.ToolTip = $"View posts by {_userProfile.DisplayName}";
        }
    }
}