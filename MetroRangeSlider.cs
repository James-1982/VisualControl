using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace VisualControls
{
    /// <summary>
    /// A slider that provides the a range
    /// </summary>
    [DefaultEvent("RangeSelectionChanged"),
   TemplatePart(Name = "PART_RangeSliderContainer", Type = typeof(StackPanel)),
   TemplatePart(Name = "PART_LeftEdge", Type = typeof(RepeatButton)),
   TemplatePart(Name = "PART_RightEdge", Type = typeof(RepeatButton)),
   TemplatePart(Name = "PART_LeftThumb", Type = typeof(Thumb)),
   TemplatePart(Name = "PART_MiddleThumb", Type = typeof(Thumb)),
   TemplatePart(Name = "PART_RightThumb", Type = typeof(Thumb))]
    public sealed class MetroRangeSlider : Control
    {
        #region Data members

        bool internalUpdate = false;
        const double RepeatButtonMoveRatio = 0.1;//used to move the selection by x ratio when click the repeat buttons
        const double DefaultSplittersThumbWidth = 10;
        Thumb centerThumb; //the center thumb to move the range around
        Thumb leftThumb;//the left thumb that is used to expand the range selected
        Thumb rightThumb;//the right thumb that is used to expand the range selected
        RepeatButton leftButton;//the left side of the control (movable left part)
        RepeatButton rightButton;//the right side of the control (movable right part)
        StackPanel visualElementsContainer;//stackpanel to store the visual elements for this control

        #endregion

        #region properties and events

        /// <summary>
        /// The min value for the range of the range slider
        /// </summary>
        public long Minimum
        {
            get => (long)GetValue(MinimumProperty);
            set => SetValue(MinimumProperty, value);
        }

        /// <summary>
        /// The min value for the range of the range slider
        /// </summary>
        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(nameof(Minimum), typeof(long), typeof(MetroRangeSlider),
                                   new UIPropertyMetadata((long)0, delegate (DependencyObject sender, DependencyPropertyChangedEventArgs e)
                {
                    MetroRangeSlider slider = (MetroRangeSlider)sender;
                    if (!slider.internalUpdate)//check if the property is set internally
                    {
                        slider.ReCalculateRanges();
                        slider.ReCalculateWidths();
                    }
                }));


        /// <summary>
        /// The max value for the range of the range slider
        /// </summary>
        public long Maximum
        {
            get => (long)GetValue(MaximumProperty);
            set => SetValue(MaximumProperty, value);
        }

        /// <summary>
        /// The max value for the range of the range slider
        /// </summary>
        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(nameof(Maximum), typeof(long), typeof(MetroRangeSlider),
                                    new UIPropertyMetadata((long)1, delegate (DependencyObject sender, DependencyPropertyChangedEventArgs e)
                                        {
                                            MetroRangeSlider slider = (MetroRangeSlider)sender;
                                            if (!slider.internalUpdate)//check if the property is set internally
                                            {
                                                slider.ReCalculateRanges();
                                                slider.ReCalculateWidths();
                                            }
                                        }));


        /// <summary>
        /// The min value of the selected range of the range slider
        /// </summary>
        public long LowerValue
        {
            get => (long)GetValue(LowerValueSelectedProperty);
            set => SetValue(LowerValueSelectedProperty, value);
        }

        /// <summary>
        /// The min value of the selected range of the range slider
        /// </summary>
        public static readonly DependencyProperty LowerValueSelectedProperty = DependencyProperty.Register(nameof(LowerValue), typeof(long), typeof(MetroRangeSlider),
                                    new UIPropertyMetadata((long)0, delegate (DependencyObject sender, DependencyPropertyChangedEventArgs e)
                                        {
                                            MetroRangeSlider slider = (MetroRangeSlider)sender;
                                            if (!slider.internalUpdate)//check if the property is set internally
                                            {
                                                slider.ReCalculateWidths();
                                                slider.OnRangeSelectionChanged(new RangeSelectionChangedEventArgs(slider));
                                            }
                                        }));


        /// <summary>
        /// The max value of the selected range of the range slider
        /// </summary>
        public long UpperValue
        {
            get { return (long)GetValue(UpperValueProperty); }
            set { SetValue(UpperValueProperty, value); }
        }

        /// <summary>
        /// The max value of the selected range of the range slider
        /// </summary>
        public static readonly DependencyProperty UpperValueProperty = DependencyProperty.Register(nameof(UpperValue), typeof(long), typeof(MetroRangeSlider),
                                    new UIPropertyMetadata((long)0, delegate (DependencyObject sender, DependencyPropertyChangedEventArgs e)
                                    {
                                        MetroRangeSlider slider = (MetroRangeSlider)sender;
                                        if (!slider.internalUpdate)//check if the property is set internally
                                        {
                                            slider.ReCalculateWidths();
                                            slider.OnRangeSelectionChanged(new RangeSelectionChangedEventArgs(slider));
                                        }
                                    }));


        /// <summary>
        /// The min range value that you can have for the range slider
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when MinRange is set less than 0</exception>
        public long MinRange
        {
            get => (long)GetValue(MinRangeProperty);
            set => SetValue(MinRangeProperty, value);
        }

        /// <summary>
        /// The min range value that you can have for the range slider
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when MinRange is set less than 0</exception>
        public static readonly DependencyProperty MinRangeProperty = DependencyProperty.Register(nameof(MinRange), typeof(long), typeof(MetroRangeSlider),
                                     new UIPropertyMetadata((long)0, delegate (DependencyObject sender, DependencyPropertyChangedEventArgs e)
                                     {
                                         if ((long)e.NewValue < 0)
                                         {
                                             throw new ArgumentOutOfRangeException("value", "value for MinRange cannot be less than 0");
                                         }

                                         MetroRangeSlider slider = (MetroRangeSlider)sender;

                                         if (!slider.internalUpdate)//check if the property is set internally
                                         {
                                             slider.internalUpdate = true;//set flag to signal that the properties are being set by the object itself
                                             slider.UpperValue = Math.Max(slider.UpperValue, slider.LowerValue + (long)e.NewValue);
                                             slider.Maximum = Math.Max(slider.Maximum, slider.UpperValue);
                                             slider.internalUpdate = false;//set flag to signal that the properties are being set by the object itself

                                             slider.ReCalculateRanges();
                                             slider.ReCalculateWidths();
                                         }
                                     }));


        /// <summary>
        /// The max range value that you can have for the range slider
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when MAxRange is set less than 0</exception>
        public long MaxRange
        {
            get => (long)GetValue(MaxRangeProperty);
            set => SetValue(MaxRangeProperty, value);
        }

        /// <summary>
        /// The min range value that you can have for the range slider
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when MinRange is set less than 0</exception>
        public static readonly DependencyProperty MaxRangeProperty = DependencyProperty.Register(nameof(MaxRange), typeof(long), typeof(MetroRangeSlider),
                                     new UIPropertyMetadata((long)10, delegate (DependencyObject sender, DependencyPropertyChangedEventArgs e)
                                     {
                                         if ((long)e.NewValue < 0)
                                         {
                                             throw new ArgumentOutOfRangeException("value", "value for MaxRange cannot be less than 0");
                                         }

                                         MetroRangeSlider slider = (MetroRangeSlider)sender;

                                         if (!slider.internalUpdate)//check if the property is set internally
                                         {
                                         }
                                     }));

        /// <summary>
        /// Event raised whenever the selected range is changed
        /// </summary>
        public static readonly RoutedEvent RangeSelectionChangedEvent = EventManager.RegisterRoutedEvent("RangeSelectionChanged", RoutingStrategy.Bubble, typeof(RangeSelectionChangedEventHandler), typeof(MetroRangeSlider));

        /// <summary>
        /// Event raised whenever the selected range is changed
        /// </summary>
        public event RangeSelectionChangedEventHandler RangeSelectionChanged
        {
            add { AddHandler(RangeSelectionChangedEvent, value); }
            remove { RemoveHandler(RangeSelectionChangedEvent, value); }
        }

        #endregion

        #region Commands

        /// <summary>
        /// Command to move back the selection
        /// </summary>
        public static RoutedUICommand MoveBack = new RoutedUICommand(nameof(MoveBack), nameof(MoveBack), typeof(MetroRangeSlider),
                new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.B, ModifierKeys.Control) }));

        /// <summary>
        /// Command to move forward the selection
        /// </summary>
        public static RoutedUICommand MoveForward = new RoutedUICommand(nameof(MoveForward), nameof(MoveForward), typeof(MetroRangeSlider),
                new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.F, ModifierKeys.Control) }));

        /// <summary>
        /// Command to move all forward the selection
        /// </summary>
        public static RoutedUICommand MoveAllForward = new RoutedUICommand(nameof(MoveAllForward), nameof(MoveAllForward), typeof(MetroRangeSlider),
                new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.F, ModifierKeys.Alt) }));

        /// <summary>
        /// Command to move all back the selection
        /// </summary>
        public static RoutedUICommand MoveAllBack = new RoutedUICommand(nameof(MoveAllBack), nameof(MoveAllBack), typeof(MetroRangeSlider),
                new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.B, ModifierKeys.Alt) }));

        #endregion

        /// <summary>
        /// Default constructor
        /// </summary>
        public MetroRangeSlider()
        {
            CommandBindings.Add(new CommandBinding(MoveBack, MoveBackHandler));
            CommandBindings.Add(new CommandBinding(MoveForward, MoveForwardHandler));
            CommandBindings.Add(new CommandBinding(MoveAllForward, MoveAllForwardHandler));
            CommandBindings.Add(new CommandBinding(MoveAllBack, MoveAllBackHandler));

            //hook to the size change event of the range slider
            DependencyPropertyDescriptor.FromProperty(ActualWidthProperty, typeof(MetroRangeSlider)).AddValueChanged(this, delegate { ReCalculateWidths(); });
        }

        /// <summary>
        /// Static constructor
        /// </summary>
        static MetroRangeSlider()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MetroRangeSlider), new FrameworkPropertyMetadata(typeof(MetroRangeSlider)));
        }

        #region Command handlers

        void MoveAllBackHandler(object sender, ExecutedRoutedEventArgs e)
        {
            ResetSelection(true);
        }

        void MoveAllForwardHandler(object sender, ExecutedRoutedEventArgs e)
        {
            ResetSelection(false);
        }

        void MoveBackHandler(object sender, ExecutedRoutedEventArgs e)
        {
            MoveSelection(true);
        }

        void MoveForwardHandler(object sender, ExecutedRoutedEventArgs e)
        {
            MoveSelection(false);
        }

        #endregion

        #region event handlers for visual elements to drag the range

        //drag thumb from the right splitter
        private void RightThumbDragDelta(object sender, DragDeltaEventArgs e)
        {
            //if (CheckMaxRangeRight(centerThumb, rightButton, e.HorizontalChange))
            //{
            MoveThumb(centerThumb, rightButton, e.HorizontalChange);
            ReCalculateRangeSelected(false, true);
            //}
        }

        private bool CheckMaxRangeRight(Thumb centerThumb, RepeatButton rightButton, double horizontalChange)
        {
            double change = GetChange(centerThumb, rightButton, horizontalChange);
            var centerThumbWidth = centerThumb.Width + change;
            var rightButtonWidth = rightButton.Width - change;

            var upperValue = (rightButtonWidth == 0.0) ? Maximum : Math.Min(Maximum, (long)(Maximum - movableRange * rightButtonWidth / movableWidth));

            return !(Math.Abs(upperValue - LowerValue) >= MaxRange);
        }

        //drag thumb from the left splitter
        private void LeftThumbDragDelta(object sender, DragDeltaEventArgs e)
        {
            //if (CheckMaxRangeLeft(leftButton, centerThumb, e.HorizontalChange))
            //{
            MoveThumb(leftButton, centerThumb, e.HorizontalChange);
            ReCalculateRangeSelected(true, false);
            //}
        }

        private bool CheckMaxRangeLeft(RepeatButton leftButton, Thumb centerThumb, double horizontalChange)
        {
            double change = GetChange(leftButton, centerThumb, horizontalChange);
            var leftbuttonWith = leftButton.Width + change;
            var centerThumbWidth = centerThumb.Width - change;

            var lowerValue = (leftbuttonWith == 0.0) ? Minimum : Math.Max(Minimum, (long)(Minimum + movableRange * leftbuttonWith / movableWidth));

            return !(Math.Abs(UpperValue - lowerValue) >= MaxRange);
        }

        //left repeat button clicked
        private void LeftButtonClick(object sender, RoutedEventArgs e)
        {
            MoveSelection(true);
        }
        //right repeat button clicked
        private void RightButtonClick(object sender, RoutedEventArgs e)
        {
            MoveSelection(false);
        }

        //drag thumb from the middle
        private void CenterThumbDragDelta(object sender, DragDeltaEventArgs e)
        {
            MoveThumb(leftButton, rightButton, e.HorizontalChange);
            ReCalculateRangeSelected(true, true);
        }

        #endregion

        #region logic to resize range

        //resizes the left column and the right column
        private static void MoveThumb(FrameworkElement x, FrameworkElement y, double horizontalChange)
        {
            double change = GetChange(x, y, horizontalChange);
            x.Width += change;
            y.Width -= change;
        }

        private static double GetChange(FrameworkElement x, FrameworkElement y, double horizonalChange)
        {
            double change = 0;
            if (horizonalChange < 0) //slider went left
            {
                change = GetChangeKeepPositive(x.Width, horizonalChange);
            }
            else if (horizonalChange > 0) //slider went right if(horizontal change == 0 do nothing)
            {
                change = -GetChangeKeepPositive(y.Width, -horizonalChange);
            }

            return change;
        }

        //ensures that the new value (newValue param) is a valid value. returns false if not
        private static double GetChangeKeepPositive(double width, double increment)
        {
            return Math.Max(width + increment, 0) - width;
        }

        #endregion

        #region logic to calculate the range

        long movableRange = 0;

        double movableWidth = 0;

        //recalculates the movableRange. called from the Maximum setter, Minimum setter and MinRange setter
        private void ReCalculateRanges()
        {
            movableRange = Maximum - Minimum - MinRange;
        }

        //recalculates the movableWidth. called whenever the width of the control changes
        private void ReCalculateWidths()
        {
            if (leftButton != null && rightButton != null && centerThumb != null)
            {
                movableWidth = Math.Max(ActualWidth - rightThumb.ActualWidth - leftThumb.ActualWidth - centerThumb.MinWidth, 1);
                leftButton.Width = Math.Max(movableWidth * (LowerValue - Minimum) / movableRange, 0);
                rightButton.Width = Math.Max(movableWidth * (Maximum - UpperValue) / movableRange, 0);
                centerThumb.Width = Math.Max(ActualWidth - leftButton.Width - rightButton.Width - rightThumb.ActualWidth - leftThumb.ActualWidth, 0);
            }
        }

        //recalculates the rangeStartSelected called when the left thumb is moved and when the middle thumb is moved
        //recalculates the rangeStopSelected called when the right thumb is moved and when the middle thumb is moved
        private void ReCalculateRangeSelected(bool reCalculateStart, bool reCalculateStop)
        {
            internalUpdate = true;//set flag to signal that the properties are being set by the object itself
            if (reCalculateStart)
            {
                // Make sure to get exactly rangestart if thumb is at the start
                if (leftButton.Width == 0.0)
                {
                    LowerValue = Minimum;
                }
                else
                {
                    LowerValue = Math.Max(Minimum, (long)(Minimum + movableRange * leftButton.Width / movableWidth));
                }
            }

            if (reCalculateStop)
            {
                // Make sure to get exactly rangestop if thumb is at the end
                if (rightButton.Width == 0.0)
                {
                    UpperValue = Maximum;
                }
                else
                {
                    UpperValue = Math.Min(Maximum, (long)(Maximum - movableRange * rightButton.Width / movableWidth));
                }
            }

            internalUpdate = false;//set flag to signal that the properties are being set by the object itself

            if (reCalculateStart || reCalculateStop)
            {
                //raise the RangeSelectionChanged event
                OnRangeSelectionChanged(new RangeSelectionChangedEventArgs(this));
            }
        }

        /// <summary>
        /// moves the current selection with x value
        /// </summary>
        /// <param name="isLeft">True if you want to move to the left</param>
        public void MoveSelection(bool isLeft)
        {
            double widthChange = RepeatButtonMoveRatio * (UpperValue - LowerValue) * movableWidth / movableRange;

            widthChange = isLeft ? -widthChange : widthChange;
            MoveThumb(leftButton, rightButton, widthChange);
            ReCalculateRangeSelected(true, true);
        }

        /// <summary>
        /// Reset the Slider to the Start/End
        /// </summary>
        /// <param name="isStart">Pass true to reset to start point</param>
        public void ResetSelection(bool isStart)
        {
            double widthChange = Maximum - Minimum;
            widthChange = isStart ? -widthChange : widthChange;

            MoveThumb(leftButton, rightButton, widthChange);
            ReCalculateRangeSelected(true, true);
        }

        ///<summary>
        /// Change the range selected 
        ///</summary>
        ///<param name="span">The steps</param>
        public void MoveSelection(long span)
        {
            if (span > 0)
            {
                if (UpperValue + span > Maximum)
                {
                    span = Maximum - UpperValue;
                }
            }
            else
            {
                if (LowerValue + span < Minimum)
                {
                    span = Minimum - LowerValue;
                }
            }

            if (span != 0)
            {
                internalUpdate = true;//set flag to signal that the properties are being set by the object itself
                LowerValue += span;
                UpperValue += span;
                ReCalculateWidths();
                internalUpdate = false;//set flag to signal that the properties are being set by the object itself

                OnRangeSelectionChanged(new RangeSelectionChangedEventArgs(this));
            }
        }

        /// <summary>
        /// Sets the selected range in one go. If the selection is invalid, nothing happens.
        /// </summary>
        /// <param name="selectionStart">New selection start value</param>
        /// <param name="selectionStop">New selection stop value</param>
        public void SetSelectedRange(long selectionStart, long selectionStop)
        {
            long start = Math.Max(Minimum, selectionStart);
            long stop = Math.Min(selectionStop, Maximum);
            start = Math.Min(start, Maximum - MinRange);
            stop = Math.Max(Minimum + MinRange, stop);
            if (stop >= start + MinRange)
            {
                internalUpdate = true;//set flag to signal that the properties are being set by the object itself
                LowerValue = start;
                UpperValue = stop;
                ReCalculateWidths();
                internalUpdate = false;//set flag to signal that the properties are being set by the object itself
                OnRangeSelectionChanged(new RangeSelectionChangedEventArgs(this));
            }
        }

        /// <summary>
        /// Changes the selected range to the supplied range
        /// </summary>
        /// <param name="span">The span to zoom</param>
        public void ZoomToSpan(long span)
        {
            internalUpdate = true;//set flag to signal that the properties are being set by the object itself
                                  // Ensure new span is within the valid range
            span = Math.Min(span, Maximum - Minimum);
            span = Math.Max(span, MinRange);
            if (span == UpperValue - LowerValue)
                return; // No change

            // First zoom half of it to the right
            long rightChange = (span - (UpperValue - LowerValue)) / 2;
            long leftChange = rightChange;

            // If we will hit the right edge, spill over the leftover change to the other side
            if (rightChange > 0 && UpperValue + rightChange > Maximum)
                leftChange += rightChange - (Maximum - UpperValue);
            UpperValue = Math.Min(UpperValue + rightChange, Maximum);
            rightChange = 0;

            // If we will hit the left edge and there is space on the right, add the leftover change to the other side
            if (leftChange > 0 && LowerValue - leftChange < Minimum)
                rightChange = Minimum - (LowerValue - leftChange);
            LowerValue = Math.Max(LowerValue - leftChange, Minimum);
            if (rightChange > 0) // leftovers to the right
                UpperValue = Math.Min(UpperValue + rightChange, Maximum);

            ReCalculateWidths();
            internalUpdate = false;//set flag to signal that the properties are being set by the object itself
            OnRangeSelectionChanged(new RangeSelectionChangedEventArgs(this));
        }

        #endregion

        //Raises the RangeSelectionChanged event
        private void OnRangeSelectionChanged(RangeSelectionChangedEventArgs e)
        {
            e.RoutedEvent = RangeSelectionChangedEvent;
            RaiseEvent(e);
        }

        /// <summary>
        /// Overide to get the visuals from the control template
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            visualElementsContainer = EnforceInstance<StackPanel>("PART_RangeSliderContainer");
            centerThumb = EnforceInstance<Thumb>("PART_MiddleThumb");
            leftButton = EnforceInstance<RepeatButton>("PART_LeftEdge");
            rightButton = EnforceInstance<RepeatButton>("PART_RightEdge");
            leftThumb = EnforceInstance<Thumb>("PART_LeftThumb");
            rightThumb = EnforceInstance<Thumb>("PART_RightThumb");
            InitializeVisualElementsContainer();
            ReCalculateWidths();
        }

        #region Helper

        private T EnforceInstance<T>(string partName) where T : FrameworkElement, new()
        {
            if (!(GetTemplateChild(partName) is T element))
            {
                element = new T();
            }

            return element;
        }

        //adds all visual element to the conatiner
        private void InitializeVisualElementsContainer()
        {
            visualElementsContainer.Orientation = Orientation.Horizontal;
            leftThumb.Width = DefaultSplittersThumbWidth;
            leftThumb.Tag = "left";
            rightThumb.Width = DefaultSplittersThumbWidth;
            rightThumb.Tag = "right";

            //handle the drag delta
            centerThumb.DragDelta += CenterThumbDragDelta;
            leftThumb.DragDelta += LeftThumbDragDelta;
            rightThumb.DragDelta += RightThumbDragDelta;
            leftButton.Click += LeftButtonClick;
            rightButton.Click += RightButtonClick;

        }

        #endregion
    }

    /// <summary>
    /// Delegate for the RangeSelectionChanged event
    /// </summary>
    /// <param name="sender">The object raising the event</param>
    /// <param name="e">The event arguments</param>
    public delegate void RangeSelectionChangedEventHandler(object sender, RangeSelectionChangedEventArgs e);

    /// <summary>
    /// Event arguments for the Range slider RangeSelectionChanged event
    /// </summary>
    public class RangeSelectionChangedEventArgs : RoutedEventArgs
    {
        private long newLowerValue;

        /// <summary>
        /// The new range start selected in the range slider
        /// </summary>
        public long NewLowerValue
        {
            get { return newLowerValue; }
            set { newLowerValue = value; }
        }

        private long newUpperValue;

        /// <summary>
        /// The new range stop selected in the range slider
        /// </summary>
        public long NewUpperValue
        {
            get { return newUpperValue; }
            set { newUpperValue = value; }
        }

        /// <summary>
        /// sets the range start and range stop for the event args
        /// </summary>
        /// <param name="newLowerValue">The new range start set</param>
        /// <param name="newUpperValue">The new range stop set</param>
        internal RangeSelectionChangedEventArgs(long newLowerValue, long newUpperValue)
        {
            this.newLowerValue = newLowerValue;
            this.newUpperValue = newUpperValue;
        }

        /// <summary>
        /// sets the range start and range stop for the event args by using the slider RangeStartSelected and RangeStopSelected properties
        /// </summary>
        /// <param name="slider">The slider to get the info from</param>
        internal RangeSelectionChangedEventArgs(MetroRangeSlider slider) : this(slider.LowerValue, slider.UpperValue)
        { }
    }
}
