namespace VisualControls
{
    public delegate void TextChangedOnKeyboardClosedEventHandler(object sender, TextChangedFromKeyboardEventArgs e);

    public class TextChangedFromKeyboardEventArgs
    {
        public TextChangedFromKeyboardEventArgs(string oldValue, string newValue)
        {
            this.OldValue = oldValue;
            this.NewValue = newValue;
        }

        public string OldValue { get; set; }

        public string NewValue { get; set; }
    }
}