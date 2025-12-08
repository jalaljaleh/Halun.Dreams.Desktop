using Halun.Dreams.Desktop.Controls;
using Halun.Dreams.Desktop.Net;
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

namespace Halun.Dreams.Desktop.Pages
{
    /// <summary>
    /// Interaction logic for UsersPage.xaml
    /// </summary>
    public partial class UsersPage : Page
    {
        readonly JalehClient _client;
        public UsersPage(JalehClient client)
        {
            InitializeComponent();
            _client = client;

            Refresh();

        }
        public async void Refresh()
        {
            var users = await _client.GetUsersAsync();
            foreach (var user in users)
            {
                AddControl(user);
            }
        }
        public void AddControl(UserProfile profile)
        {
            var ctr = new UserProfileControl(profile);
            ctr.DreamsRequested += async (c) =>
            {
                (App.Current.MainWindow as MainWindow).View.Content = new DreamsPage(c.Username, _client, false);
            };
            ctr.PostsRequested += async (c) =>
            {
                (App.Current.MainWindow as MainWindow).View.Content = new PostsPage(c.Username, _client, false);
            };
            this.PanelUsers.Children.Add(ctr);
        }

    }
}
