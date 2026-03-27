using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace VisualControls
{
    public partial class NumericPicker : UserControl
    {
        private readonly Regex NumMatch = new Regex(@"^-?\d+$");

        private readonly string DefaultValue = "0";

        #region Dependecy Property

        public int Value
        {
            get => (int)GetValue(ValueProperty);
            set
            {
                InputText.Text = value.ToString();
                SetValue(ValueProperty, value);
            }
        }
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(nameof(Value), typeof(int), typeof(NumericPicker), new PropertyMetadata(0, new PropertyChangedCallback(OnSomeValuePropertyChanged)));
        private static void OnSomeValuePropertyChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            NumericPicker numericBox = target as NumericPicker;
            numericBox.InputText.Text = e.NewValue.ToString();
        }

        public int Step
        {
            get => (int)GetValue(StepProperty);
            set => SetValue(StepProperty, value);
        }
        public static readonly DependencyProperty StepProperty = DependencyProperty.Register(nameof(Step), typeof(int), typeof(NumericPicker), new UIPropertyMetadata(1));

        public int Maximum
        {
            get => (int)GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }
        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(nameof(Maximum), typeof(int), typeof(NumericPicker), new UIPropertyMetadata(100, new PropertyChangedCallback(OnMaximumPropertyChanged)));
        private static void OnMaximumPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is NumericPicker instance))
            {
                return;
            }

            instance.InputText.MaxValue = (int)e.NewValue;
        }

        public int Minimum
        {
            get => (int)GetValue(MinimumProperty);
            set => SetValue(MinimumProperty, value);
        }
        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(nameof(Minimum), typeof(int), typeof(NumericPicker), new UIPropertyMetadata(0, new PropertyChangedCallback(OnMinimumPropertyChanged)));
        private static void OnMinimumPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is NumericPicker instance))
            {
                return;
            }

            instance.InputText.MinValue = (int)e.NewValue;
        }

        #endregion

        #region Events

        public event RoutedEventHandler ValueChanged
        {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }
        private static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(nameof(ValueChanged), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NumericPicker));

        public event RoutedEventHandler IncreaseClicked
        {
            add { AddHandler(IncreaseClickedEvent, value); }
            remove { RemoveHandler(IncreaseClickedEvent, value); }
        }
        private static readonly RoutedEvent IncreaseClickedEvent = EventManager.RegisterRoutedEvent(nameof(IncreaseClicked), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NumericPicker));

        public event RoutedEventHandler DecreaseClicked
        {
            add { AddHandler(DecreaseClickedEvent, value); }
            remove { RemoveHandler(DecreaseClickedEvent, value); }
        }
        private static readonly RoutedEvent DecreaseClickedEvent = EventManager.RegisterRoutedEvent(nameof(DecreaseClicked), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NumericPicker));

        #endregion

        public NumericPicker()
        {
            InitializeComponent();
            this.InputText.Text = this.DefaultValue; ;
        }

        private void ResetText(TextBox tb)
        {
            tb.Text = 0 < Minimum ? Minimum.ToString() : this.DefaultValue; ;

            tb.SelectAll();
        }

        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            NumericBox tb = (NumericBox)sender;

            string text = tb.Text.Insert(tb.CaretIndex, e.Text);

            e.Handled = !NumMatch.IsMatch(text);
        }

        private void OnIncrease(object sender, RoutedEventArgs e)
        {
            if (Value < Maximum)
            {
                if (Value + Step <= Maximum)
                {
                    Value += Step;
                }
                else
                {
                    Value = Maximum;
                }
                RaiseEvent(new RoutedEventArgs(IncreaseClickedEvent));
            }
        }

        private void OnDecrease(object sender, RoutedEventArgs e)
        {
            if (Value > Minimum)
            {
                if (Value - Step >= Minimum)
                {
                    Value -= Step;
                }
                else
                {
                    Value = Minimum;
                }
                RaiseEvent(new RoutedEventArgs(IncreaseClickedEvent));
            }
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.IsDown && e.Key == Key.Up && Value < Maximum)
            {
                Value++;
                RaiseEvent(new RoutedEventArgs(IncreaseClickedEvent));
            }
            else if (e.IsDown && e.Key == Key.Down && Value > Minimum)
            {
                Value--;
                RaiseEvent(new RoutedEventArgs(DecreaseClickedEvent));
            }
        }

        private void OnTextChanged(object sender, TextChangedFromKeyboardEventArgs e)
        {
            NumericBox tb = (NumericBox)sender;

            if (!NumMatch.IsMatch(tb.Text))
            {
                ResetText(tb);
            }

            Value = Convert.ToInt32(tb.Text);

            if (Value < Minimum)
            {
                Value = Minimum;
            }

            if (Value > Maximum)
            {
                Value = Maximum;
            }

            RaiseEvent(new RoutedEventArgs(ValueChangedEvent));
        }
    }
}