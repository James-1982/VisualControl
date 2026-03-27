using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace VisualControls
{
    public class AlphanumericBox : TextBox, IDisposable
    {
        public event TextChangedOnKeyboardClosedEventHandler TextChangedAfterKeyboardClosed;

        #region Properties

        private bool m_EnabledByProperty = true;
        public static readonly DependencyProperty IsDesignerEnabledProperty = DependencyProperty.Register(nameof(IsDesignerEnabled), typeof(bool), typeof(AlphanumericBox), new FrameworkPropertyMetadata(true, OnIsDesignerEnabledChanged));
        public bool IsDesignerEnabled
        {
            get => (bool)GetValue(IsDesignerEnabledProperty);
            set => SetValue(IsDesignerEnabledProperty, value);
        }

        private bool m_VisibleByProperty = true;
        public static readonly DependencyProperty IsDesignerVisibleProperty = DependencyProperty.Register(nameof(IsDesignerVisible), typeof(bool), typeof(AlphanumericBox), new FrameworkPropertyMetadata(true, OnIsDesignerVisibleChanged));
        public bool IsDesignerVisible
        {
            get => (bool)GetValue(IsDesignerVisibleProperty);
            set => SetValue(IsDesignerVisibleProperty, value);
        }

        private bool m_IsOutput = false;
        public static readonly DependencyProperty IsOutputProperty = DependencyProperty.Register(nameof(IsOutput), typeof(bool), typeof(AlphanumericBox), new FrameworkPropertyMetadata(false, OnIsOutputChanged));
        public bool IsOutput
        {
            get => (bool)GetValue(IsOutputProperty);
            set => SetValue(IsOutputProperty, value);
        }

        #endregion

        public AlphanumericBox() : base()
        {
            this.Loaded += AlphanumericBox_Loaded;
            this.TextAlignment = TextAlignment.Left;
            this.VerticalContentAlignment = VerticalAlignment.Center;
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            this.UpdateControl();
            SetStyle();
        }

        private void SetStyle()
        {
            this.Background = this.m_IsOutput ? (SolidColorBrush)new BrushConverter().ConvertFrom("#CCCCCC") : Brushes.White;
            this.Cursor = this.m_IsOutput ? Cursors.Arrow : Cursors.Hand;
        }

        private void AlphanumericBox_Loaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= AlphanumericBox_Loaded;
            this.Unloaded += AlphanumericBox_Unloaded;
            this.UpdateControl();
        }

        private void AlphanumericBox_Unloaded(object sender, RoutedEventArgs e)
        {
            this.Unloaded -= AlphanumericBox_Unloaded;
            this.Dispose();
        }

        private void UpdateControl()
        {
            SetValue(IsEnabledProperty, CalculateIsEnabled());
            SetValue(VisibilityProperty, CalculateIsVisible() ? Visibility.Visible : Visibility.Hidden);
        }

        private void UpdateControlType()
        {
            SetValue(IsOutputProperty, this.m_IsOutput);
            SetStyle();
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
            if (!(d is AlphanumericBox instance) || !(e.NewValue is bool))
            {
                return;
            }

            bool newValue = (bool)e.NewValue;

            instance.m_EnabledByProperty = newValue;

            instance.UpdateControl();
        }

        private static void OnIsDesignerVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is AlphanumericBox instance) || !(e.NewValue is bool))
            {
                return;
            }

            bool newValue = (bool)e.NewValue;

            instance.m_VisibleByProperty = newValue;

            instance.UpdateControl();
        }

        private static void OnIsOutputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is AlphanumericBox instance) || !(e.NewValue is bool))
            {
                return;
            }

            instance.m_IsOutput = (bool)e.NewValue;
            instance.UpdateControlType();
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            base.OnMouseUp(e);

            if (this.m_IsOutput)
            {
                return;
            }

            AlphanumericKeyboard kb = new AlphanumericKeyboard();
            kb.Closed += OnKeyboardClose;
            kb.Owner = Application.Current.MainWindow;
            kb.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            kb.KeyboardText = this.Text;
            kb.Show();
        }

        private void OnKeyboardClose(object sender, EventArgs e)
        {
            if (!(sender is AlphanumericKeyboard kb))
            {
                return;
            }

            kb.Closed -= OnKeyboardClose;

            string oldValue = string.Empty;
            if (kb.Result)
            {
                oldValue = this.Text;
                this.Text = kb.KeyboardText;
            }

            kb = null;

            var binding = this.GetBindingExpression(TextBox.TextProperty);
            if (binding != null)
            {
                binding.UpdateSource();
            }

            this.OnTextChangedAfterKeyboardClosed(oldValue, this.Text);
        }

        public void Dispose()
        {
            this.Unloaded -= AlphanumericBox_Unloaded;
        }

        private void OnTextChangedAfterKeyboardClosed(string oldValue, string newValue)
        {
            this.TextChangedAfterKeyboardClosed?.Invoke(this, new TextChangedFromKeyboardEventArgs(oldValue, newValue));
        }
    }
}