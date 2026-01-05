using Halun.Dreams.Desktop.Pages;
using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Halun.Dreams.Desktop
{
    public partial class MainWindow : Window
    {
        private readonly IDreamsClient _client;

        // Cache pages in a Dictionary to remove repetitive private fields
        private readonly Dictionary<string, Page> _pageCache = new();

        public MainWindow(IDreamsClient client)
        {
            InitializeComponent();
            _client = client;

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
            InitializeNavigation();
        }

        private void InitializeNavigation()
        {
            // Set default view on load
         //   Loaded += (s, e) => NavigateTo("Main");
        }

        public void Init()
        {
            TbName.Text = _client.Me.DisplayName;
            TbUsername.Text = $"@{_client.Me.Username}";
            Title = $"@{_client.Me.Username} - Dashboard";
        }

        #region Navigation Logic

        private void NavigateTo(string pageKey)
        {
            if (!_pageCache.ContainsKey(pageKey))
            {
                _pageCache[pageKey] = CreatePage(pageKey);
            }

            View.Content = _pageCache[pageKey];
        }

        private Page CreatePage(string key) => key switch
        {
            "Main" => new PostsPage("jalaljaleh", _client, false),
            "Search" => new DreamsPage("global", _client, false),
            "Users" => new UsersPage(_client),
            "Posts" => new PostsPage(_client.Me.Username, _client, true),
            "Dreams" => new DreamsPage(_client.Me.Username, _client, true),
            "Profile" => new ProfilePage(_client),
            _ => throw new ArgumentException("Invalid Page Key")
        };

        // Event Handlers simplified to single-line calls
        private void BtnMain_Click(object s, RoutedEventArgs e) => NavigateTo("Main");
        private void BtnSearch_Click(object s, RoutedEventArgs e) => NavigateTo("Search");
        private void BtnUsers_Click(object s, RoutedEventArgs e) => NavigateTo("Users");
        private void BtnPosts_Click(object s, RoutedEventArgs e) => NavigateTo("Posts");
        private void BtnDreams_Click(object s, RoutedEventArgs e) => NavigateTo("Dreams");
        private void BtnProfile_Click(object s, RoutedEventArgs e) => NavigateTo("Profile");

        #endregion

        #region Actions

        private void BtnLock_Click(object sender, RoutedEventArgs e)
        {
            GridMain.Visibility = Visibility.Hidden;

            // Loop until successful login or app exit
            while (true)
            {
                var lockWindow = new LoginWindow(_client, LoginWindow.LoginType.Lock);
                if (lockWindow.ShowDialog() == true) break;
            }

            GridMain.Visibility = Visibility.Visible;
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e) => Environment.Exit(0);

        private void MenuExpand_Click(object sender, RoutedEventArgs e)
        {
            bool isCollapsed = BorderMenuCollapsed.Visibility == Visibility.Visible;

            BorderMenuCollapsed.Visibility = isCollapsed ? Visibility.Collapsed : Visibility.Visible;
            BorderMenu.Visibility = isCollapsed ? Visibility.Visible : Visibility.Collapsed;
            GridSpliter.Width = new GridLength(isCollapsed ? 330 : 70);
        }

        #endregion

        #region Window Chrome (Maximize/Minimize/Drag)

        private void OnStateChanged(object? s, EventArgs e)
        {
            bool isMax = WindowState == WindowState.Maximized;
            IconMax.Visibility = isMax ? Visibility.Collapsed : Visibility.Visible;
            IconRestore.Visibility = isMax ? Visibility.Visible : Visibility.Collapsed;

            // Handle work area constraints
            MaxHeight = isMax ? SystemParameters.WorkArea.Height : double.PositiveInfinity;
            MaxWidth = isMax ? SystemParameters.WorkArea.Width : double.PositiveInfinity;
        }

        private void TitleArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2) MaxRestore_Click(sender, e);
            else { try { DragMove(); } catch { } }
        }

        private void MaxRestore_Click(object s, RoutedEventArgs e) =>
            WindowState = (WindowState == WindowState.Normal) ? WindowState.Maximized : WindowState.Normal;

        private void Min_Click(object s, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void Close_Click(object s, RoutedEventArgs e) => Close();

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            Utils.WindowMaximizationHelper.EnsureMaximizedBounds(this);
        }


        private void TitleArea_MouseMove(object sender, MouseEventArgs e) { }
        private void TitleArea_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) { }

        #endregion
    }
}