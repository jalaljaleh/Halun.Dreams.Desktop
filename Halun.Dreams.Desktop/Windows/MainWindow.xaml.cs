
using Halun.Dreams.Desktop.Pages;
using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace Halun.Dreams.Desktop
{
    public partial class MainWindow : Window
    {
        private readonly IDreamsClient _client;
        public MainWindow(IDreamsClient client)
        {
            InitializeComponent();
            this._client = client;



            SizeToContent = SizeToContent.Manual;
            StateChanged += OnStateChanged;

            this.BtnMain.Click += BtnMain_Click;
            this.BtnSearch.Click += BtnSearch_Click;
            this.BtnUsers.Click += BtnUsers_Click;

            this.BtnPosts.Click += BtnPosts_Click;
            this.BtnDreams.Click += BtnDreams_Click;
            this.BtnProfile.Click += BtnProfile_Click;
            this.BtnLogout.Click += BtnLogout_Click;
            this.BtnLock.Click += BtnLock_Click;
        }
        private DreamsPage searchDreamsPage;

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (searchDreamsPage is null)
                searchDreamsPage = new Pages.DreamsPage("global", _client, false);

            View.Content = searchDreamsPage;
        }

        private void BtnLock_Click(object sender, RoutedEventArgs e)
        {
            this.GridMain.Visibility = Visibility.Hidden;
            bool loop = true;
            do
            {
                var login = new LoginWindow(_client, LoginWindow.LoginType.Lock);
                var loginResult = login.ShowDialog();
                if ((loginResult.HasValue && loginResult.Value) is true)
                {
                    loop = false;
                }
            } while (loop);

            this.GridMain.Visibility = Visibility.Visible;
        }

        public void Init()
        {
            //if (!App.IsDebug())
            //{
            this.TbName.Text = _client.Me.DisplayName;
            this.TbUsername.Text = "@" + _client.Me.Username;
            this.Title = "@" + _client.Me.Username + " - Dashboard";
            //}


        }
        private PostsPage global_postsPage;
        private void BtnMain_Click(object sender, RoutedEventArgs e)
        {
            if (global_postsPage is null)
                global_postsPage = new Pages.PostsPage("jalaljaleh", _client, false);

            View.Content = global_postsPage;
        }
        private UsersPage usersPage;
        private void BtnUsers_Click(object sender, RoutedEventArgs e)
        {
            if (usersPage is null)
                usersPage = new Pages.UsersPage(_client);

            View.Content = usersPage;
        }

        private PostsPage postsPage;
        private void BtnPosts_Click(object sender, RoutedEventArgs e)
        {
            if (postsPage is null)
                postsPage = new Pages.PostsPage(_client.Me.Username, _client, true);

            View.Content = postsPage;
        }
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
        private ProfilePage profilePage;

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            if (profilePage is null)
                profilePage = new Pages.ProfilePage(_client);

            View.Content = profilePage;
        }
        private DreamsPage dreamsPage;

        private void BtnDreams_Click(object sender, RoutedEventArgs e)
        {
            if (dreamsPage is null)
                dreamsPage = new Pages.DreamsPage(_client.Me.Username, _client, true);

            View.Content = dreamsPage;
        }

        private void OnStateChanged(object? s, EventArgs e)
        {
            var maximized = WindowState == WindowState.Maximized;
            IconMax.Visibility = maximized ? Visibility.Collapsed : Visibility.Visible;
            IconRestore.Visibility = maximized ? Visibility.Visible : Visibility.Collapsed;

            if (maximized)
            {
                MaxHeight = SystemParameters.WorkArea.Height;
                MaxWidth = SystemParameters.WorkArea.Width;
            }
            else
            {
                MaxHeight = double.PositiveInfinity;
                MaxWidth = double.PositiveInfinity;
            }
        }

        private void Min_Click(object s, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void MaxRestore_Click(object s, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Normal)
            {
                // Constrain to working area explicitly, then maximize
                MaxHeight = SystemParameters.WorkArea.Height;
                MaxWidth = SystemParameters.WorkArea.Width;
                WindowState = WindowState.Maximized;
            }
            else
            {
                WindowState = WindowState.Normal;
                MaxHeight = double.PositiveInfinity;
                MaxWidth = double.PositiveInfinity;
            }
        }

        private void Close_Click(object s, RoutedEventArgs e) => Close();

        private void TitleArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                MaxRestore_Click(sender, e);
                return;
            }

            try
            {
                DragMove();
            }
            catch
            {
                // ignore transient errors during drag
            }
        }

        private void TitleArea_MouseMove(object sender, MouseEventArgs e) { }
        private void TitleArea_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) { }

        // Add WM_GETMINMAXINFO handling to set correct maximized bounds (prevents the 4-5px gaps)
        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            Halun.Dreams.Desktop.Utils.WindowMaximizationHelper.EnsureMaximizedBounds(this);
        }

        private void MenuExpand_Click(object sender, RoutedEventArgs e)
        {
            if (BorderMenuCollapsed.Visibility == Visibility.Collapsed)
            {
                BorderMenuCollapsed.Visibility = Visibility.Visible;
                BorderMenu.Visibility = Visibility.Collapsed;
                GridSpliter.Width = new GridLength(70);
            }
            else
            {
                BorderMenuCollapsed.Visibility = Visibility.Collapsed;
                BorderMenu.Visibility = Visibility.Visible;
                GridSpliter.Width = new GridLength(330);
            }
        }
    }


}

