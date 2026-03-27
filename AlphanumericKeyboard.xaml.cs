using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using VisualControls.ViewModels;

namespace VisualControls
{
    public partial class AlphanumericKeyboard : Window
    {
        private bool m_OnClosing = false;

        public AlphanumericKeyboard()
        {
            InitializeComponent();

            this.SizeToContent = SizeToContent.Height;
        }

        public bool Result { get; protected set; }

        public string KeyboardText
        {
            get
            {
                return this.KeyboardTextBox.Text;
            }
            set
            {
                this.KeyboardTextBox.Text = value;
                this.KeyboardTextBox.SelectionLength = this.KeyboardTextBox.Text.Length;
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);

            UpdateControl();
        }

        protected override void OnDeactivated(EventArgs e)
        {
            this.Exit();
        }

        protected override void OnClosing(CancelEventArgs e)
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

            UpdateControl();
        }

        private void OnBkspClick(object sender, RoutedEventArgs e)
        {
            this.TextFromKey("\b", true);

            ResetVisualization();

            UpdateControl();
        }

        private void OnSpaceClick(object sender, RoutedEventArgs e)
        {
            this.TextFromKey(" ");

            ResetVisualization();

            UpdateControl();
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
            if (!m_OnClosing)
            {
                this.Result = true;

                m_OnClosing = true;

                this.Close();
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

        private void UpdateControl()
        {
            this.KeyboardTextBox.Focus();
        }

        private void OnTabClick(object sender, RoutedEventArgs e)
        {
            this.TextFromKey("\t");

            ResetVisualization();

            UpdateControl();
        }

        private void OnCapsLockClick(object sender, RoutedEventArgs e)
        {
            if (!(this.Resources["KeyboardManager"] is KeyboardManager keyboardManager))
            {
                return;
            }

            keyboardManager.IsCapitalizedLocked = !keyboardManager.IsCapitalizedLocked;

            UpdateControl();
        }

        private void OnCapsLeftClick(object sender, RoutedEventArgs e)
        {
            if (!(this.Resources["KeyboardManager"] is KeyboardManager keyboardManager))
            {
                return;
            }

            keyboardManager.IsCapitalized = !keyboardManager.IsCapitalized;

            UpdateControl();
        }

        private void OnCapsRightClick(object sender, RoutedEventArgs e)
        {
            if (!(this.Resources["KeyboardManager"] is KeyboardManager keyboardManager))
            {
                return;
            }

            keyboardManager.IsCapitalized = !keyboardManager.IsCapitalized;

            UpdateControl();
        }

        private void OnCtrlLeftClick(object sender, RoutedEventArgs e)
        {
            if (!(this.Resources["KeyboardManager"] is KeyboardManager keyboardManager))
            {
                return;
            }

            UpdateControl();
        }

        private void OnCtrlRightClick(object sender, RoutedEventArgs e)
        {
            if (!(this.Resources["KeyboardManager"] is KeyboardManager keyboardManager))
            {
                return;
            }

            UpdateControl();
        }

        private void OnAltClick(object sender, RoutedEventArgs e)
        {
            if (!(this.Resources["KeyboardManager"] is KeyboardManager keyboardManager))
            {
                return;
            }

            UpdateControl();
        }

        private void OnAltGrClick(object sender, RoutedEventArgs e)
        {
            if (!(this.Resources["KeyboardManager"] is KeyboardManager keyboardManager))
            {
                return;
            }
            keyboardManager.IsAlternative = !keyboardManager.IsAlternative;

            UpdateControl();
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

        private void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            if (!(this.Resources["KeyboardManager"] is KeyboardManager keyboardManager))
            {
                return;
            }
        }
    }
}