using Halun.Dreams.Desktop.Controls;
using Halun.Dreams.Desktop.Helpers;
using Halun.Dreams.Net;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Halun.Dreams.Desktop.Windows
{
    public partial class DreamEditorWindow : Window
    {
        private readonly IDreamsClient _client;
        private readonly Dream _dream;
        private readonly bool _isNewDream;

        public Dream? ResultDream { get; private set; }

        public DreamEditorWindow(IDreamsClient client, Dream? editDream = null, string defaultLocation = "")
        {
            InitializeComponent();

            _client = client;
            _isNewDream = editDream is null;
            _dream = editDream ?? new Dream();

            SetupUI(defaultLocation);
            InitializeEventHandlers();

            SetMoonPhase(InputDateEvent.Text);
        }

        #region Initialization

        private void SetupUI(string defaultLocation)
        {
            // Set Titles and Button labels
            Title = _isNewDream ? "Creating New Dream" : $"Editing Dream - {_dream.Title}";
            BtnSave.Content = _isNewDream ? "Create" : "Update";

            if (_isNewDream)
            {
                InputDateEvent.Text = DateTime.Now.ToPersianString();
                InputDateHour.Text = DateTime.Now.ToString("HH:mm");
                if (!string.IsNullOrWhiteSpace(defaultLocation))
                    InputLocation.Text = defaultLocation;
            }
            else
            {
                MapModelToUi(_dream);
            }

            SizeToContent = SizeToContent.Manual;
            StateChanged += OnStateChanged;
        }
        private void SetMoonPhase(string datetime)
        {
            if (DateConverter.TryParsePersian(datetime, out DateTime dateTime))
            {
                Moon.IsEnabled = true;
                Moon.Phase = MoonPhaseCalculator.GetPhase(dateTime.ToUniversalTime());
            }
            else
                Moon.IsEnabled = false;
        }
        private void SetMoonOccurredPhase(string datetime)
        {
            if (DateConverter.TryParsePersian(datetime, out DateTime dateTime))
            {
                MoonOccurred.IsEnabled = true;
                MoonOccurred.Phase = MoonPhaseCalculator.GetPhase(dateTime.ToUniversalTime());
            }
            else
                MoonOccurred.IsEnabled = false;
        }
        private void InitializeEventHandlers()
        {
            // Sliders
            InputLucidity.ValueChanged += (_, _) => TxtLucidity.Text = $"Lucidity | شفافیت : {InputLucidity.Value} / 10";
            InputImportance.ValueChanged += (_, _) => TxtImportance.Text = $"Importance | اهمیت : {InputImportance.Value} / 10";

            // Auto-Direction for Persian/English mixed text
            var textInputs = new[] {
                InputTitle, InputBody, InputOpinion, InputCause, InputInterpretation,
                InputPeople, InputLocation, InputPurpose, InputForeshadowing, InputNarration
            };
            foreach (var tb in textInputs)
                tb.TextChanged += (s, _) => (s as TextBox)?.ApplyDirection();

            InputDateEvent.TextChanged += (s, e) => SetMoonPhase(InputDateEvent.Text);
            InputDateOccurred.TextChanged += (s, e) => SetMoonOccurredPhase(InputDateOccurred.Text);

            BtnEventDateToday.Click += (s, e) => InputDateEvent.Text = DateTime.Now.ToPersianString();
            BtnEventDateHour.Click += (s, e) => InputDateHour.Text = DateTime.Now.ToString("HH:mm");

            BtnOccurredDateToday.Click += (s, e) => InputDateOccurred.Text = DateTime.Now.ToPersianString();

            BtnSave.Click += Save_Click;
            BtnCancel.Click += (s, e) => Close();
            //BtnAi.Click += async(s, e) =>
            //{

            //    InputInterpretation.Text = "در حال دریافت تعبیر از هوش مصنوعی...";

            //    var res= await AiChatService.QueryAsync(
            //        "خواب داده شده را تعبیر کن و از علم روانشناسی پرهیز کن. بر اساس نمادگرایی و بر اساس علمای اسلامی تعبیر کن.",
            //        $"{InputBody.Text}","0");

            //    InputInterpretation.Text = res;

            //};
        }

        #endregion

        #region Data Mapping

        private void MapModelToUi(Dream d)
        {
            InputTitle.Text = d.Title;
            InputBody.Text = d.Body;
            InputOpinion.Text = d.Opinion;
            InputCause.Text = d.Cause;
            InputInterpretation.Text = d.Interpretation;
            InputPeople.Text = d.People;
            InputForeshadowing.Text = d.Foreshadowing;
            InputNarration.Text = d.Narration;
            InputDateEvent.Text = d.DateEvent;
            InputDateHour.Text = d.DateHour;
            InputDateOccurred.Text = d.DateOccurred;
            InputLocation.Text = d.Location;
            InputPurpose.Text = d.Purpose;
            InputLucidity.Value = d.Lucidity;
            InputImportance.Value = d.Importance ?? 0;

            CheckOccurred.IsChecked = d.IsOccurred == 1;
            CheckPublic.IsChecked = d.IsPublic == 1;
            CheckSpoiled.IsChecked = d.IsSpoiler == 1;
            CheckLocked.IsChecked = d.IsLocked == 1;
            CheckIsimagination.IsChecked = d.IsImagination == 1;
        }

        private void MapUiToModel(Dream d)
        {
            d.Title = InputTitle.Text;
            d.Body = InputBody.Text;
            d.Opinion = InputOpinion.Text;
            d.Cause = InputCause.Text;
            d.Interpretation = InputInterpretation.Text;
            d.Foreshadowing = InputForeshadowing.Text;
            d.Narration = InputNarration.Text;
            d.People = InputPeople.Text;
            d.DateEvent = InputDateEvent.Text;
            d.DateHour = InputDateHour.Text;
            d.DateOccurred = InputDateOccurred.Text;
            d.Location = InputLocation.Text;
            d.Purpose = InputPurpose.Text;
            d.Lucidity = (int)InputLucidity.Value;
            d.Importance = (int)InputImportance.Value;

            d.IsOccurred = CheckOccurred.IsChecked == true ? 1 : 0;
            d.IsPublic = CheckPublic.IsChecked == true ? 1 : 0;
            d.IsSpoiler = CheckSpoiled.IsChecked == true ? 1 : 0;
            d.IsLocked = CheckLocked.IsChecked == true ? 1 : 0;
            d.IsImagination = CheckIsimagination.IsChecked == true ? 1 : 0;
        }

        #endregion

        #region Actions & Persistence

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs()) return;

            MapUiToModel(_dream);
            SetBusyState(true);

            try
            {
                if (_isNewDream)
                {
                    ResultDream = await _client.DreamService.CreateAsync(_dream);
                }
                else
                {
                    await _client.DreamService.UpdateAsync(_client.Me.Username, _dream.Id, _dream);
                    ResultDream = _dream;
                }

                DialogResult = true;
                Close();
            }
            catch (Exception err)
            {
                LabelStatus.Text = $"Error: {err.Message}";
                BtnSave.Content = "Retry";
                await Task.Delay(3000);
                SetBusyState(false);
            }
        }

        private void SetBusyState(bool isBusy)
        {
            GridBody.IsEnabled = !isBusy;
            MainScroller.Visibility = isBusy ? Visibility.Hidden : Visibility.Visible;
            LabelStatus.Visibility = isBusy ? Visibility.Visible : Visibility.Collapsed;

            if (isBusy)
            {
                LabelStatus.Text = _isNewDream ? "در حال ایجاد رویای جدید..." : "در حال اعمال تغییرات...";
                BtnSave.Content = _isNewDream ? "Creating" : "Editing";
            }
        }

        #endregion

        #region Validation

        private bool ValidateInputs()
        {
            bool isHourValid = ValidateHour(InputDateHour);
            bool isEventDateValid = ValidatePersianDate(InputDateEvent);
            bool isOccurredDateValid = true;

            if (CheckOccurred.IsChecked == true)
                isOccurredDateValid = ValidatePersianDate(InputDateOccurred);

            return isHourValid && isEventDateValid && isOccurredDateValid;
        }

        private bool ValidateHour(TextBox tb)
        {
            var parts = tb.Text.Split(':');
            bool valid = parts.Length == 2 &&
                         int.TryParse(parts[0], out int h) &&
                         int.TryParse(parts[1], out int m) &&
                         h is >= 0 and <= 23 && m is >= 0 and <= 59;

            HighlightValidation(tb, valid);
            return valid;
        }

        private bool ValidatePersianDate(TextBox tb)
        {
            bool valid = DateConverter.TryParsePersian(tb.Text.Trim(), out _);
            HighlightValidation(tb, valid);
            return valid;
        }

        private void HighlightValidation(Control c, bool isValid)
        {
            c.BorderBrush = isValid ? Brushes.Green : Brushes.Red;
            c.BorderThickness = new Thickness(isValid ? 0 : 1.5);
        }

        #endregion

        #region Window Controls

        private void Close_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
        private void Min_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void MaxRestore_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Normal)
            {
                MaxHeight = SystemParameters.WorkArea.Height;
                MaxWidth = SystemParameters.WorkArea.Width;
                WindowState = WindowState.Maximized;
            }
            else
            {
                WindowState = WindowState.Normal;
            }
        }

        private void OnStateChanged(object? sender, EventArgs e)
        {
            bool isMaximized = WindowState == WindowState.Maximized;
            IconMax.Visibility = isMaximized ? Visibility.Collapsed : Visibility.Visible;
            IconRestore.Visibility = isMaximized ? Visibility.Visible : Visibility.Collapsed;
        }

        private void TitleArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2) MaxRestore_Click(sender, e);
            else DragMove();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            Desktop.Utils.WindowMaximizationHelper.EnsureMaximizedBounds(this);
        }

        #endregion
    }
}