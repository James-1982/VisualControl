using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace VisualControls
{
    public class OutputNumeric : TextBox, IDisposable
    {
        private bool m_EnabledByProperty = true;

        private bool m_VisibleByProperty = true;

        public static readonly DependencyProperty IsDesignerEnabledProperty = DependencyProperty.Register("IsDesignerEnabled", typeof(bool), typeof(OutputNumeric), new FrameworkPropertyMetadata(true, OnIsDesignerEnabledChanged));

        public static readonly DependencyProperty IsDesignerVisibleProperty = DependencyProperty.Register("IsDesignerVisible", typeof(bool), typeof(OutputNumeric), new FrameworkPropertyMetadata(true, OnIsDesignerVisibleChanged));

        public bool IsDesignerEnabled
        {
            get { return (bool)GetValue(IsDesignerEnabledProperty); }
            set { SetValue(IsDesignerEnabledProperty, value); }
        }

        public bool IsDesignerVisible
        {
            get { return (bool)GetValue(IsDesignerVisibleProperty); }
            set { SetValue(IsDesignerVisibleProperty, value); }
        }

        public OutputNumeric() : base()
        {
            this.TextAlignment = TextAlignment.Right;

            this.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom("#CCCCCC"));

            this.Loaded += OutputNumeric_Loaded;

            this.IsReadOnly = true;
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            this.UpdateControl();
        }

        private void OutputNumeric_Loaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= OutputNumeric_Loaded;

            this.Unloaded += OutputNumeric_Unloaded;

            this.UpdateControl();
        }

        private void OutputNumeric_Unloaded(object sender, RoutedEventArgs e)
        {
            this.Unloaded -= OutputNumeric_Unloaded;

            this.Dispose();
        }

        private void UpdateControl()
        {
            bool enable = CalculateIsEnabled();

            bool visible = CalculateIsVisible();

            SetValue(IsEnabledProperty, enable);

            SetValue(VisibilityProperty, visible ? Visibility.Visible : Visibility.Hidden);
        }

        private bool CalculateIsEnabled()
        {
            return this.m_EnabledByProperty;
        }

        private bool CalculateIsVisible()
        {
            return this.m_VisibleByProperty;
        }

        private static void OnIsDesignerEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is OutputNumeric instance))
            {
                return;
            }

            if (!(e.NewValue is bool))
            {
                return;
            }

            bool newValue = (bool)e.NewValue;

            instance.m_EnabledByProperty = newValue;

            instance.UpdateControl();
        }

        private static void OnIsDesignerVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is OutputNumeric instance))
            {
                return;
            }

            if (!(e.NewValue is bool))
            {
                return;
            }

            bool newValue = (bool)e.NewValue;

            instance.m_VisibleByProperty = newValue;

            instance.UpdateControl();
        }

        public void Dispose()
        {
        }
    }
}
