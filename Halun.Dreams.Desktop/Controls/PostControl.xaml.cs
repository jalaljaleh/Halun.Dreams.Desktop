using Halun.Dreams.Net;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace Halun.Dreams.Desktop.Controls
{
    public partial class PostControl : UserControl
    {
        public Post Post { get; private set; }

        // DECOUPLING: Use Actions/Events instead of passing the Parent Page
        public event Action<PostControl>? EditRequested;
        public event Action<PostControl>? DeleteRequested;

        public PostControl(Post post, bool isEditable)
        {
            InitializeComponent();
            Post = post;

            // Set the visual data
            TbBody.Text = post.Body;
            GridPost.FlowDirection = FlowDirection.RightToLeft;

            // Permissions logic (no longer depends on parent class type)
            CMenu.Visibility = isEditable ? Visibility.Visible : Visibility.Collapsed;

            // Initialize selection visual state
            Loaded += (s, e) => UpdateSelectionVisual(IsSelected);

            BtnEdit.Click += (s, e) => EditRequested?.Invoke(this);
            BtnDelete.Click += (s, e) => DeleteRequested?.Invoke(this);
        }

        #region Dependency Properties

        public static readonly DependencyProperty IsSelectedProperty =
            DependencyProperty.Register(nameof(IsSelected), typeof(bool), typeof(PostControl),
                new PropertyMetadata(false, OnIsSelectedChanged));

        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }

        private static void OnIsSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PostControl ctl)
            {
                ctl.UpdateSelectionVisual((bool)e.NewValue);
                ctl.RaiseSelectionChanged();
            }
        }

        #endregion

        #region Routed Events

        public static readonly RoutedEvent SelectionChangedEvent =
            EventManager.RegisterRoutedEvent(nameof(SelectionChanged), RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(PostControl));

        public event RoutedEventHandler SelectionChanged
        {
            add => AddHandler(SelectionChangedEvent, value);
            remove => RemoveHandler(SelectionChangedEvent, value);
        }

        private void RaiseSelectionChanged()
        {
            RaiseEvent(new RoutedEventArgs(SelectionChangedEvent, this));
        }

        #endregion

        #region UI Interactions & Animations

        private void OuterBorder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            // Ignore if user clicked a button or checkbox specifically
            if (e.OriginalSource is CheckBox || e.OriginalSource is Button) return;

            IsSelected = !IsSelected;
        }

        private void UpdateSelectionVisual(bool isSelected)
        {
            // 1. Overlay Animation
            var overlayAnim = new DoubleAnimation(isSelected ? 0.12 : 0.0, TimeSpan.FromMilliseconds(140));
            SelectedOverlay.BeginAnimation(OpacityProperty, overlayAnim);

            // 2. Pulse Scale Animation
            if (isSelected)
            {
                var pulse = new DoubleAnimation(1.02, 1.0, TimeSpan.FromMilliseconds(160));
                RootScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, pulse);
                RootScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, pulse);
            }

            // 3. Shadow Animation
            if (MainShadow != null)
            {
                var shadowAnim = new DoubleAnimation(isSelected ? 0.35 : 0.0, TimeSpan.FromMilliseconds(160));
                MainShadow.BeginAnimation(System.Windows.Media.Effects.DropShadowEffect.OpacityProperty, shadowAnim);
            }
        }

        #endregion
    }
}