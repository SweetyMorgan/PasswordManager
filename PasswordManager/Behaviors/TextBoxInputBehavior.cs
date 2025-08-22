using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PasswordManager.Behaviors
{
    public class TextBoxInputBehavior
    {
        public static readonly DependencyProperty AllowOnlyDigitsProperty =
            DependencyProperty.RegisterAttached(
                "AllowOnlyDigits",
                typeof(bool),
                typeof(TextBoxInputBehavior),
                new UIPropertyMetadata(false, OnAllowOnlyDigitsChanged));

        public static bool GetAllowOnlyDigits(DependencyObject obj)
        {
            return (bool)obj.GetValue(AllowOnlyDigitsProperty);
        }

        public static void SetAllowOnlyDigits(DependencyObject obj, bool value)
        {
            obj.SetValue(AllowOnlyDigitsProperty, value);
        }

        private static void OnAllowOnlyDigitsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is System.Windows.Controls.TextBox textBox)
            {
                bool allowOnlyDigits = (bool)e.NewValue;

                if (allowOnlyDigits)
                {
                    textBox.PreviewTextInput += TextBox_PreviewTextInput;
                    System.Windows.DataObject.AddPastingHandler(textBox, OnPaste);
                }
                else
                {
                    textBox.PreviewTextInput -= TextBox_PreviewTextInput;
                    System.Windows.DataObject.RemovePastingHandler(textBox, OnPaste);
                }
            }
        }

        private static void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private static void OnPaste(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(System.Windows.DataFormats.Text))
            {
                string text = e.DataObject.GetData(System.Windows.DataFormats.Text) as string ?? string.Empty;
                if (!text.All(char.IsDigit))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }
    }
}
