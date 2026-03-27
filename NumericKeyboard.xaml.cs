using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using VisualControls.ViewModels;

namespace VisualControls
{
    public partial class NumericKeyboard : Window
    {
        private double m_MinValue;
        private double m_MaxValue;
        private string m_StringFormat;
        private string m_Description;
        private bool m_OnClosing = false;

        public NumericKeyboard()
        {
            InitializeComponent();

            m_MinValue = double.NaN;

            m_MaxValue = double.NaN;

            this.SizeToContent = SizeToContent.Height;

            this.KeyboardTextBox.Focus();
        }

        public bool Result { get; protected set; }

        public double KeyboardValue { get; private set; }

        public string KeyboardText
        {
            get { return this.KeyboardTextBox.Text; }
            set
            {
                this.KeyboardTextBox.Text = value;
                if (double.TryParse(this.KeyboardTextBox.Text, out double val))
                {
                    KeyboardValue = val;
                }

                this.KeyboardTextBox.SelectionLength = this.KeyboardTextBox.Text.Length;
            }
        }

        public double MinValue
        {
            get { return m_MinValue; }
            set
            {
                m_MinValue = value;
                if (string.IsNullOrEmpty(this.StringFormat))
                {
                    this.MinValueLabel.Content = value;
                }
                else
                {
                    this.MinValueLabel.Content = string.Format(this.StringFormat, value);
                }
            }
        }

        public double MaxValue
        {
            get { return m_MaxValue; }
            set
            {
                m_MaxValue = value;
                if (string.IsNullOrEmpty(this.StringFormat))
                {
                    this.MaxValueLabel.Content = value;
                }
                else
                {
                    this.MaxValueLabel.Content = string.Format(this.StringFormat, value);
                }
            }
        }

        public string StringFormat
        {
            get { return m_StringFormat; }
            set
            {
                m_StringFormat = value;
                if (string.IsNullOrEmpty(m_StringFormat) || m_StringFormat.Equals("{0:F0}"))
                {
                    this.KeyNum_4_1.IsEnabled = false;
                }
                else
                {
                    this.KeyNum_4_1.IsEnabled = true;
                }
            }
        }

        public string Description
        {
            get { return this.m_Description; }
            set
            {
                this.m_Description = value;
                this.textBlockDesciption.Text = this.m_Description;
            }
        }

        public string OldValue
        {
            get { return this.OldValueTextBox.Text; }
            set { this.OldValueTextBox.Text = value; }
        }

        protected override void OnDeactivated(EventArgs e)
        {
            this.Exit();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            m_OnClosing = true;
            base.OnClosing(e);
        }

        private void OnWindowKeyUp(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.Enter();
                    break;

                case Key.Escape:
                    this.Exit();
                    break;

                default:
                    return;
            }
        }

        private void TextFromKey(string value)
        {
            TextFromKey(value, false);
        }

        private void TextFromKey(string value, bool backspace)
        {
            string text = this.KeyboardTextBox.Text;

            int selectionStart = this.KeyboardTextBox.SelectionStart;
            int selectionLenght = this.KeyboardTextBox.SelectionLength;

            if (selectionLenght != 0)
            {
                text = text.Remove(selectionStart, selectionLenght);
            }
            else if (backspace && selectionStart > 0)
            {
                selectionStart -= 1;
                selectionLenght = 1;
                text = text.Remove(selectionStart, selectionLenght);
            }

            if (!backspace)
            {
                text = text.Insert(selectionStart, value);
            }

            this.KeyboardTextBox.Text = text;

            if (!backspace)
            {
                selectionStart += value.Length;
            }

            this.KeyboardTextBox.SelectionStart = selectionStart;
        }

        private void OnKeyClick(object sender, RoutedEventArgs e)
        {
            if (!(e.Source is Button b))
            {
                return;
            }

            string value = string.Concat(b.Content);

            this.TextFromKey(value);

            ResetVisualization();

            this.KeyboardTextBox.Focus();
        }

        private void OnBkspClick(object sender, RoutedEventArgs e)
        {
            this.TextFromKey("\b", true);

            ResetVisualization();

            this.KeyboardTextBox.Focus();
        }

        private void OnPositiveClick(object sender, RoutedEventArgs e)
        {
            string text = this.KeyboardTextBox.Text;

            int selectionStart = this.KeyboardTextBox.SelectionStart;

            int selectionLenght = this.KeyboardTextBox.SelectionLength;

            if (double.TryParse(text, out double value))
            {
                if (value < 0)
                {
                    value *= -1;

                    if (selectionStart != 0)
                    {
                        selectionStart -= 1;
                    }
                }

                this.KeyboardTextBox.Text = value.ToString();
                this.KeyboardTextBox.SelectionStart = selectionStart;
                this.KeyboardTextBox.SelectionLength = selectionLenght;
            }

            ResetVisualization();

            this.KeyboardTextBox.Focus();
        }

        private void OnNegativeClick(object sender, RoutedEventArgs e)
        {
            string text = this.KeyboardTextBox.Text;

            int selectionStart = this.KeyboardTextBox.SelectionStart;

            int selectionLenght = this.KeyboardTextBox.SelectionLength;

            if (double.TryParse(text, out double value))
            {
                if (value > 0)
                {
                    value *= -1;
                    selectionStart += 1;
                }

                this.KeyboardTextBox.Text = value.ToString();

                this.KeyboardTextBox.SelectionStart = selectionStart;

                this.KeyboardTextBox.SelectionLength = selectionLenght;
            }

            ResetVisualization();

            this.KeyboardTextBox.Focus();
        }

        private void OnEnterClick(object sender, RoutedEventArgs e)
        {
            this.Enter();
        }

        private void OnExitClick(object sender, RoutedEventArgs e)
        {
            this.Exit();
        }

        private void Enter()
        {
            if (double.TryParse(this.KeyboardTextBox.Text, out double value))
            {
                KeyboardValue = value;
                if (!double.IsNaN(m_MaxValue) && !double.IsNaN(m_MinValue))
                {
                    if (KeyboardValue > m_MaxValue || KeyboardValue < m_MinValue)
                    {
                        InavlidateInput();
                        return;
                    }
                }
            }
            else
            {
                InavlidateInput();
                return;
            }

            if (!m_OnClosing)
            {
                this.Result = true;

                m_OnClosing = true;

                this.Close();
            }
        }

        private void InavlidateInput()
        {
            this.KeyboardTextBox.Background = Brushes.Red;
            if (gridMinMax.Visibility == Visibility.Hidden)
            {
                this.SwitchData();
            }
        }

        private void Exit()
        {
            if (!m_OnClosing)
            {
                this.Result = false;

                m_OnClosing = true;

                this.Close();
            }
        }

        private void OnDecimalClick(object sender, RoutedEventArgs e)
        {
            if (!(e.Source is Button b))
            {
                return;
            }

            //string value = System.Globalization.CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator;
            string value = System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator;

            this.TextFromKey(value);

            ResetVisualization();

            this.KeyboardTextBox.Focus();
        }

        public void ResetVisualization()
        {
            try
            {
                if (!(this.Resources["KeyboardManager"] is KeyboardManager keyboardManager))
                {
                    return;
                }
                keyboardManager.ResetVisualization();
            }
            catch
            {
            }

        }

        private void OnLabelMouseDown(object sender, MouseButtonEventArgs e)
        {
            SwitchData();
        }

        private void OnGridMinMaxMouseDown(object sender, MouseButtonEventArgs e)
        {
            SwitchData();
        }

        private void SwitchData()
        {
            if (gridMinMax.Visibility == Visibility.Hidden)
            {
                gridMinMax.Visibility = Visibility.Visible;
                textBlockDesciption.Visibility = Visibility.Hidden;
            }
            else
            {
                gridMinMax.Visibility = Visibility.Hidden;
                textBlockDesciption.Visibility = Visibility.Visible;
            }
            this.KeyboardTextBox.Focus();
        }

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            if (!(this.Resources["KeyboardManager"] is KeyboardManager keyboardManager))
            {
                return;
            }
        }
    }
}