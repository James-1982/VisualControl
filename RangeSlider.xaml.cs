using System;
using System.Windows;
using System.Windows.Controls;

namespace VisualControls
{
    public partial class RangeSlider : UserControl
    {
        #region Dependency Property

        public bool AllowFullRange
        {
            get => (bool)GetValue(AllowFullRangeProperty);
            set => SetValue(AllowFullRangeProperty, value);
        }
        public static readonly DependencyProperty AllowFullRangeProperty = DependencyProperty.Register(nameof(AllowFullRange), typeof(bool), typeof(RangeSlider), new UIPropertyMetadata(false));

        public int Minimum
        {
            get => (int)GetValue(MinimumProperty);
            set => SetValue(MinimumProperty, value);
        }
        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(nameof(Minimum), typeof(int), typeof(RangeSlider), new UIPropertyMetadata(0));

        public int LowerValue
        {
            get => (int)GetValue(LowerValueProperty);
            set => SetValue(LowerValueProperty, value);
        }
        public static readonly DependencyProperty LowerValueProperty = DependencyProperty.Register(nameof(LowerValue), typeof(int), typeof(RangeSlider), new UIPropertyMetadata(0));

        public int UpperValue
        {
            get => (int)GetValue(UpperValueProperty);
            set => SetValue(UpperValueProperty, value);
        }
        public static readonly DependencyProperty UpperValueProperty = DependencyProperty.Register(nameof(UpperValue), typeof(int), typeof(RangeSlider), new UIPropertyMetadata(0));

        public int Maximum
        {
            get => (int)GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }
        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(nameof(Maximum), typeof(int), typeof(RangeSlider), new UIPropertyMetadata(1));

        public bool ShowCentralMarker
        {
            get => (bool)GetValue(ShowCentralMarkerProperty);
            set => SetValue(ShowCentralMarkerProperty, value);
        }
        public static readonly DependencyProperty ShowCentralMarkerProperty = DependencyProperty.Register(nameof(ShowCentralMarker), typeof(bool), typeof(RangeSlider), new UIPropertyMetadata(true, OnShowCentralMarkerChange));

        public int Range
        {
            get => (int)GetValue(RangeProperty);
            set => SetValue(RangeProperty, value);
        }
        public static readonly DependencyProperty RangeProperty = DependencyProperty.Register(nameof(Range), typeof(int), typeof(RangeSlider), new UIPropertyMetadata(0, OnRangeChange));

        #endregion

        public RangeSlider()
        {
            InitializeComponent();

            this.Loaded += OnSliderLoaded;
        }

        private void OnSliderLoaded(object sender, RoutedEventArgs e)
        {
            LowerSlider.ValueChanged += OnLowerSliderValueChanged;
            UpperSlider.ValueChanged += OnUpperSliderValueChanged;

            OnLowerSliderValueChanged(this, new RoutedPropertyChangedEventArgs<double>(0, LowerSlider.Value));
            OnUpperSliderValueChanged(this, new RoutedPropertyChangedEventArgs<double>(0, UpperSlider.Value));
        }

        private void OnLowerSliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (AllowFullRange)
            {
                UpperSlider.Value = Math.Max(UpperSlider.Value, LowerSlider.Value);
            }
            else
            {
                if (e.NewValue > 0) LowerValue = 0;
            }

            if (Range > 0)
            {
                CheckRangeOnLowValueChange();
            }
        }

        private void OnUpperSliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (AllowFullRange)
            {
                LowerSlider.Value = Math.Min(UpperSlider.Value, LowerSlider.Value);
            }
            else
            {
                if (e.NewValue < 0) UpperValue = 0;
            }

            if (Range > 0)
            {
                CheckRangeOnUpperValueChange();
            }
        }

        private static void OnShowCentralMarkerChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is RangeSlider instance)
            {
                instance.Marker.Visibility = (bool)e.NewValue ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private static void OnRangeChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is RangeSlider instance)
            {
                if ((int)e.NewValue < (int)e.OldValue && ((instance.UpperValue - instance.LowerValue) > (int)e.NewValue))
                {
                    while ((instance.UpperValue - instance.LowerValue) > (int)e.NewValue)
                    {
                        instance.LowerValue -= 1;
                        instance.UpperValue -= 1;
                    }
                }
            }
        }

        private void CheckRangeOnLowValueChange()
        {
            if ((UpperValue - LowerValue) > Range)
            {
                UpperValue -= UpperValue - LowerValue - Range;
            }
        }

        private void CheckRangeOnUpperValueChange()
        {
            if ((UpperValue - LowerValue) > Range)
            {
                LowerValue += UpperValue - LowerValue - Range;
            }
        }
    }
}