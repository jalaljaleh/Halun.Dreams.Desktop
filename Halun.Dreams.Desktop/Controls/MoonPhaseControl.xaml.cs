using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Halun.Dreams.Desktop.Controls
{
    public partial class MoonPhaseControl : UserControl
    {
        private const double CenterX = 50.0;
        private const double CenterY = 50.0;
        private const double Radius = 49.5;

        public MoonPhaseControl()
        {
            InitializeComponent();
            UpdateShadowGeometry(Phase);
        }

        #region Dependency Properties

        public static readonly DependencyProperty MoonAtmosphereColorProperty =
            DependencyProperty.Register(
                nameof(MoonAtmosphereColor),
                typeof(Color),
                typeof(MoonPhaseControl),
                new PropertyMetadata((Color)ColorConverter.ConvertFromString("#66FFFFFF")));

        public Color MoonAtmosphereColor
        {
            get => (Color)GetValue(MoonAtmosphereColorProperty);
            set => SetValue(MoonAtmosphereColorProperty, value);
        }


        public static readonly DependencyProperty PhaseProperty =
            DependencyProperty.Register(
                nameof(Phase),
                typeof(double),
                typeof(MoonPhaseControl),
                new PropertyMetadata(0.0, OnPhaseChanged));

        public double Phase
        {
            get => (double)GetValue(PhaseProperty);
            set => SetValue(PhaseProperty, value);
        }

        // Internal property used to drive the animation frames
        private static readonly DependencyProperty InternalAnimatedPhaseProperty =
            DependencyProperty.Register(
                "InternalAnimatedPhase",
                typeof(double),
                typeof(MoonPhaseControl),
                new PropertyMetadata(0.0, (d, e) => ((MoonPhaseControl)d).UpdateShadowGeometry((double)e.NewValue)));

        private static void OnPhaseChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is MoonPhaseControl control)
            {
                double targetPhase = (double)e.NewValue;

                // Animate from current visual state to the new Phase value
                DoubleAnimation animation = new DoubleAnimation
                {
                    To = targetPhase,
                    Duration = TimeSpan.FromMilliseconds(600), // Smooth transition speed
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
                };

                control.BeginAnimation(InternalAnimatedPhaseProperty, animation);
            }
        }

        #endregion

        private void UpdateShadowGeometry(double phase)
        {
            // Ensure phase wraps correctly 0..1
            phase = phase - Math.Floor(phase);

            StreamGeometry geometry = new StreamGeometry();
            geometry.FillRule = FillRule.EvenOdd;

            using (StreamGeometryContext ctx = geometry.Open())
            {
                Point top = new Point(CenterX, CenterY - Radius);
                Point bottom = new Point(CenterX, CenterY + Radius);

                double cosPhase = Math.Cos(phase * 2 * Math.PI);
                double terminatorWidth = Radius * cosPhase;
                bool isWaxing = phase <= 0.5;

                if (isWaxing)
                {
                    ctx.BeginFigure(top, true, true);
                    ctx.ArcTo(bottom, new Size(Radius, Radius), 0, false, SweepDirection.Counterclockwise, true, true);

                    if (Math.Abs(terminatorWidth) < 0.1)
                        ctx.LineTo(top, true, true);
                    else
                    {
                        SweepDirection sweepDir = terminatorWidth > 0 ? SweepDirection.Counterclockwise : SweepDirection.Clockwise;
                        ctx.ArcTo(top, new Size(Math.Abs(terminatorWidth), Radius), 0, false, sweepDir, true, true);
                    }
                }
                else
                {
                    ctx.BeginFigure(top, true, true);
                    ctx.ArcTo(bottom, new Size(Radius, Radius), 0, false, SweepDirection.Clockwise, true, true);

                    if (Math.Abs(terminatorWidth) < 0.1)
                        ctx.LineTo(top, true, true);
                    else
                    {
                        SweepDirection sweepDir = terminatorWidth < 0 ? SweepDirection.Counterclockwise : SweepDirection.Clockwise;
                        ctx.ArcTo(top, new Size(Math.Abs(terminatorWidth), Radius), 0, false, sweepDir, true, true);
                    }
                }
            }

            geometry.Freeze();
            ShadowPath.Data = geometry;
        }
    }
}