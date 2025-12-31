using Halun.Dreams.Net;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Halun.Dreams.Desktop.Windows
{
    /// <summary>
    /// Interaction logic for ChangePasswordWindow.xaml
    /// </summary>
    public partial class ChangePasswordWindow : Window
    {
        private IDreamsClient _client;
        public ChangePasswordWindow(IDreamsClient client)
        {
            InitializeComponent();
            _client = client;

            this.BtnSubmit.Click += BtnSubmit_Click;
            this.BtnCancel.Click += BtnCancel_Click;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private async void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordBox.Text.Trim().Length < 6)
            {
                StatusText.Text = "Password must be 6+ characters.";
                return;
            }
            if (PasswordBoxRepeat.Text.Trim() != PasswordBox.Text.Trim())
            {
                StatusText.Text = "Passwords do not match.";
                return;
            }
            try
            {
                var res = await _client.ChangeUserPassword(PasswordBox.Text.Trim());
                if (res is false)
                {
                    StatusText.Text = "Can't change the password !";
                    return;
                }
                
                this.DialogResult = true;
                this.Close();
            }
            catch
            {
                StatusText.Text = "Can't change the password !";
                return;
            }
        }
    }
}
