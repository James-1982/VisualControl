using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace VisualControls
{
    public class NumericBox : TextBox, IDisposable
    {
        public event TextChangedOnKeyboardClosedEventHandler TextChangedAfterKeyboardClosed;

        private readonly string DefaultValue = "0";

        #region Properties

        private bool m_EnabledByProperty = true;
        public static readonly DependencyProperty IsDesignerEnabledProperty = DependencyProperty.Register(nameof(IsDesignerEnabled), typeof(bool), typeof(NumericBox), new FrameworkPropertyMetadata(true, OnIsDesignerEnabledChanged));
        public bool IsDesignerEnabled
        {
            get => (bool)GetValue(IsDesignerEnabledProperty);
            set => SetValue(IsDesignerEnabledProperty, value);
        }

        private bool m_VisibleByProperty = true;
        public static readonly DependencyProperty IsDesignerVisibleProperty = DependencyProperty.Register(nameof(IsDesignerVisible), typeof(bool), typeof(NumericBox), new FrameworkPropertyMetadata(true, OnIsDesignerVisibleChanged));
        public bool IsDesignerVisible
        {
            get => (bool)GetValue(IsDesignerVisibleProperty);
            set => SetValue(IsDesignerVisibleProperty, value);
        }

        private double m_MinValue;
        public static readonly DependencyProperty MinValueProperty = DependencyProperty.Register(nameof(MinValue), typeof(double), typeof(NumericBox), new PropertyMetadata(double.MinValue, new PropertyChangedCallback(OnMinValueChanged)));
        public double MinValue
        {
            get => (double)GetValue(MinValueProperty);
            set => SetValue(MinValueProperty, value);
        }

        private double m_MaxValue;
        public static readonly DependencyProperty MaxValueProperty = DependencyProperty.Register(nameof(MaxValue), typeof(double), typeof(NumericBox), new PropertyMetadata(double.MaxValue, new PropertyChangedCallback(OnMaxValueChanged)));
        public double MaxValue
        {
            get => (double)GetValue(MaxValueProperty);
            set => SetValue(MaxValueProperty, value);
        }

        private bool m_IsOutput = false;
        public static readonly DependencyProperty IsOutputProperty = DependencyProperty.Register(nameof(IsOutput), typeof(bool), typeof(NumericBox), new FrameworkPropertyMetadata(false, OnIsOutputChanged));
        public bool IsOutput
        {
            get => (bool)GetValue(IsOutputProperty);
            set => SetValue(IsOutputProperty, value);
        }

        public static readonly DependencyProperty StringFormatProperty = DependencyProperty.Register(nameof(StringFormat), typeof(string), typeof(NumericBox), new PropertyMetadata(new PropertyChangedCallback(OnStringFormatChanged)));
        public string StringFormat
        {
            get => (string)GetValue(StringFormatProperty);
            set => SetValue(StringFormatProperty, value);
        }

        #endregion

        public NumericBox() : base()
        {
            this.m_MinValue = double.NaN;
            this.m_MaxValue = double.NaN;
            this.Loaded += NumericBox_Loaded;
            this.TextAlignment = TextAlignment.Right;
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
            this.IsReadOnly = this.m_IsOutput;
        }

        private void NumericBox_Loaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= NumericBox_Loaded;
            this.Unloaded += NumericBoxc_Unloaded;
            this.UpdateControl();
        }

        private void NumericBoxc_Unloaded(object sender, RoutedEventArgs e)
        {
            this.Unloaded -= NumericBoxc_Unloaded;
            this.Dispose();
        }

        private void UpdateControl()
        {
            SetValue(IsEnabledProperty, CalculateIsEnabled());

            SetValue(VisibilityProperty, CalculateIsVisible() ? Visibility.Visible : Visibility.Hidden);

            if (string.IsNullOrEmpty(this.Text))
            {
                this.Text = this.DefaultValue;
            }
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

        private void OnTextChangedAfterKeyboardClosed(string oldValue, string newValue)
        {
            this.TextChangedAfterKeyboardClosed?.Invoke(this, new TextChangedFromKeyboardEventArgs(oldValue, newValue));
        }

        private static void OnIsDesignerEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is NumericBox instance) || !(e.NewValue is bool))
            {
                return;
            }

            instance.m_EnabledByProperty = (bool)e.NewValue;

            instance.UpdateControl();
        }

        private static void OnIsDesignerVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is NumericBox instance) || !(e.NewValue is bool))
            {
                return;
            }

            instance.m_VisibleByProperty = (bool)e.NewValue;

            instance.UpdateControl();
        }

        private static void OnMinValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is NumericBox instance))
            {
                return;
            }

            instance.m_MinValue = (double)e.NewValue;

            instance.UpdateControl();
        }

        private static void OnMaxValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is NumericBox instance))
            {
                return;
            }

            instance.m_MaxValue = (double)e.NewValue;

            instance.UpdateControl();
        }

        private static void OnIsOutputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is NumericBox instance) || !(e.NewValue is bool))
            {
                return;
            }

            instance.m_IsOutput = (bool)e.NewValue;
            instance.UpdateControlType();
        }

        private static void OnStringFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is NumericBox instance) || !(e.NewValue is string))
            {
                return;
            }

            instance.UpdateValue(instance.Text);
        }

        private void UpdateValue(object value)
        {
            if (string.IsNullOrEmpty(this.StringFormat))
            {
                if (value != null)
                {
                    this.Text = value.ToString();
                }
            }
            else
            {
                this.Text = string.Format(this.StringFormat, value);
            }
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            base.OnMouseUp(e);

            if (this.m_IsOutput)
            {
                return;
            }
            else
            {
                RunPad();
            }
        }

        private void RunPad()
        {
            NumericKeyboard kb = new NumericKeyboard
            {
                MaxValue = m_MaxValue,
                MinValue = m_MinValue,
                StringFormat = StringFormat
            };

            kb.Closed += OnCloseKeyPad;
            kb.Owner = Application.Current.MainWindow;
            kb.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            kb.KeyboardText = this.Text;
            kb.Description = string.Empty;
            kb.OldValue = this.Text;
            kb.Show();
        }

        private void OnCloseKeyPad(object sender, EventArgs e)
        {
            if (!(sender is NumericKeyboard kb) || kb.KeyboardText.Equals(kb.OldValue))
            {
                return;
            }

            kb.Closed -= OnCloseKeyPad;

            string oldValue = string.Empty;

            if (kb.Result)
            {
                this.Text = kb.KeyboardValue.ToString(CultureInfo.InvariantCulture);

                var binding = this.GetBindingExpression(TextBox.TextProperty);

                if (binding != null)
                {
                    binding.UpdateSource();
                }

                oldValue = this.Text;
                this.Text = kb.KeyboardText;
            }

            kb = null;

            this.SelectionStart = this.Text.Length;

            this.OnTextChangedAfterKeyboardClosed(oldValue, this.Text);
        }

        public void Dispose()
        {
            this.Loaded -= NumericBox_Loaded;
        }
    }
}