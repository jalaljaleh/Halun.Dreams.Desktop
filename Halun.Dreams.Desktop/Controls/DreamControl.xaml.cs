using Halun.Dreams.Desktop.Helpers;
using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Halun.Dreams.Desktop.Controls
{
    public partial class DreamControl : UserControl
    {
        public event Action<Dream>? EditRequested;
        public event Action<Dream>? DeleteRequested;

        public Dream _dream = new();
        private readonly IDreamsClient _client;
        private bool _isLocked = false;
        private bool _isExpanded = false;

        public DreamControl(IDreamsClient client, bool isEditable)
        {
            _client = client;
            InitializeComponent();

            // Set Permissions
            BtnDelete.Visibility = isEditable ? Visibility.Visible : Visibility.Collapsed;
            BtnEdit.Visibility = isEditable ? Visibility.Visible : Visibility.Collapsed;

            // Wire up static events
            BtnSpoiler.Click += BtnSpoiler_Click;
            BtnLock.Click += BtnLock_Click;
            BtnCopy.Click += BtnCopy_Click;
            BtnEdit.Click += (s, e) => EditRequested?.Invoke(_dream);
            BtnDelete.Click += (s, e) => DeleteRequested?.Invoke(_dream);

            this.BorderMain.MouseLeftButtonDown += (s, e) => ToggleExpand();
        }

        public void SetDream(Dream dream)
        {
            _dream = dream ?? new Dream();

            // 1. Security & Visibility States
            ApplyLock(_dream.IsLocked == 1);
            ApplySpoiler(_dream.IsSpoiler == 1);

            // 2. Text Content
            TxtTitle.Text = string.IsNullOrWhiteSpace(_dream.Title) ? "[Untitled]" : _dream.Title;
            TxtDisplayName.Text = _dream.Owner?.Username ?? _client.Me.Username;

            UpdateField(PanelBody, TxtBody, _dream.Body);
            UpdateField(PanelPurpose, TxtPurpose, _dream.Purpose);
            UpdateField(PanelOpinion, TxtOpinion, _dream.Opinion);
            UpdateField(PanelCause, TxtCause, _dream.Cause);
            UpdateField(PanelInterpretation, TxtInterpretation, _dream.Interpretation);
            UpdateField(PanelForeshadowing, TxtForeshadowing, _dream.Foreshadowing);
            UpdateField(PanelNarration, TxtNarration, _dream.Narration);
            UpdateField(PanelPeople, TxtPeople, _dream.People);

            // 3. Metadata & Dates
            SetupDateInfo();
            SetupAgeAndOccurrence();

            // 4. Visual Styling (Lucidity/Imagination)
            ApplyLucidityStyling();
            BorderParent.Opacity = _dream.IsImagination == 1 ? 0.5 : 1.0;

            ApplyFlowDirectionPerElement();
        }

        #region UI Logic Helpers

        private void UpdateField(FrameworkElement panel, TextBlock textControl, string? value)
        {
            bool hasValue = !string.IsNullOrWhiteSpace(value);
            panel.Visibility = hasValue ? Visibility.Visible : Visibility.Collapsed;
            if (hasValue) textControl.Text = value;
        }

        private void SetupDateInfo()
        {
            if (string.IsNullOrWhiteSpace(_dream.DateEvent))
            {
                TxtDate.Text = "No date";
                TxtCreatedTimeRelative.Text = "";
            }
            else
            {
                // moon
                if (DateConverter.TryParsePersian(_dream.DateEvent, out DateTime dateTime))
                {
                    Moon.Visibility = Visibility.Visible;
                    Moon.Phase = MoonPhaseCalculator.GetPhase(dateTime.ToUniversalTime());
                }
                else
                    Moon.Visibility = Visibility.Hidden;

                // moon occurred
                if (_dream.IsOccurred == 1 && DateConverter.TryParsePersian(_dream.DateOccurred, out DateTime dateTimeOccurred))
                {
                    MoonOccurred.Visibility = Visibility.Visible;
                    MoonOccurred.Phase = MoonPhaseCalculator.GetPhase(dateTimeOccurred.ToUniversalTime());
                }
                else
                    MoonOccurred.Visibility = Visibility.Hidden;

                TxtDate.Text = $"{_dream.DateEvent} : {_dream.DateHour ?? "00:00"}";
                try
                {
                    TxtCreatedTimeRelative.FlowDirection = FlowDirection.RightToLeft;
                    var diff = DateConverter.GetPersianDiff(_dream.DateEvent, DateTime.Now.ToPersianString());
                    TxtCreatedTimeRelative.Text = diff.ToRelativeString();
                }
                catch { TxtCreatedTimeRelative.Text = ""; }
            }

            TxtLocation.Text = string.IsNullOrWhiteSpace(_dream.Location) ? "Unknown" : _dream.Location;
            TxtImporatnce.Text = _dream.Importance.ToString();
            TxtLucidity.Text = _dream.Lucidity > 0 ? $" {_dream.Lucidity}" : "";
            TxtIsImagination.Text = _dream.IsImagination == 0 ? "No" : "Yes";
        }

        private void SetupAgeAndOccurrence()
        {
            // Occurrence logic
            if (_dream.IsOccurred == 1)
            {
                BorderParent.BorderThickness = new Thickness(2);
                try
                {
                    var ageShamsi = DateConverter.GetPersianDiff(_dream.DateEvent, _dream.DateOccurred).ToRelativeString("بعد");
                  //  var ageHijri = DateConverter.(_dream.DateEvent, _dream.DateOccurred).ToRelativeString("بعد");
                    TxtIsOccurred.Text = $" 🌘 قمری: ageHijri  | ☀️ شمسی: {ageShamsi}";
                }
                catch { TxtIsOccurred.Text = "Yes"; }
                TxtIsOccurred.FlowDirection = FlowDirection.RightToLeft;
            }
            else
            {
                BorderParent.BorderThickness = new Thickness(0);
                TxtIsOccurred.Text = "No";
            }

            // User Age logic
            try
            {
                var ageShamsi = DateConverter.GetPersianDiff(_client.Me.Birthday, _dream.DateEvent);
            //    var ageHijri = DateConverter.DiffHijri(_client.Me.Birthday, _dream.DateEvent);
                TxtUserAge.Text = $" 🌘 قمری: ageHijri  | ☀️ شمسی: {ageShamsi}";
                TxtUserAge.FlowDirection = FlowDirection.RightToLeft;
            }
            catch { TxtUserAge.Text = "---"; }
        }

        private void ApplyLucidityStyling()
        {
            double rawOpacity = _dream.Lucidity / 10.0;
            double opacity = Math.Clamp(rawOpacity, 0.08, 0.95);

            if (BorderMain.Background is SolidColorBrush scb)
            {
                scb.Opacity = opacity;
            }
            else
            {
                BorderMain.Background = new SolidColorBrush(Color.FromArgb((byte)(opacity * 255), 0, 0, 0));
            }
        }

        #endregion

        #region Actions

        private async void BtnCopy_Click(object sender, RoutedEventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Title: {_dream.Title}");
            sb.AppendLine($"Body: {_dream.Body}");
            sb.AppendLine($"Location: {_dream.Location}");
            sb.AppendLine($"Date: {_dream.DateEvent} {_dream.DateHour}");

            Clipboard.SetText(sb.ToString());

            BtnCopyLabel.Text = "Copied To Clipboard";
            await Task.Delay(2000);
            BtnCopyLabel.Text = "Copy";
        }

        private void BtnLock_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow(_client, LoginWindow.LoginType.Lock);
            if (login.ShowDialog() == true)
            {
                ApplyLock(false);
            }
        }

        private void BtnSpoiler_Click(object sender, RoutedEventArgs e)
        {
            ApplySpoiler(TxtTitle.Visibility == Visibility.Visible);

            // Auto-hide after 3 seconds
            Task.Delay(3000).ContinueWith(_ =>
                Dispatcher.Invoke(() => ApplySpoiler(true)),
                TaskScheduler.FromCurrentSynchronizationContext());
        }

        public void ApplySpoiler(bool isHidden)
        {
            TxtTitle.Visibility = isHidden ? Visibility.Hidden : Visibility.Visible;
            BtnSpoiler.Visibility = isHidden ? Visibility.Visible : Visibility.Hidden;
        }

        public void ApplyLock(bool locked)
        {
            _isLocked = locked;
            if (locked)
            {
                BtnLock.HorizontalAlignment = HorizontalAlignment.Stretch;
                BtnLock.Visibility = Visibility.Visible;
                if (_isExpanded) ToggleExpand(true);
                BtnLockLabel.Text = "🔒";
            }
            else
            {
                BtnLock.Visibility = _dream.IsLocked == 1 ? Visibility.Visible : Visibility.Collapsed;
                BtnLock.HorizontalAlignment = HorizontalAlignment.Right;
                BtnLockLabel.Text = "🔓";
            }
        }

        public void ToggleExpand(bool force = false)
        {
            if (!force && _isLocked) return;

            string expandKey = _isExpanded ? "CollapseBox" : "ExpandBox";
            string otherKey = _isExpanded ? "ExpandBox" : "CollapseBox";

            if (TryFindResource(otherKey) is Storyboard otherSb) otherSb.Stop(this);
            if (TryFindResource(expandKey) is Storyboard sb) sb.Begin(this, true);

            _isExpanded = !_isExpanded;
        }

        private void ApplyFlowDirectionPerElement() => TxtTitle.ApplyDirection();

        #endregion
    }
}