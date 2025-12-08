using Halun.Dreams.Desktop.Net;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Halun.Dreams.Desktop.Windows
{
    public partial class LoginWindow : Window
    {
        public enum LoginType
        {
            Auth,
            Lock
        }
        private readonly JalehClient _client;
        private readonly LoginType _loginType;
        public LoginWindow(JalehClient client, LoginType type = LoginType.Auth)
        {
            InitializeComponent();
            _client = client;
            _loginType = type;

            if (string.IsNullOrEmpty(App.defaultusername))
                this.TbUsername.Focus();
            else
            {
                this.TbUsername.Text = App.defaultusername;
                this.PasswordBox.Focus();
            }

            this.PasswordBox.Password = App.defaultpassword;

            if (type == LoginType.Lock)
            {
                this.TbUsername.Text = _client.Me.Username;
                this.PasswordBox.Focus();
            }
            // keyboard: Enter => login, Escape => cancel
            TbUsername.KeyDown += (s, e) => { if (e.Key == Key.Enter) _ = TryLoginAsync(); };
            PasswordBox.KeyDown += (s, e) => { if (e.Key == Key.Enter) _ = TryLoginAsync(); };
            KeyDown += (s, e) => { if (e.Key == Key.Escape) Close(); };
            this.MouseDown += (s, e) => { if (e.LeftButton == MouseButtonState.Pressed) this.DragMove(); };
        }

        private async void LoginBtn_Click(object sender, RoutedEventArgs e) => await TryLoginAsync();

        private void CancelBtn_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private async Task TryLoginAsync()
        {
            StatusText.Text = "";
            var username = TbUsername.Text?.Trim() ?? "";
            var password = PasswordBox.Password ?? "";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                StatusText.Text = "Username and password are required.";
                return;
            }

            SetUiBusy(true);
            try
            {
                bool result = false;

                if (_loginType == LoginType.Auth)
                    result = await _client.LoginAsync(username, password);
                else
                    result = await _client.IsLoginValidAsync(username, password);

                if (result)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    StatusText.Text = "Invalid credentials. Try again.";

                    if (_loginType == LoginType.Auth)
                        this.TbUsername.Focus();
                    else
                        this.PasswordBox.Focus();
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = "Login failed: " + ex.Message;
            }

            SetUiBusy(false);

        }

        private void SetUiBusy(bool busy)
        {
            LoginBtn.IsEnabled = !busy;
            CancelBtn.IsEnabled = !busy;
            TbUsername.IsEnabled = !busy;
            PasswordBox.IsEnabled = !busy;
            Mouse.OverrideCursor = busy ? Cursors.Wait : null;
        }


    }
}
