using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace VisualControls
{
    public class InputButton : Button, IDisposable
    {
        #region Enums

        private enum OperationType
        {
            MouseDown,
            MouseUp
        }

        public enum ButtonType
        {
            Toggle,
            Jog,
            SetVariable,
            ResetVariable
        }

        #endregion

        #region Members

        private bool m_EnabledByVariable = true;
        private bool m_EnabledByProperty = true;
        private bool m_VisibleByVariable = true;
        private bool m_VisibleByProperty = true;
        private bool m_PressedByVariable = false;
        private bool m_PressedByProperty = false;
        private bool m_PressedByControl = false;
        private bool m_CollapseIfNotDesignerVisible = false;
        private ButtonType m_Type;

        #endregion

        #region DependencyProperties

        public static readonly DependencyProperty IsDesignerEnabledProperty = DependencyProperty.Register(nameof(IsDesignerEnabled), typeof(bool), typeof(InputButton), new FrameworkPropertyMetadata(true, OnIsDesignerEnabledChanged));

        public static readonly DependencyProperty IsDesignerVisibleProperty = DependencyProperty.Register(nameof(IsDesignerVisible), typeof(bool), typeof(InputButton), new FrameworkPropertyMetadata(true, OnIsDesignerVisibleChanged));

        public static readonly DependencyProperty IsDesignerPressedProperty = DependencyProperty.Register(nameof(IsDesignerPressed), typeof(bool), typeof(InputButton), new FrameworkPropertyMetadata(false, OnIsDesignerPressedChanged));

        public static readonly DependencyProperty TypeProperty = DependencyProperty.Register(nameof(Type), typeof(ButtonType), typeof(InputButton), new PropertyMetadata(new PropertyChangedCallback(OnTypeChanged)));

        public static readonly DependencyProperty CollapseIfNotDesignerVisibleProperty = DependencyProperty.Register(nameof(CollapseIfNotDesignerVisible), typeof(bool), typeof(InputButton), new PropertyMetadata(new PropertyChangedCallback(OnCollapseIfNotDesignerVisibleChanged)));

        public static readonly DependencyProperty IsBusyProperty = DependencyProperty.Register(nameof(IsBusy), typeof(bool), typeof(InputButton), new PropertyMetadata(new PropertyChangedCallback(OnIsBusyChanged)));

        public static readonly DependencyProperty ImageProperty = DependencyProperty.Register(nameof(Image), typeof(ImageSource), typeof(InputButton), null);

        public static readonly DependencyProperty ImageUpProperty = DependencyProperty.Register(nameof(ImageUp), typeof(ImageSource), typeof(InputButton), new PropertyMetadata(new PropertyChangedCallback(OnImageUpChanged)));

        public static readonly DependencyProperty ImageUpDisabledProperty = DependencyProperty.Register(nameof(ImageUpDisabled), typeof(ImageSource), typeof(InputButton), new PropertyMetadata(new PropertyChangedCallback(OnImageUpDisabledChanged)));

        public static readonly DependencyProperty ImageDownProperty = DependencyProperty.Register(nameof(ImageDown), typeof(ImageSource), typeof(InputButton), new PropertyMetadata(new PropertyChangedCallback(OnImageDownChanged)));

        public static readonly DependencyProperty ImageDownDisabledProperty = DependencyProperty.Register(nameof(ImageDownDisabled), typeof(ImageSource), typeof(InputButton), new PropertyMetadata(new PropertyChangedCallback(OnImageDownDisabledChanged)));

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text), typeof(string), typeof(InputButton), new PropertyMetadata(new PropertyChangedCallback(OnTextChanged)));


        #endregion

        #region Properties

        public bool IsDesignerEnabled
        {
            get => (bool)GetValue(IsDesignerEnabledProperty);
            set => SetValue(IsDesignerEnabledProperty, value);
        }

        public bool IsDesignerVisible
        {
            get => (bool)GetValue(IsDesignerVisibleProperty);
            set => SetValue(IsDesignerVisibleProperty, value);
        }

        public bool IsDesignerPressed
        {
            get => (bool)GetValue(IsDesignerPressedProperty);
            set => SetValue(IsDesignerPressedProperty, value);
        }

        public string Text
        {
            get { return GetValue(TextProperty) as string; }
            set { SetValue(TextProperty, value); }
        }

        public ImageSource Image
        {
            get => GetValue(ImageProperty) as ImageSource;
            set => SetValue(ImageProperty, value);
        }

        public ImageSource ImageUp
        {
            get => GetValue(ImageUpProperty) as ImageSource;
            set => SetValue(ImageUpProperty, value);
        }

        public ImageSource ImageUpDisabled
        {
            get => GetValue(ImageUpDisabledProperty) as ImageSource;
            set => SetValue(ImageUpDisabledProperty, value);
        }

        public ImageSource ImageDown
        {
            get => GetValue(ImageDownProperty) as ImageSource;
            set => SetValue(ImageDownProperty, value);
        }

        public ImageSource ImageDownDisabled
        {
            get => GetValue(ImageDownDisabledProperty) as ImageSource;
            set => SetValue(ImageDownDisabledProperty, value);
        }

        public ButtonType Type
        {
            get => (ButtonType)GetValue(TypeProperty);
            set => SetValue(TypeProperty, value);
        }

        public bool CollapseIfNotDesignerVisible
        {
            get => (bool)GetValue(CollapseIfNotDesignerVisibleProperty);
            set => SetValue(CollapseIfNotDesignerVisibleProperty, value);
        }

        public bool IsBusy
        {
            get => (bool)GetValue(IsBusyProperty);
            set => SetValue(IsBusyProperty, value);
        }

        #endregion

        #region Constructors

        public InputButton() : base()
        {
            this.Loaded += InputButton_Loaded;
        }

        #endregion

        #region Methods

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            this.Unloaded += InputButton_Unloaded;
            this.SetBehavior();
            this.UpdateControl();
        }

        private void SetBehavior()
        {
            if (this.DataContext == null)
            {
                return;
            }
            //If DataContext is Control.... use the variable in correct way
        }

        private void InputButton_Unloaded(object sender, RoutedEventArgs e)
        {
            this.Dispose();
        }

        private void InputButton_Loaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= InputButton_Loaded;
            this.UpdateState();
            this.UpdateControl();

            //if (this.BackgroundPressed == null)
            //{
            //    this.BackgroundPressed = this.BackgroundUp;
            //}
        }

        private void UpdateControl()
        {
            bool enable = CalculateIsEnabled();
            bool visible = CalculateIsVisible();
            bool pressed = CalculateIsPressed();

            if (enable)
            {
                if (pressed)
                {
                    SetValue(ImageProperty, GetValue(ImageDownProperty));
                }
                else
                {
                    SetValue(ImageProperty, GetValue(ImageUpProperty));
                }
            }
            else
            {
                if (pressed)
                {
                    SetValue(ImageProperty, GetValue(ImageDownDisabledProperty));
                }
                else
                {
                    SetValue(ImageProperty, GetValue(ImageUpDisabledProperty));
                }
            }

            //this.Background = !enable ? Brushes.LightGray : pressed ? BackgroundPressed : BackgroundUp;

            SetValue(IsEnabledProperty, enable);

            SetValue(VisibilityProperty, visible ? Visibility.Visible : (this.m_CollapseIfNotDesignerVisible ? Visibility.Collapsed : Visibility.Hidden));
        }

        private void UpdateState()
        {
            string state = string.Empty;

            switch (state)
            {
                case "None":
                case "Error":
                case "NotValid":
                    break;

                default:
                    break;
            }
        }

        private bool CalculateIsEnabled()
        {
            return this.m_EnabledByProperty && this.m_EnabledByVariable;
        }

        private bool CalculateIsVisible()
        {
            return this.m_VisibleByProperty && this.m_VisibleByVariable;
        }

        private bool CalculateIsPressed()
        {
            return this.m_PressedByProperty || this.m_PressedByVariable || this.m_PressedByControl;
        }

        private static void OnIsDesignerEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is InputButton instance) || !(e.NewValue is bool))
            {
                return;
            }

            bool newValue = (bool)e.NewValue;

            instance.m_EnabledByProperty = newValue;

            instance.UpdateControl();
        }

        private static void OnIsDesignerVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is InputButton instance) || !(e.NewValue is bool))
            {
                return;
            }

            bool newValue = (bool)e.NewValue;

            instance.m_VisibleByProperty = newValue;

            instance.UpdateControl();
        }

        private static void OnIsDesignerPressedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is InputButton instance) || !(e.NewValue is bool))
            {
                return;
            }

            bool newValue = (bool)e.NewValue;

            instance.m_PressedByProperty = newValue;

            instance.UpdateControl();
        }

        private static void OnIsBusyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
        }

        private static void OnTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is InputButton instance))
            {
                return;
            }

            instance.m_Type = (ButtonType)e.NewValue;

            instance.UpdateControl();
        }

        private static void OnCollapseIfNotDesignerVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is InputButton instance) || !(e.NewValue is bool))
            {
                return;
            }

            bool newValue = (bool)e.NewValue;

            instance.m_CollapseIfNotDesignerVisible = newValue;

            instance.UpdateControl();
        }

        protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
        {
            this.IsDesignerPressed = true;
            this.UpdateControl();
        }

        protected override void OnPreviewMouseUp(MouseButtonEventArgs e)
        {
            this.IsDesignerPressed = false;
            this.UpdateControl();
        }

        private static void OnImageUpChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {

        }

        private static void OnImageUpDisabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {

        }

        private static void OnImageDownChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {

        }

        private static void OnImageDownDisabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {

        }

        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
        }

        public void Dispose()
        {
            this.Unloaded -= InputButton_Unloaded;
        }

        #endregion
    }
}
