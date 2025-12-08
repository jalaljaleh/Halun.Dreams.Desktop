using Halun.Dreams.Net;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Halun.Dreams.Desktop
{
    /// <summary>
    /// Interaction logic for DreamsEditorPage.xaml
    /// </summary>
    public partial class DreamsEditorPage : Page
    {
        public Dream? ResultDream { get; private set; }
        private Dream _currentDream;

        public DreamsEditorPage()
        {
            InitializeComponent();

        }

        public void SetDream(Dream? editDream)
        {
            _currentDream = editDream ?? new Dream();

            InputLucidity.ValueChanged += InputLucidity_ValueChanged;
            InputImportance.ValueChanged += InputImportance_ValueChanged;

            var textBoxes = new TextBox[]
              {
                InputTitle,
                InputBody,
                InputOpinion,
                InputCause,
                InputInterpretation,
                InputPeople,
                InputLocation,
                InputPurpose,
                InputForeshadowing,
                InputNarration
              };

            foreach (var tb in textBoxes)
            {
                tb.TextChanged += (s, e) =>
                {
                    (s as TextBox).ApplyDirection();
                };
            }

            if (editDream != null)
            {
                InputTitle.Text = editDream.Title;
                InputBody.Text = editDream.Body;
                InputOpinion.Text = editDream.Opinion;
                InputCause.Text = editDream.Cause;
                InputInterpretation.Text = editDream.Interpretation;
                InputPeople.Text = editDream.People;
                InputForeshadowing.Text = editDream.Foreshadowing;
                InputNarration.Text = editDream.Narration;

                CheckOccurred.IsChecked = editDream.IsOccurred == 1;
                InputDateOccurred.Text = editDream.DateOccurred;
                InputDateHour.Text = editDream.DateHour;
                InputDateEvent.Text = editDream.DateEvent;
                InputImportance.Value = editDream.Importance ?? 0;

                InputLocation.Text = editDream.Location;
                InputPurpose.Text = editDream.Purpose;
                InputLucidity.Value = editDream.Lucidity;
                CheckPublic.IsChecked = editDream.IsPublic == 1;
                CheckSpoiled.IsChecked = editDream.IsSpoiler == 1;
                CheckLocked.IsChecked = editDream.IsLocked == 1;
                CheckIsimagination.IsChecked = editDream.IsImagination == 1;
            }
            else
            {

            }
        }

        private void InputImportance_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            TxtImportance.Text = $"Importance  | اهمیت :{InputImportance.Value} / 10";
        }

        private void InputLucidity_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            TxtLucidity.Text = $"Lucidity | شفافیت  : {InputLucidity.Value} / 10";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _currentDream.Title = InputTitle.Text;
            _currentDream.Body = InputBody.Text;
            _currentDream.Opinion = InputOpinion.Text;
            _currentDream.Cause = InputCause.Text;
            _currentDream.Interpretation = InputInterpretation.Text;
            _currentDream.Foreshadowing = InputForeshadowing.Text;
            _currentDream.Narration = InputNarration.Text;
            _currentDream.People = InputPeople.Text;

            _currentDream.DateHour = InputDateHour.Text;
            _currentDream.DateEvent = InputDateEvent.Text;
            _currentDream.DateOccurred = InputDateOccurred.Text;
            _currentDream.IsOccurred = CheckOccurred.IsChecked == true ? 1 : 0;

            _currentDream.Location = InputLocation.Text;
            _currentDream.Purpose = InputPurpose.Text;
            _currentDream.Lucidity = (int)InputLucidity.Value;
            _currentDream.Importance = (int)InputImportance.Value;
            _currentDream.IsPublic = CheckPublic.IsChecked == true ? 1 : 0;
            _currentDream.IsSpoiler = CheckSpoiled.IsChecked == true ? 1 : 0;
            _currentDream.IsLocked = CheckLocked.IsChecked == true ? 1 : 0;
            _currentDream.IsImagination = CheckIsimagination.IsChecked == true ? 1 : 0;

            ResultDream = _currentDream;
         
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
          
        }

        public void Close()
        {

        }
    }
}
