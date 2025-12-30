
using Halun.Dreams.Desktop.Helpers;
using Halun.Dreams.Desktop.Windows;
using Halun.Dreams.Net;
using System;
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

        public Dream _dream;
        private readonly IDreamsClient _client;
        bool isEditable;
        public DreamControl(IDreamsClient client, bool isEditable)
        {
            _client = client;
            this.isEditable = isEditable;

            InitializeComponent();

            if (isEditable is false)
            {
                this.BtnDelete.Visibility = Visibility.Collapsed;
                this.BtnEdit.Visibility = Visibility.Collapsed;
            }

            this.BtnSpoiler.Click += BtnSpoiler_Click;
            this.BtnLock.Click += BtnLock_Click;
            this.BtnCopy.Click += BtnCopy_Click;

        }

        private async void BtnCopy_Click(object sender, RoutedEventArgs e)
        {
            string content = string.Empty;

            content += "\nTitle: " + _dream.Title;
            content += "\nBody: " + _dream.Body;
            content += "\nPurpose: " + _dream.Purpose;
            content += "\nNarration: " + _dream.Narration;
            content += "\nPeople: " + _dream.People;
            content += "\nInterpretation: " + _dream.Interpretation;

            content += "\nDateHour: " + _dream.DateHour;
            content += "\nCause: " + _dream.Cause;
            content += "\nDateEvent: " + _dream.DateEvent;
            content += "\nDateOccurred: " + _dream.DateOccurred;
            content += "\nLocation: " + _dream.Location;
            content += "\nOpinion: " + _dream.Opinion;
            content += "\nIs_Imagination: " + _dream.IsImagination;
            content += "\nImportance: " + _dream.Importance;



            Clipboard.SetText(content);

            this.BtnCopyLabel.Text = "Copied To Clipboard";
            await Task.Delay(2000);
            this.BtnCopyLabel.Text = "Copy";

        }

        private void BtnLock_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow(_client, LoginWindow.LoginType.Lock);
            var loginResult = login.ShowDialog();
            if ((loginResult.HasValue && loginResult.Value) is true)
            {
                ApplyLock(false);
            }
        }

        private void BtnSpoiler_Click(object sender, RoutedEventArgs e)
        {
            ApplySpoiler(TxtTitle.Visibility == Visibility.Visible);
            _ = Task.Run(async () =>
            {
                await Task.Delay(3000);
                this.Dispatcher.Invoke(() =>
                {
                    ApplySpoiler(true);
                });

            });
        }
        public void ApplySpoiler(bool spoiled)
        {
            if (spoiled)
            {
                TxtTitle.Visibility = Visibility.Hidden;
                BtnSpoiler.Visibility = Visibility.Visible;
            }
            else
            {
                TxtTitle.Visibility = Visibility.Visible;
                BtnSpoiler.Visibility = Visibility.Hidden;
            }
        }
        private bool _islocked = false;
        public void ApplyLock(bool locked)
        {
            _islocked = locked;
            if (locked && _dream.IsLocked == 1)
            {
                BtnLock.Visibility = Visibility.Visible;
                if (_isExpanded)
                    ToggleExpand(true);
                BtnLockLabel.Text = "🔒";
            }
            else
            {
                if (_dream.IsLocked == 0)
                {
                    BtnLock.Visibility = Visibility.Collapsed;
                }
                else
                    BtnLockLabel.Text = "🔓";

            }
        }
        public void SetDream(Dream dream)
        {
            _dream = dream ?? new Dream();

            ApplyLock(_dream.IsLocked == 1);

            ApplySpoiler(_dream.IsSpoiler == 1);

            TxtTitle.Text = string.IsNullOrWhiteSpace(_dream.Title) ? "[Untitled]" : _dream.Title;

            // owner profile
            if (_dream.Owner is null)
                TxtDisplayName.Text = _client.Me.Username;
            else
                TxtDisplayName.Text = _dream.Owner.Username;

            // BODY
            if (string.IsNullOrWhiteSpace(_dream.Body))
                PanelBody.Visibility = Visibility.Collapsed;
            else
                TxtBody.Text = _dream.Body;

            // PURPOSE
            if (string.IsNullOrWhiteSpace(_dream.Purpose))
            {
                PanelPurpose.Visibility = Visibility.Collapsed;
                TxtPurpose.Text = string.Empty;
            }
            else
            {
                PanelPurpose.Visibility = Visibility.Visible;
                TxtPurpose.Text = _dream.Purpose;
            }

            // OPINION
            if (string.IsNullOrWhiteSpace(_dream.Opinion))
            {
                PanelOpinion.Visibility = Visibility.Collapsed;
                TxtOpinion.Text = string.Empty;
            }
            else
            {
                PanelOpinion.Visibility = Visibility.Visible;
                TxtOpinion.Text = _dream.Opinion;
            }

            // CAUSE
            if (string.IsNullOrWhiteSpace(_dream.Cause))
            {
                PanelCause.Visibility = Visibility.Collapsed;
                TxtCause.Text = string.Empty;
            }
            else
            {
                PanelCause.Visibility = Visibility.Visible;
                TxtCause.Text = _dream.Cause;
            }

            // INTERPRETATION
            if (string.IsNullOrWhiteSpace(_dream.Interpretation))
                PanelInterpretation.Visibility = Visibility.Collapsed;
            else
            {
                PanelInterpretation.Visibility = Visibility.Visible;
                TxtInterpretation.Text = _dream.Interpretation;
            }
            // Foreshadowing
            if (string.IsNullOrWhiteSpace(_dream.Foreshadowing))
                PanelForeshadowing.Visibility = Visibility.Collapsed;
            else
            {
                PanelForeshadowing.Visibility = Visibility.Visible;
                TxtForeshadowing.Text = _dream.Foreshadowing;
            }

            // Foreshadowing
            if (string.IsNullOrWhiteSpace(_dream.Narration))
                PanelNarration.Visibility = Visibility.Collapsed;
            else
            {
                PanelNarration.Visibility = Visibility.Visible;
                TxtNarration.Text = _dream.Narration;
            }


            // PEOPLE
            if (string.IsNullOrWhiteSpace(_dream.People))
            {
                PanelPeople.Visibility = Visibility.Collapsed;
                TxtPeople.Text = string.Empty;
            }
            else
            {
                PanelPeople.Visibility = Visibility.Visible;
                TxtPeople.Text = _dream.People;
            }

            // DATE
            if (string.IsNullOrWhiteSpace(_dream.DateEvent))
            {
                TxtDate.Text = "No date";
            }
            else
            {
                TxtDate.Text = _dream.DateEvent + " : " + (_dream.DateHour ?? "00:00");


                try
                {
                    TxtCreatedTimeRelative.FlowDirection = FlowDirection.RightToLeft;
                    TxtCreatedTimeRelative.Text = DateConverter.DiffPersian(_dream.DateEvent, DateConverter.NowToPersianDate()).ToRelativeString();
                }
                catch
                {
                    TxtCreatedTimeRelative.Text = "";
                }
            }






            // LOCATION
            if (string.IsNullOrWhiteSpace(_dream.Location))
                TxtLocation.Text = "Unknown";
            else
                TxtLocation.Text = _dream.Location;

            // TxtImporatnce
            if (string.IsNullOrWhiteSpace(_dream.Importance.ToString()))
                TxtImporatnce.Text = "0";
            else
                TxtImporatnce.Text = _dream.Importance.ToString();

            TxtIsImagination.Text = _dream.IsImagination == 0 ? "No" : "Yes";


            // LUCIDITY (treat 0 as "no value" and collapse lucidity part if you prefer)
            if (_dream.Lucidity <= 0)
                TxtLucidity.Text = string.Empty;
            // If you had a containing panel for lucidity, collapse it; assuming it's inline, we hide text
            else
                TxtLucidity.Text = $"Lucidity: {_dream.Lucidity}";

            // IS_OCCURRED
            if (_dream.IsOccurred == 1)
            {
                BorderParent.BorderThickness = new Thickness(2);

                if (!string.IsNullOrWhiteSpace(_dream.DateEvent) || !string.IsNullOrWhiteSpace(_dream.DateOccurred))
                {
                    try
                    {
                        var ageShamsi = DateConverter.DiffPersian(_dream.DateEvent, _dream.DateOccurred).ToRelativeString("بعد");

                        var ageHijri = DateConverter.DiffHijri(_dream.DateEvent, _dream.DateOccurred).ToRelativeString("بعد");

                        TxtIsOccurred.Text = $" 🌘 قمری: {ageHijri}  | ☀️ شمسی: {ageShamsi}";
                    }
                    catch
                    {
                        TxtIsOccurred.Text = _dream.DateOccurred + $" err";
                    }
                }
                else TxtIsOccurred.Text = $"Yes";

                TxtIsOccurred.FlowDirection = FlowDirection.RightToLeft;
            }
            else
            {
                BorderParent.BorderThickness = new Thickness(0);
                TxtIsOccurred.Text = "No";
            }





            // Age
            if (string.IsNullOrWhiteSpace(_dream.DateEvent) || string.IsNullOrWhiteSpace(_client.Me.Birthday))
                TxtLocation.Text = "0";
            else
            {
                try
                {
                    var ageShamsi = DateConverter.DiffPersian(_client.Me.Birthday, _dream.DateEvent);

                    var ageHijri = DateConverter.DiffHijri(_client.Me.Birthday, _dream.DateEvent);

                    TxtUserAge.Text = $" 🌘 قمری: {ageHijri}  | ☀️ شمسی: {ageShamsi}";

                    TxtUserAge.FlowDirection = FlowDirection.RightToLeft;
                }
                catch
                {
                    TxtUserAge.Text = "000";

                }
            }





            // OPTIONAL: adjust BorderMain background opacity based on lucidity
            // clamp lucidity-based opacity between 0.08 and 0.95 for visual safety
            double rawOpacity = (_dream.Lucidity / 5.0); // 0..1 if lucidity is 0..5
            double opacity = Math.Max(0.08, Math.Min(0.95, rawOpacity));
            if (BorderMain.Background is SolidColorBrush scb)
            {
                // preserve color, only change Opacity
                scb.Opacity = opacity;
            }
            else
            {
                // fallback: set a semi-transparent overlay brush
                BorderMain.Background = new SolidColorBrush(Color.FromArgb((byte)(opacity * 255), 0, 0, 0));
            }

            ApplyFlowDirectionPerElement();
        }

        private void ApplyFlowDirectionPerElement()
        {
            TxtTitle.ApplyDirection();
            //PanelContent.FlowDirection = TxtBody.GetDirection();
            //PanelPurpose.FlowDirection = TxtPurpose.GetDirection();
            //PanelOpinion.FlowDirection = TxtOpinion.GetDirection();
            //PanelCause.FlowDirection = TxtCause.GetDirection();
            //PanelInterpretation.FlowDirection = TxtInterpretation.GetDirection();
            //PanelPeople.FlowDirection = TxtPeople.GetDirection();

        }
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            EditRequested?.Invoke(_dream);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            DeleteRequested?.Invoke(_dream);
        }
        private bool _isExpanded = false;

        private void ToggleExpand(object sender, MouseButtonEventArgs e)
        {
            ToggleExpand();
        }

        // Public toggle method so you can call it from code too
        public void ToggleExpand(bool force = false)
        {
            if (!force && _islocked) return;

            var expandKey = _isExpanded ? "CollapseBox" : "ExpandBox";
            if (TryFindResource(expandKey) is Storyboard sb)
            {
                // Stop the opposite storyboard if running, then begin the requested one
                var otherKey = _isExpanded ? "ExpandBox" : "CollapseBox";
                if (TryFindResource(otherKey) is Storyboard otherSb)
                {
                    otherSb.Stop(this);
                }

                sb.Begin(this, true);
            }

            _isExpanded = !_isExpanded;
        }
    }
}
