using Halun.Dreams.Desktop.Controls;
using Halun.Dreams.Desktop.Net;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

// Adjust namespace to your project's namespace
namespace Halun.Dreams.Desktop.Pages
{
    public partial class PostsPage : Page
    {
        JalehClient _client;
        string _username;
        bool _useAuth;
        public bool is_editAble = false;
        public PostsPage(string username, JalehClient client, bool useAuth)
        {
            InitializeComponent();
            _client = client;
            _useAuth = useAuth;
            _username = username;

            this.btnCancel.Visibility = Visibility.Collapsed;

            this.btnSend.Click += BtnSend_Click;
            this.btnCancel.Click += BtnCancel_Click;


            if (_client.Me.Username != _username || _useAuth is false)
            {
                this.BorderSendMessage.Visibility = Visibility.Collapsed;

            }
            else
                is_editAble = true;

            _ = Task.Run(() => Refresh());
        }
        public async Task Refresh()
        {
            await this.Dispatcher.InvokeAsync(async () =>
             {
                 var posts = await _client.PostService.GetAsync(_username);
                 foreach (var post in posts.Data)
                 {
                     AddPost(post);
                 }
             });
        }
        void AddPost(Post post)
        {
            var control = new PostControl(this, post);

            PanelPosts.Children.Add(control);

            Scroller.ScrollToEnd();
        }
        public async void DeletePost(PostControl post)
        {
            try
            {
                await _client.PostService.DeleteAsync(_client.Me.Username, post.Post.Id);
                PanelPosts.Children.Remove(post);
            }
            catch
            {
                MessageBox.Show("Post not deleted !");

            }
        }
        private async void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            if (_currentModifyingPost != null)
                return;

            try
            {
                var post = await _client.PostService.CreateAsync(new Post()
                {
                    Body = TbText.Text,
                    IsPublic = 1,
                });
                AddPost(post);

                TbText.Text = "";
            }
            catch
            {
                MessageBox.Show("Post not created !");
            }


        }

        public PostControl _currentModifyingPost;
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this._currentModifyingPost = null;
            this.BtnSendLabel.Text = "Send";
            this.btnCancel.Visibility = Visibility.Collapsed;
            this.TbText.Text = "";
            this._currentModifyingPost = null;
            this.btnSend.Click -= FinishEditingPost;
        }
        public void StartEditingPost(PostControl post)
        {
            if (_currentModifyingPost != null)
                BtnCancel_Click(null, null);

            this.btnSend.Click += FinishEditingPost;

            this._currentModifyingPost = post;
            this.BtnSendLabel.Text = "Edit";
            this.btnCancel.Visibility = Visibility.Visible;
            this.TbText.Text = _currentModifyingPost.Post.Body;
        }
        public async void FinishEditingPost(object sender, RoutedEventArgs e)
        {
            try
            {
                _currentModifyingPost.Post.Body = TbText.Text;

                var post = await _client.PostService.UpdateAsync(_client.Me.Username, _currentModifyingPost.Post.Id, _currentModifyingPost.Post);

                _currentModifyingPost.TbBody.Text = post.Body;

                BtnCancel_Click(null, null);
            }
            catch
            {
                MessageBox.Show("Post not edited !");
            }
        }
    }
}
