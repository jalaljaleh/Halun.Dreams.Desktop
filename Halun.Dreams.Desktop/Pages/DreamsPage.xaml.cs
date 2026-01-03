using Halun.Dreams.Desktop.Controls;
using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Halun.Dreams.Desktop.Pages
{
    public partial class DreamsPage : Page
    {
        private readonly IDreamsClient _client;
        private readonly string _username;
        private readonly bool _useAuth;

        private const int PageSize = 40;

        private int _page;
        private bool _hasMore;
        private bool _isLoading;
        private bool _isSearching;
        private bool _isBulkLoading;

        private readonly DispatcherTimer _searchDebounce;

        public DreamsPage(string username, IDreamsClient client, bool useAuth)
        {
            InitializeComponent();

            _client = client;
            _username = username;
            _useAuth = useAuth;

            bool editable = _useAuth && client.Me.Username == username;
            btnCreate.Visibility = editable ? Visibility.Visible : Visibility.Collapsed;

            TbProfile.Text = $"{username} Dreams";

            btnGoToEnd.Click += BtnGoToEnd_Click;
            btnCopyAll.Click += BtnCopyAll_Click;
            btnCreate.Click += BtnCreate_Click;
            btnRefresh.Click += (_, __) => Refresh();

            Scroller.ScrollChanged += OnScroll;

            _searchDebounce = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(250)
            };
            _searchDebounce.Tick += (_, __) =>
            {
                _searchDebounce.Stop();
                ApplySearch();
            };

            TbFilterSearch.TextChanged += (_, __) =>
            {
                _searchDebounce.Stop();
                _searchDebounce.Start();
            };
            btnFilterOccurred.Click += CheckBoxFilterOccurred_Click;
            Refresh();
        }

        private void CheckBoxFilterOccurred_Click(object sender, RoutedEventArgs e)
        {
            if (TbFilterSearch.Text == "occurred:1")
                TbFilterSearch.Text = "";
            else TbFilterSearch.Text = "occurred:1";
        }

        /* =========================
           Refresh / Paging
           ========================= */

        private async void Refresh()
        {
            if (_isLoading || _isBulkLoading)
                return;

            _page = 1;
            _hasMore = true;
            _isSearching = false;

            PanelDreams.Children.Clear();
            await LoadNextPage();
        }

        private async Task<int> LoadNextPage()
        {
            if (_isLoading || !_hasMore || _isSearching)
                return 0;

            _isLoading = true;

            try
            {
                var res = await _client.DreamService.GetAsync(
                    _username,
                    _page,
                    PageSize,
                    _useAuth
                );

                if (res?.Data == null || res.Data.Count == 0)
                {
                    _hasMore = false;
                    return 0;
                }

                foreach (var d in res.Data)
                    AddDream(d);

                if (res.Data.Count < PageSize)
                    _hasMore = false;

                _page++;
                return res.Data.Count;
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async void OnScroll(object sender, ScrollChangedEventArgs e)
        {
            if (_isSearching || _isBulkLoading)
                return;

            if (e.VerticalOffset + e.ViewportHeight >= e.ExtentHeight - 50)
                await LoadNextPage();
        }

        private async void BtnGoToEnd_Click(object sender, RoutedEventArgs e)
        {
            if (_isBulkLoading)
                return;

            try
            {
                _isBulkLoading = true;
                btnGoToEnd.IsEnabled = false;

                while (true)
                {
                    var loaded = await LoadNextPage();
                    if (loaded == 0)
                        break;

                    await Dispatcher.Yield(DispatcherPriority.Background);
                }

                Scroller.ScrollToEnd();
            }
            finally
            {
                _isBulkLoading = false;
                btnGoToEnd.IsEnabled = true;
            }
        }

        /* =========================
           Search
           ========================= */

        private void ApplySearch()
        {
            string q = TbFilterSearch.Text?.Trim().ToLowerInvariant();
            _isSearching = !string.IsNullOrEmpty(q);

            foreach (DreamControl c in PanelDreams.Children)
            {
                var d = c._dream;

                static bool Contains(string s, string q) => !string.IsNullOrEmpty(s) && s.ToLowerInvariant().Contains(q);
                bool match =
                   Contains(d.Title, q) ||
                   Contains(d.Body, q) ||
                   Contains(d.Interpretation, q) ||
                   Contains(d.Cause, q) ||
                   Contains(d.People, q) ||

                   Contains(d.DateEvent, q) ||
                   Contains(d.Purpose, q) ||
                   Contains(d.Location, q) ||
                   Contains(d.DateHour, q) ||

                   Contains(c.TxtCreatedTimeRelative.Text, q) ||

                   Contains("occurred:" + d.IsOccurred.ToString(), q);

                c.Visibility = match ? Visibility.Visible : Visibility.Collapsed;
            }
        }


        /* =========================
           Copy / Create
           ========================= */

        private async void BtnCopyAll_Click(object sender, RoutedEventArgs e)
        {
            string text =
                $"user information:\n" +
                $"fullname: {_client.Me.FirstName} {_client.Me.LastName}" +
                $"\nbirthday: {_client.Me.Birthday}" +
                $"\ndreams:\n";


            foreach (var ctrl in PanelDreams.Children
                .OfType<DreamControl>()
                .Where(c => c.Visibility == Visibility.Visible))
            {
                var d = ctrl._dream;
                text += $"Id:\n{d.Id}\n";
                text += $"body:\n{d.Body}\n";
                text += $"time:\n{d.DateEvent}:{d.DateHour}\n";
                text += $"occurred_time:\n{d.DateOccurred}\n";
                text += "\n";
            }

            Clipboard.SetText(text);

            btnCopyAllLabel.Text = "✔ Done";
            await Task.Delay(1500);
            btnCopyAllLabel.Text = "📄 Copy all";
        }

        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            var win = new DreamEditorWindow();
            if (win.ShowDialog() != true)
                return;

            var saved = await _client.DreamService.CreateAsync(win.ResultDream);
            AddDream(saved, insertTop: true);
        }

        /* =========================
           Dream UI
           ========================= */

        private void AddDream(Dream dream, bool insertTop = false)
        {
            var ctrl = new DreamControl(
                _client,
                _username == _client.Me.Username
            );

            ctrl.SetDream(dream);

            ctrl.EditRequested += async d =>
            {
                var win = new DreamEditorWindow(d);
                if (win.ShowDialog() == true)
                {
                    await _client.DreamService.UpdateAsync(
                        _username,
                        d.Id,
                        win.ResultDream
                    );
                    ctrl.SetDream(win.ResultDream);
                }
            };

            ctrl.DeleteRequested += async d =>
            {
                if (MessageBox.Show(
                        "Delete this dream?",
                        "Confirm",
                        MessageBoxButton.YesNo
                    ) == MessageBoxResult.Yes)
                {
                    await _client.DreamService.DeleteAsync(_username, d.Id);
                    PanelDreams.Children.Remove(ctrl);
                }
            };

            if (insertTop)
                PanelDreams.Children.Insert(0, ctrl);
            else
                PanelDreams.Children.Add(ctrl);
        }
    }
}
