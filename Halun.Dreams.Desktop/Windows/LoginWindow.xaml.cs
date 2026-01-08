using Halun.Dreams.Net;
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Halun.Dreams.Desktop.Windows
{
    public partial class LoginWindow : Window
    {
        public enum LoginType { Auth, Lock }

        private readonly IDreamsClient _client;
        private readonly LoginType _loginType;
        private int _signupPage = 0;

        // Regex compiled once for better performance
        private static readonly Regex UsernameRegex = new(@"^[A-Za-z][A-Za-z0-9_]{4,}$");

        public LoginWindow(IDreamsClient client, LoginType type = LoginType.Auth)
        {
            InitializeComponent();
            _client = client;
            _loginType = type;

            ConfigureInitialState();
            AttachEvents();
        }

        #region Setup

        private void ConfigureInitialState()
        {
            // Set default values from App state
            InputUsername.Text = App.DefaultUsername;
            //InputPassword.Password = App.def;

            // Handle Lock Mode vs Auth Mode
            if (_loginType == LoginType.Lock)
            {
                InputUsername.Text = _client.Me.Username;
                InputUsername.IsEnabled = false; // Prevent changing user in lock mode
                InputPassword.Focus();
            }
            else
            {
                if (string.IsNullOrEmpty(InputUsername.Text)) InputUsername.Focus();
                else InputPassword.Focus();
            }

            SwitchView(isSignup: false);
        }

        private void AttachEvents()
        {
            // Window movement
            MouseDown += (s, e) => { if (e.LeftButton == MouseButtonState.Pressed) DragMove(); };

            // Global Key Shortcuts
            KeyDown += (s, e) => { if (e.Key == Key.Escape) Close(); };

            // Handle Enter key across inputs
            KeyEventHandler onEnterLogin = (s, e) => { if (e.Key == Key.Enter) _ = TryLoginAsync(); };
            InputUsername.KeyDown += onEnterLogin;
            InputPassword.KeyDown += onEnterLogin;

            // Button Event Wiring
            BtnSwitchToSignup.Click += (s, e) => SwitchView(isSignup: true);
            BtnSwitchToLogin.Click += (s, e) => SwitchView(isSignup: false);
            BtnSignupBack.Click += (s, e) => NavigateSignup(-1);
            BtnSignupNext.Click += async (s, e) => await ProcessSignupStepAsync();
            BtnLogin.Click += async (s, e) => await TryLoginAsync();
            BtnClose.Click += (s, e) => Environment.Exit(0);
        }

        #endregion

        #region Authentication Logic

        private async Task TryLoginAsync()
        {
            var user = InputUsername.Text?.Trim();
            var pass = InputPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                StatusText.Text = "Credentials required.";
                return;
            }

            SetBusy(true);
            try
            {
                bool success = (_loginType == LoginType.Auth)
                    ? await _client.LoginAsync(user, pass)
                    : await _client.IsLoginValidAsync(user, pass);

                if (success) { DialogResult = true; Close(); }
                else ShowAuthError();
            }
            catch (Exception ex) { StatusText.Text = $"Error: {ex.Message}"; }
            finally { SetBusy(false); }
        }

        private void ShowAuthError()
        {
            StatusText.Text = "Invalid credentials.";
            if (_loginType == LoginType.Auth) InputUsername.Focus();
            else InputPassword.Focus();
        }

        #endregion

        #region Signup Wizard Logic

        private async Task ProcessSignupStepAsync()
        {
            SignupStatusText.Text = "";

            if (!ValidateSignupStep()) return;

            if (_signupPage == 3) // Final step (Create Account)
            {
                await ExecuteSignupAsync();
                return;
            }

            NavigateSignup(1);
        }

        private bool ValidateSignupStep()
        {
            switch (_signupPage)
            {
                case 0: // Names & Identity
                    if ((InputSignupFirstName.Text + InputSignupLastName.Text).Trim().Length < 3)
                        return ErrorSignup("Names are too short.");
                    if (InputSignupDisplayName.Text.Trim().Length < 3)
                        return ErrorSignup("Display Name invalid.");
                    if (!UsernameRegex.IsMatch(InputSignupUsername.Text.Trim()))
                        return ErrorSignup("Username must be 5+ chars and start with a letter.");
                    break;

                case 1: // Birthday (Persian Calendar)
                    try
                    {
                        var pc = new PersianCalendar();
                        pc.ToDateTime(int.Parse(InputSignupBirthdayYear.Text),
                                      int.Parse(InputSignupBirthdayMonth.Text),
                                      int.Parse(InputSignupBirthdayDay.Text), 0, 0, 0, 0);
                    }
                    catch { return ErrorSignup("Invalid Persian Date format."); }
                    break;

                case 2: // Security
                    if (InputSignupPassword.Text.Length < 6)
                        return ErrorSignup("Password must be 6+ characters.");
                    if (InputSignupPassword.Text != InputSignupPasswordRepeat.Text)
                        return ErrorSignup("Passwords do not match.");
                    break;
            }
            return true;
        }

        private async Task ExecuteSignupAsync()
        {
            SetBusy(true);
            string dob = $"{InputSignupBirthdayYear.Text}/{InputSignupBirthdayMonth.Text}/{InputSignupBirthdayDay.Text}";

            var (ok, msg) = await _client.SignupAsync(
                InputSignupFirstName.Text.Trim(), InputSignupLastName.Text.Trim(),
                InputSignupDisplayName.Text.Trim(), InputSignupUsername.Text.Trim().ToLower(),
                dob, InputSignupPassword.Text);

            if (ok)
            {
                InputUsername.Text = InputSignupUsername.Text;
                InputPassword.Text = InputSignupPassword.Text;
                await TryLoginAsync();
            }
            else SignupStatusText.Text = msg;

            SetBusy(false);
        }

        private void NavigateSignup(int direction)
        {
            _signupPage = Math.Clamp(_signupPage + direction, 0, 3);

            // Sync UI Panels
            PanelUserData.Visibility = _signupPage == 0 ? Visibility.Visible : Visibility.Collapsed;
            PanelUserData1.Visibility = _signupPage == 1 ? Visibility.Visible : Visibility.Collapsed;
            PanelUserData2.Visibility = _signupPage == 2 ? Visibility.Visible : Visibility.Collapsed;

            // Sync Buttons
            BtnSignupBack.IsEnabled = _signupPage > 0;
            BtnSignupNext.Content = _signupPage == 1 ? "Create Account" : "Next";
        }

        private void SwitchView(bool isSignup)
        {
            BorderSignUp.Visibility = isSignup ? Visibility.Visible : Visibility.Collapsed;
            BorderLogin.Visibility = isSignup ? Visibility.Collapsed : Visibility.Visible;
            if (isSignup) NavigateSignup(0);
        }

        #endregion

        #region Helpers

        private bool ErrorSignup(string message) { SignupStatusText.Text = message; return false; }

        private void SetBusy(bool busy)
        {
            IsEnabled = !busy; // Disables whole window for safety
            Mouse.OverrideCursor = busy ? Cursors.Wait : null;
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        #endregion
    }
}