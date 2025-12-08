


using Halun.Dreams.Desktop.Net;
using Halun.Dreams.Desktop.Pages;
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
        readonly PostsPage _parent;
        public PostControl(PostsPage parent, Post post)
        {
            InitializeComponent();
            _parent = parent;

            Post = post;

            GridPost.FlowDirection = FlowDirection.RightToLeft;

            Loaded += (s, e) => UpdateSelectionVisual(IsSelected);

            if(parent.is_editAble is false)
            {
                this.CMenu.Visibility = Visibility.Collapsed;
            }

            BtnEdit.Click += BtnEdit_Click;
            BtnDelete.Click += BtnDelete_Click;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            _parent.DeletePost(this);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            _parent.StartEditingPost(this);
        }

        // IsSelected dependency property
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
            var ctl = (PostControl)d;
            ctl.UpdateSelectionVisual((bool)e.NewValue);
            ctl.RaiseSelectionChanged();
        }

        // Optional routed event so parent can listen
        public static readonly RoutedEvent SelectionChangedEvent =
            EventManager.RegisterRoutedEvent(nameof(SelectionChanged), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PostControl));

        public event RoutedEventHandler SelectionChanged
        {
            add => AddHandler(SelectionChangedEvent, value);
            remove => RemoveHandler(SelectionChangedEvent, value);
        }

        private void RaiseSelectionChanged()
        {
            var args = new RoutedEventArgs(SelectionChangedEvent, this);
            RaiseEvent(args);
        }

        // Toggle on outer border click; ignore direct checkbox clicks
        private void OuterBorder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is CheckBox) return;
            IsSelected = !IsSelected;
        }

        // Animate overlay opacity and invoke shadow when selected
        private void UpdateSelectionVisual(bool isSelected)
        {
            // overlay opacity animation
            var overlayTo = isSelected ? 0.12 : 0.0;
            var overlayAnim = new DoubleAnimation(overlayTo, TimeSpan.FromMilliseconds(140));
            SelectedOverlay.BeginAnimation(OpacityProperty, overlayAnim);

            // animate scale pulse when selecting
            if (isSelected)
            {
                var pulse = new DoubleAnimation(1.02, 1.0, TimeSpan.FromMilliseconds(160)) { AutoReverse = false };
                RootScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, pulse);
                RootScale.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, pulse);
            }

            // animate shadow opacity directly (MainShadow referenced in XAML storyboard animations too)
            var shadowTo = isSelected ? 0.35 : 0.0;
            var shadowAnim = new DoubleAnimation(shadowTo, TimeSpan.FromMilliseconds(160));
            MainShadow.BeginAnimation(System.Windows.Media.Effects.DropShadowEffect.OpacityProperty, shadowAnim);
        }
    }
}
