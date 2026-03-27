using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace VisualControls
{
    /// <summary>
    /// Logica di interazione per JTimePicker.xaml
    /// </summary>  
    public partial class JTimePicker : UserControl
    {
        #region Properties

        private List<object> _hours { get; set; } = new List<object>();

        #endregion

        #region Dependecy Property

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(JTimePicker), new PropertyMetadata("Set", null));
        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty TitleFontSizeProperty = DependencyProperty.Register(nameof(TitleFontSize), typeof(double), typeof(JTimePicker), new PropertyMetadata((double)18, null));
        public double TitleFontSize
        {
            get => (double)GetValue(TitleFontSizeProperty);
            set => SetValue(TitleFontSizeProperty, value);
        }

        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(nameof(Color), typeof(Brush), typeof(JTimePicker), new PropertyMetadata(Brushes.LightSkyBlue, null));
        public Brush Color
        {
            get => (Brush)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        public static readonly DependencyProperty BackColorProperty = DependencyProperty.Register(nameof(BackColor), typeof(Brush), typeof(JTimePicker), new PropertyMetadata(Brushes.AntiqueWhite, null));
        public Brush BackColor
        {
            get => (Brush)GetValue(BackColorProperty);
            set => SetValue(BackColorProperty, value);
        }

        public static readonly DependencyProperty Format24Property = DependencyProperty.Register(nameof(Format24), typeof(bool), typeof(JTimePicker), new PropertyMetadata(false, OnFormatChange));
        public bool Format24
        {
            get => (bool)GetValue(Format24Property);
            set => SetValue(Format24Property, value);
        }

        public static readonly DependencyProperty SecondsVisibilityProperty = DependencyProperty.Register(nameof(SecondsVisibility), typeof(Visibility), typeof(JTimePicker), new PropertyMetadata(Visibility.Collapsed, null));
        public Visibility SecondsVisibility
        {
            get => (Visibility)GetValue(SecondsVisibilityProperty);
            set => SetValue(SecondsVisibilityProperty, value);
        }

        #region Lists

        public static readonly DependencyProperty HoursItemsProperty = DependencyProperty.Register(nameof(HoursItems), typeof(IList<object>), typeof(JTimePicker), new PropertyMetadata(new List<object>(), null));
        public IList<object> HoursItems
        {
            get => (IList<object>)GetValue(HoursItemsProperty);
            set => SetValue(HoursItemsProperty, value);
        }

        public static readonly DependencyProperty MinutesItemsProperty = DependencyProperty.Register(nameof(MinutesItems), typeof(IList<object>), typeof(JTimePicker), new PropertyMetadata(new List<object>(), null));
        public IList<object> MinutesItems
        {
            get => (IList<object>)GetValue(MinutesItemsProperty);
            set => SetValue(MinutesItemsProperty, value);
        }

        public static readonly DependencyProperty SecondsItemsProperty = DependencyProperty.Register(nameof(SecondsItems), typeof(IList<object>), typeof(JTimePicker), new PropertyMetadata(new List<object>(), null));
        public IList<object> SecondsItems
        {
            get => (IList<object>)GetValue(SecondsItemsProperty);
            set => SetValue(SecondsItemsProperty, value);
        }

        public static readonly DependencyProperty FormatItemsProperty = DependencyProperty.Register(nameof(FormatItems), typeof(IList<object>), typeof(JTimePicker), new PropertyMetadata(new List<object>() { "AM", "PM" }, null));
        public IList<object> FormatItems
        {
            get => (IList<object>)GetValue(FormatItemsProperty);
            set => SetValue(FormatItemsProperty, value);
        }

        #endregion

        #endregion

        #region Property Change Callback

        private static void OnFormatChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is JTimePicker instance) || !(e.NewValue is bool))
            {
                return;
            }

            instance.HoursItems = (bool)e.NewValue ? instance._hours : instance._hours.GetRange(1, 12);
            instance.SetInitialValue();
        }

        #endregion

        public JTimePicker()
        {
            InitializeComponent();
            SetUp();
            this.DataContext = this;
        }

        #region Events

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            this.Loaded -= OnLoaded;
            SetInitialValue();
        }

        #endregion

        #region Private

        private void SetUp()
        {
            for (int i = 0; i <= 59; i++)
            {
                if (i <= 23)
                {
                    _hours.Add($"{i:00}");
                }

                MinutesItems.Add($"{i:00}");
                SecondsItems.Add($"{i:00}");
            }

            HoursItems = Format24 ? _hours : _hours.GetRange(1, 12);
        }

        private void SetInitialValue()
        {
            var nowTime = DateTime.Now;

            this.Minutes.SetValue($"{nowTime.Minute:00}");
            this.Seconds.SetValue($"{nowTime.Second:00}");

            int initHour = nowTime.Hour;

            if (!Format24)
            {
                if (nowTime.Hour >= 13)
                {
                    initHour -= 12; 
                    this.TimeFormat.SetValue("PM");
                }
                else
                {
                    this.TimeFormat.SetValue("AM");
                }
            }

            this.Hours.SetValue($"{initHour:00}");
        }

        private void OnSetTime(object sender, RoutedEventArgs e)
        {
            string iString = BuildStringTime();

            //Here Insert code to set system Time

            if (DateTime.TryParse(iString, out DateTime dateValue))
                MessageBox.Show(dateValue.ToString());
            else
                MessageBox.Show("Unable to convert '{0}' to a date.", iString);
        }

        private string BuildStringTime()
        {
            DateTime now = DateTime.Now;

            string timeToSet = $"{now.Year}-{now.Month:00}-{now.Day:00}";

            string format = Format24 ? string.Empty : $" {this.TimeFormat.GetValue():00}";

            timeToSet += $" {this.Hours.GetValue():00}:{this.Minutes.GetValue():00}:{this.Seconds.GetValue():00}{format}";

            return timeToSet;
        }

        #endregion
    }
}
