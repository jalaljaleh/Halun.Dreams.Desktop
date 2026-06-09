using Halun.Dreams.Desktop.Controls;
using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;
using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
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
        private readonly DispatcherTimer _searchDebounce;

        private const int PAGE_SIZE = 40;
        private int _currentPage = 1;
        private bool _hasMore = true;
        private bool _isBusy; // Consolidates Loading/BulkLoading
        private bool _editable = false;
        public DreamsPage(string username, IDreamsClient client, bool useAuth)
        {
            InitializeComponent();

            _client = client;
            _username = username;
            _useAuth = useAuth;

            SetupUI();

            // Search Debounce Setup
            _searchDebounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            _searchDebounce.Tick += (s, e) => { _searchDebounce.Stop(); ApplySearch(); };
            TbFilterSearch.TextChanged += (s, e) => { _searchDebounce.Stop(); _searchDebounce.Start(); };

            Refresh();
        }

        private void SetupUI()
        {
            TbProfile.Text = $"Halun > {_username} > Dreams";
            _editable = _useAuth && _client.Me.Username == _username;
            btnCreate.Visibility = _editable ? Visibility.Visible : Visibility.Collapsed;

            // Event Subscriptions
            btnGoToEnd.Click += BtnGoToEnd_Click;
            btnCopyAll.Click += BtnCopyAll_Click;
            btnCreate.Click += BtnCreate_Click;
            btnExport.Click += BtnExport_Click;
            btnRefresh.Click += (s, e) => Refresh();
            btnFilterOccurred.Click += (s, e) => ToggleOccurredFilter();
            Scroller.ScrollChanged += OnScroll;
        }

        private async void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            btnExport.IsEnabled = false;

            var dreams = PanelDreams.Children.OfType<DreamControl>().Select(a => a._dream).ToList();
            File.WriteAllText(@"data.dreams", JsonSerializer.Serialize(dreams));

            btnExport.IsEnabled = true;

        }

        #region Data Loading & Paging

        private async void Refresh()
        {
            if (_isBusy) return;

            _currentPage = 1;
            _hasMore = true;
            PanelDreams.Children.Clear();

            await LoadNextPage();
        }

        private async Task<int> LoadNextPage()
        {
            if (_isBusy || !_hasMore) return 0;

            try
            {
                _isBusy = true;
                var response = await _client.DreamService.GetAsync(_username, _currentPage, PAGE_SIZE, _useAuth);

                if (response?.Data == null || !response.Data.Any())
                {
                    _hasMore = false;
                    return 0;
                }

                foreach (var dream in response.Data)
                    AddDreamToUI(dream);

                if (response.Data.Count < PAGE_SIZE)
                    _hasMore = false;

                _currentPage++;
                return response.Data.Count;
            }
            finally
            {
                _isBusy = false;
            }
        }

        private async void OnScroll(object sender, ScrollChangedEventArgs e)
        {
            // Trigger load when 100px from bottom
            if (e.VerticalOffset + e.ViewportHeight >= e.ExtentHeight - 100)
            {
                await LoadNextPage();
            }
        }

        private async void BtnGoToEnd_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy) return;

            btnGoToEnd.IsEnabled = false;
            while (_hasMore)
            {
                int count = await LoadNextPage();
                if (count == 0) break;

                // Keep UI responsive during bulk load
                await Dispatcher.Yield(DispatcherPriority.Background);
            }
            btnGoToEnd.IsEnabled = true;
            Scroller.ScrollToEnd();
        }

        #endregion

        #region Search & Filters

        private void ToggleOccurredFilter()
        {
            TbFilterSearch.Text = (TbFilterSearch.Text == "occurred:1") ? "" : "occurred:1";
        }

        private void ApplySearch()
        {
            string query = TbFilterSearch.Text?.Trim().ToLowerInvariant();
            bool isFiltered = !string.IsNullOrEmpty(query);

            foreach (DreamControl control in PanelDreams.Children.OfType<DreamControl>())
            {
                control.Visibility = IsMatch(control, query) ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private bool IsMatch(DreamControl ctrl, string q)
        {
            if (string.IsNullOrEmpty(q)) return true;

            var d = ctrl._dream;
            return (d.Title?.ToLower().Contains(q) ?? false) ||
                   (d.Body?.ToLower().Contains(q) ?? false) ||
                   (d.Location?.ToLower().Contains(q) ?? false) ||
                   (d.DateEvent?.Contains(q) ?? false) ||
                   (ctrl.TxtCreatedTimeRelative.Text.ToLower().Contains(q)) ||
                   ($"occurred:{d.IsOccurred}" == q);
        }

        #endregion

        #region Clipboard & Commands

        private async void BtnCopyAll_Click(object sender, RoutedEventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"User: {_client.Me.DisplayName} (@{_client.Me.Username})");
            sb.AppendLine($"Birthday: {_client.Me.Birthday}\n--- Dreams ---");

            var visibleDreams = PanelDreams.Children.OfType<DreamControl>()
                .Where(c => c.Visibility == Visibility.Visible)
                .Select(c => c._dream);

            foreach (var d in visibleDreams)
            {
                sb.AppendLine($"ID: {d.Id}");
                sb.AppendLine($"Time: {d.DateEvent} {d.DateHour}");
                sb.AppendLine($"Content: {d.Body}");
                sb.AppendLine();
            }

            Clipboard.SetText(sb.ToString());

            btnCopyAllLabel.Text = "✔ Done";
            await Task.Delay(1500);
            btnCopyAllLabel.Text = "📄 Copy all";
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            // Get default location from last dream that had one
            string lastLoc = PanelDreams.Children.OfType<DreamControl>()
                .FirstOrDefault(c => !string.IsNullOrWhiteSpace(c._dream.Location))?._dream.Location ?? "";

            var win = new DreamEditorWindow(_client, null, lastLoc);
            if (win.ShowDialog() == true)
            {
                AddDreamToUI(win.ResultDream, insertTop: true);
            }
        }

        #endregion

        #region Dream UI Helpers

        private async void AddDreamToUI(Dream dream, bool insertTop = false)
        {
            if (dream == null) return;

            var ctrl = new DreamControl(_client, _editable);
            ctrl.SetDream(dream);

            ctrl.EditRequested += d =>
            {
                var win = new DreamEditorWindow(_client, d, null);
                if (win.ShowDialog() == true) ctrl.SetDream(win.ResultDream);
            };

            ctrl.DeleteRequested += async d =>
            {
                if (MessageBox.Show("Delete this dream?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    await _client.DreamService.DeleteAsync(_username, d.Id);
                    PanelDreams.Children.Remove(ctrl);
                }
            };

            if (insertTop) PanelDreams.Children.Insert(0, ctrl);
            else PanelDreams.Children.Add(ctrl);
        }

        #endregion
    }
}