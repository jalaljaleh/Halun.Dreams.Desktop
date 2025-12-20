using Halun.Dreams.Desktop.Controls;
using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Color = System.Windows.Media.Color;

namespace Halun.Dreams.Desktop.Pages
{
    public partial class DreamsPage : Page
    {
        private readonly IDreamsClient _client;
        private readonly string _username;
        private readonly bool _useAuth;
        public bool isEditable = true;
        private int _currentPage = 1;
        private const int PageSize = 40;
        private bool _isLoading = false;
        private bool _hasMore = true;

        private readonly System.Windows.Threading.DispatcherTimer _searchDebounceTimer;

        // ==========================================================
        public DreamsPage(string username, IDreamsClient client, bool useAuth)
        {
            InitializeComponent();

            _client = client;
            _username = username;
            this._useAuth = useAuth;
            if (_client.Me.Username != _username || _useAuth is false)
            {
                isEditable = false;
                this.btnCreate.Visibility = Visibility.Collapsed;
            }

            TbProfile.Text = username + " Dreams";

            if (_username != client.Me.Username)
                btnCreate.Visibility = Visibility.Hidden;

            btnCreate.Click += BtnCreate_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnGoToEnd.Click += BtnGoToEnd_Click;
            btnCopyAll.Click += BtnCopyAll_Click;
            TbFilterSearch.TextChanged += TbFilterSearch_TextChanged;

            _searchDebounceTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(250)
            };
            _searchDebounceTimer.Tick += (s, e) =>
            {
                _searchDebounceTimer.Stop();
                ApplySearchFilter();
            };

            Scroller.ScrollChanged += Scroller_ScrollChanged;

            Refresh();

        }

        private async void BtnCopyAll_Click(object sender, RoutedEventArgs e)
        {
            string text = "dreams: \n";
            foreach (var ctrl in PanelDreams.Children.OfType<DreamControl>().Where(a => a.Visibility == Visibility.Visible))
            {
                var d = ctrl._dream;

                text += $"Id:\n{d.Id}\n";
                text += $"body:\n{d.Body}\n";
                text += $"time:\n{d.DateEvent}:{d.DateHour}\n";
                text += $"\n\n\n";
            }

            Clipboard.SetText(text);

            this.btnCopyAllLabel.Text = "✔️ Done ";
            await Task.Delay(2000);
            this.btnCopyAllLabel.Text = "📄 Copy all";
        }

        private async void BtnGoToEnd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                GridMain.IsEnabled = false;
                Scroller.ScrollChanged -= Scroller_ScrollChanged;

                do
                {
                    var res = await LoadNextPage();
                    if (res is false)
                        break;

                    Scroller.ScrollToEnd();
                    await Task.Delay(200);

                } while (_hasMore);
            }
            catch
            {

            }
            finally
            {
                Scroller.ScrollChanged += Scroller_ScrollChanged;
                GridMain.IsEnabled = true;
            }

        }

        // ==========================================================
        private async void Refresh()
        {
            _currentPage = 1;
            _hasMore = true;

            PanelDreams.Children.Clear();

            await LoadNextPage();
        }

        // ==========================================================
        TextBlock _error = new TextBlock()
        {
            Padding = new Thickness(100),
            Text = "Can't refresh new dreams, check your internet !",
            TextAlignment = TextAlignment.Center,
            FontSize = 20,
            Foreground = new SolidColorBrush(Color.FromRgb(255, 100, 100))
        };
        private async Task<bool> LoadNextPage()
        {
            if (_isLoading || !_hasMore)
                return true;

            _isLoading = true;

            try
            {
                var result = await _client.DreamService.GetAsync(
                    _username,
                    page: _currentPage,
                    limit: PageSize,
                    _useAuth
                );

                var dreams = result.Data;

                if (dreams.Count < PageSize)
                    _hasMore = false;

                AddControls(dreams);

                _currentPage++;

                if (PanelDreams.Children.OfType<TextBlock>().Any())
                    PanelDreams.Children.Remove(_error);
            }
            catch
            {
                if (!PanelDreams.Children.OfType<TextBlock>().Any())
                    PanelDreams.Children.Add(_error);
                return false;
            }
            finally
            {
                _isLoading = false;
            }
            return true;
        }

        // ==========================================================
        private async void Scroller_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            double endReached = e.VerticalOffset + e.ViewportHeight;

            if (endReached >= e.ExtentHeight - 50)
            {
                await LoadNextPage();
            }
        }

        // ==========================================================
        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => Refresh();

        // debounce search
        private void TbFilterSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Start();
        }

        // ==========================================================
        private void ApplySearchFilter()
        {
            string search = (TbFilterSearch?.Text ?? "").ToLowerInvariant();

            foreach (var ctrl in PanelDreams.Children.OfType<DreamControl>())
            {
                var d = ctrl._dream;
                bool match =
                    (!string.IsNullOrEmpty(d.Title) && d.Title.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(d.Body) && d.Body.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(d.Purpose) && d.Purpose.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(d.Cause) && d.Cause.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(d.Location) && d.Location.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(d.DateEvent) && d.DateEvent.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(d.People) && d.People.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(d.DateHour) && d.DateHour.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(d.Interpretation) && d.Interpretation.ToLower().Contains(search));

                ctrl.Visibility = match ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            var win = new DreamEditorWindow();
            if (win.ShowDialog() != true) return;

            var newDream = win.ResultDream;

            while (true)
            {
                try
                {
                    var saved = await _client.DreamService.CreateAsync(newDream);
                    AddControl(saved, scrollToTop: true);
                    break;
                }
                catch (Exception ex)
                {

                    Debug.WriteLine($"Create failed: {ex.Message}");
                    var retry = MessageBox.Show(
                        "Error creating new dream, please try again!",
                        "Error",
                        MessageBoxButton.RetryCancel,
                        MessageBoxImage.Error);

                    if (retry != MessageBoxResult.Retry) break;

                }
            }

        }


        // ==========================================================
        public void AddControls(List<Dream> dreams)
        {
            foreach (var dream in dreams)
                AddControl(dream, scrollToTop: false);
        }

        public void AddControl(Dream dream, bool scrollToTop = false)
        {
            var ctrl = new DreamControl(_client, this.isEditable);
            ctrl.SetDream(dream);

            if (_username != _client.Me.Username)
            {
                ctrl.BtnEdit.Visibility = Visibility.Hidden;
                ctrl.BtnDelete.Visibility = Visibility.Hidden;
            }

            // === Edit ===
            ctrl.EditRequested += async (d) =>
            {
                var win = new DreamEditorWindow(d);
                if (win.ShowDialog() == true)
                {
                    var updated = win.ResultDream;
                    await _client.DreamService.UpdateAsync(_username, updated.Id, updated);
                    ctrl.SetDream(updated);
                }
            };

            // === Delete ===
            ctrl.DeleteRequested += async d =>
            {
                if (MessageBox.Show("Delete this dream?", "Confirm", MessageBoxButton.YesNo)
                    == MessageBoxResult.Yes)
                {
                    await _client.DreamService.DeleteAsync(_client.Me.Username, d.Id);
                    PanelDreams.Children.Remove(ctrl);
                }
            };
            if (scrollToTop)
                PanelDreams.Children.Insert(0, ctrl);
            else
                PanelDreams.Children.Add(ctrl);

        }
    }
}
