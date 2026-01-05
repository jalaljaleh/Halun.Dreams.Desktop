using Halun.Dreams.Desktop.Controls;
using Halun.Dreams.Net;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Halun.Dreams.Desktop.Pages
{
    public partial class PostsPage : Page
    {
        private readonly IDreamsClient _client;
        private readonly string _username;
        private readonly bool _useAuth;

        private PostControl _currentModifyingPost;
        public bool IsEditable { get; private set; }

        public PostsPage(string username, IDreamsClient client, bool useAuth)
        {
            InitializeComponent();
            _client = client;
            _username = username;
            _useAuth = useAuth;

            InitializeUI();

            // Fire and forget the initial load safely on the UI thread
            Loaded += async (s, e) => await Refresh();
        }

        private void InitializeUI()
        {
            btnCancel.Visibility = Visibility.Collapsed;

            // Determine permissions
            IsEditable = _useAuth && _client.Me.Username == _username;
            BorderSendMessage.Visibility = IsEditable ? Visibility.Visible : Visibility.Collapsed;


            this.TbProfile.Text = _username;

            // Single event registration to prevent memory leaks
            btnSend.Click += BtnSend_PrimaryAction_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        public async Task Refresh()
        {
            try
            {
                PanelPosts.Children.Clear();
                var posts = await _client.PostService.GetAsync(_username);

                if (posts?.Data != null)
                {
                    foreach (var post in posts.Data)
                    {
                        AddPostToUI(post);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load posts: {ex.Message}");
            }
        }

        private void AddPostToUI(Post post)
        {
            var control = new PostControl(post, IsEditable);
            PanelPosts.Children.Add(control);

            // Smoothly scroll to the new message
            Scroller.ScrollToEnd();
        }

        #region Actions (Create, Update, Delete)

        private async void BtnSend_PrimaryAction_Click(object sender, RoutedEventArgs e)
        {
            string content = TbText.Text.Trim();
            if (string.IsNullOrEmpty(content)) return;

            // Switch logic based on state instead of adding/removing event handlers
            if (_currentModifyingPost != null)
            {
                await ExecuteUpdate(content);
            }
            else
            {
                await ExecuteCreate(content);
            }
        }

        private async Task ExecuteCreate(string content)
        {
            try
            {
                var newPost = await _client.PostService.CreateAsync(new Post
                {
                    Body = content,
                    IsPublic = 1
                });

                AddPostToUI(newPost);
                TbText.Clear();
            }
            catch { MessageBox.Show("Could not create post."); }
        }

        private async Task ExecuteUpdate(string content)
        {
            try
            {
                _currentModifyingPost.Post.Body = content;
                var updated = await _client.PostService.UpdateAsync(
                    _client.Me.Username,
                    _currentModifyingPost.Post.Id,
                    _currentModifyingPost.Post);

                _currentModifyingPost.TbBody.Text = updated.Body;
                ExitEditMode();
            }
            catch { MessageBox.Show("Update failed."); }
        }

        public async void DeletePost(PostControl control)
        {
            if (MessageBox.Show("Delete this post?", "Confirm", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                await _client.PostService.DeleteAsync(_client.Me.Username, control.Post.Id);
                PanelPosts.Children.Remove(control);
            }
            catch { MessageBox.Show("Delete failed."); }
        }

        #endregion

        #region Mode Switching

        public void StartEditingPost(PostControl post)
        {
            _currentModifyingPost = post;
            TbText.Text = post.Post.Body;
            BtnSendLabel.Text = "Update";
            btnCancel.Visibility = Visibility.Visible;
            TbText.Focus();
        }

        private void ExitEditMode()
        {
            _currentModifyingPost = null;
            TbText.Clear();
            BtnSendLabel.Text = "Send";
            btnCancel.Visibility = Visibility.Collapsed;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => ExitEditMode();

        #endregion
    }
}