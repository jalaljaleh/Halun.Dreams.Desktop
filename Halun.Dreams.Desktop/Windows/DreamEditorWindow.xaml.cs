using Halun.Dreams.Desktop.Helpers;
using Halun.Dreams.Net;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Halun.Dreams.Desktop.Windows
{
    public partial class DreamEditorWindow : Window
    {
        public Dream? ResultDream { get; private set; }
        private readonly Dream _dream;

        public DreamEditorWindow(Dream? editDream = null)
        {
            InitializeComponent();

            _dream = editDream ?? new Dream();
            Title = editDream is null
                ? "Creating New Dream"
                : $"Editing Dream - {editDream.Title}";

            SizeToContent = SizeToContent.Manual;
            StateChanged += OnStateChanged;

            InitSliders();
            InitTextDirection();
            LoadDream(editDream);
        }

        // -------------------- INIT --------------------

        private void InitSliders()
        {
            InputLucidity.ValueChanged += (_, _) => TxtLucidity.Text = $"Lucidity | شفافیت : {InputLucidity.Value} / 10";

            InputImportance.ValueChanged += (_, _) =>  TxtImportance.Text = $"Importance | اهمیت : {InputImportance.Value} / 10";
        }

        private void InitTextDirection()
        {
            foreach (var tb in new[]
            {
                InputTitle, InputBody, InputOpinion, InputCause,
                InputInterpretation, InputPeople, InputLocation,
                InputPurpose, InputForeshadowing, InputNarration
            })
            {
                tb.TextChanged += (s, _) => (s as TextBox)?.ApplyDirection();
            }
        }

        // -------------------- LOAD --------------------

        private void LoadDream(Dream? d)
        {
            if (d is null) return;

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

        // -------------------- SAVE --------------------

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs()) return;

            _dream.Title = InputTitle.Text;
            _dream.Body = InputBody.Text;
            _dream.Opinion = InputOpinion.Text;
            _dream.Cause = InputCause.Text;
            _dream.Interpretation = InputInterpretation.Text;
            _dream.Foreshadowing = InputForeshadowing.Text;
            _dream.Narration = InputNarration.Text;
            _dream.People = InputPeople.Text;

            _dream.DateEvent = InputDateEvent.Text;
            _dream.DateHour = InputDateHour.Text;
            _dream.DateOccurred = InputDateOccurred.Text;

            _dream.Location = InputLocation.Text;
            _dream.Purpose = InputPurpose.Text;

            _dream.Lucidity = (int)InputLucidity.Value;
            _dream.Importance = (int)InputImportance.Value;

            _dream.IsOccurred = CheckOccurred.IsChecked == true ? 1 : 0;
            _dream.IsPublic = CheckPublic.IsChecked == true ? 1 : 0;
            _dream.IsSpoiler = CheckSpoiled.IsChecked == true ? 1 : 0;
            _dream.IsLocked = CheckLocked.IsChecked == true ? 1 : 0;
            _dream.IsImagination = CheckIsimagination.IsChecked == true ? 1 : 0;

            ResultDream = _dream;
            DialogResult = true;
            Close();
        }

        // -------------------- VALIDATION --------------------

        private bool ValidateInputs()
        {
            bool ok = true;

            ok &= ValidateHour(InputDateHour);
            ok &= ValidatePersianDate(InputDateEvent);

            if (CheckOccurred.IsChecked == true)
                ok &= ValidatePersianDate(InputDateOccurred);

            return ok;
        }

        private bool ValidateHour(TextBox tb)
        {
            var parts = tb.Text.Split(':');
            bool valid =
                parts.Length == 2 &&
                int.TryParse(parts[0], out int h) &&
                int.TryParse(parts[1], out int m) &&
                h is >= 0 and <= 23 &&
                m is >= 0 and <= 59;

            SetBorder(tb, valid);
            return valid;
        }

        private bool ValidatePersianDate(TextBox tb)
        {
            bool valid = DateConverter.TryParsePersian(tb.Text.Trim(), out _);
            SetBorder(tb, valid);
            return valid;
        }

        private static void SetBorder(Control c, bool valid)
        {
            c.BorderBrush = valid ? Brushes.Green : Brushes.Red;
            c.BorderThickness = valid ? new Thickness(0) : new Thickness(1.5);
        }

        // -------------------- WINDOW CHROME --------------------

        private void Cancel_Click(object _, RoutedEventArgs __)
        {
            DialogResult = false;
            Close();
        }

        private void Min_Click(object _, RoutedEventArgs __) =>
            WindowState = WindowState.Minimized;

        private void MaxRestore_Click(object _, RoutedEventArgs __)
        {
            bool normal = WindowState == WindowState.Normal;
            WindowState = normal ? WindowState.Maximized : WindowState.Normal;
            MaxHeight = normal ? SystemParameters.WorkArea.Height : double.PositiveInfinity;
            MaxWidth = normal ? SystemParameters.WorkArea.Width : double.PositiveInfinity;
        }

        private void OnStateChanged(object? _, EventArgs __)
        {
            bool max = WindowState == WindowState.Maximized;
            IconMax.Visibility = max ? Visibility.Collapsed : Visibility.Visible;
            IconRestore.Visibility = max ? Visibility.Visible : Visibility.Collapsed;
        }

        private void TitleArea_MouseLeftButtonDown(object _, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
                MaxRestore_Click(_, e);
            else
                DragMove();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            Desktop.Utils.WindowMaximizationHelper.EnsureMaximizedBounds(this);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }



    }
}
