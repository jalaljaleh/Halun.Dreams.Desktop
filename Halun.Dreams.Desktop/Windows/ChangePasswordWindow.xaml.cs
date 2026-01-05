using Halun.Dreams.Net;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace Halun.Dreams.Desktop.Windows
{
    public partial class ChangePasswordWindow : Window
    {
        private readonly IDreamsClient _client;
        private bool _isSubmitting;

        public ChangePasswordWindow(IDreamsClient client)
        {
            InitializeComponent();
            _client = client;

            // Using XAML events is usually cleaner, but if doing it in code:
            BtnSubmit.Click += BtnSubmit_Click;
            BtnCancel.Click += BtnCancel_Click;
        }

        private async void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (_isSubmitting) return;

            string pass = PasswordBox.Text; // Use PasswordBox control in XAML
            string repeat = PasswordBoxRepeat.Text;

            if (!ValidateInputs(pass, repeat)) return;

            try
            {
                SetLoadingState(true);

                bool success = await _client.ChangeUserPassword(pass);

                if (success)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ShowError("Server refused the password change.");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Connection error: {ex.Message}");
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private bool ValidateInputs(string p1, string p2)
        {
            if (string.IsNullOrWhiteSpace(p1) || p1.Length < 6)
            {
                ShowError("Password must be at least 6 characters.");
                return false;
            }

            if (p1 != p2)
            {
                ShowError("Passwords do not match.");
                return false;
            }

            return true;
        }

        private void SetLoadingState(bool busy)
        {
            _isSubmitting = busy;
            BtnSubmit.IsEnabled = !busy;
            BtnCancel.IsEnabled = !busy;
            PasswordBox.IsEnabled = !busy;
            PasswordBoxRepeat.IsEnabled = !busy;

            StatusText.Text = busy ? "Updating password..." : string.Empty;
        }

        private void ShowError(string message)
        {
            StatusText.Foreground = System.Windows.Media.Brushes.Tomato;
            StatusText.Text = message;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}