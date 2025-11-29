using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using PolytechActive.ViewModels.Editors;

namespace PolytechActive.Views.Windows
{
    public partial class StudentEditWindow : Window
    {
        public StudentEditWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is StudentEditorViewModel editor)
            {
                editor.Validate();

                if (editor.HasErrors)
                {
                    MessageBox.Show("В данных есть ошибки валидации.\nПожалуйста, исправьте поля, выделенные красным.",
                                    "Ошибка валидации",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                    return;
                }

                editor.ApplyChanges();
                DialogResult = true;
            }
        }

        private void PhoneNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.TextChanged -= PhoneNumber_TextChanged;

                string rawText = textBox.Text;
                string digits = Regex.Replace(rawText, @"[^\d]", "");

                if (digits.Length == 0)
                {
                    textBox.Text = "";
                }
                else
                {
                    if (digits.Length > 11)
                    {
                        digits = digits.Substring(0, 11);
                    }

                    if (digits.Length > 0 && digits[0] != '7' && digits[0] != '8')
                    {
                        digits = "7" + digits;
                    }
                    else if (digits.Length > 0 && digits[0] == '8')
                    {
                        digits = "7" + digits.Substring(1);
                    }

                    if (digits.Length == 0) digits = "7";

                    string formatted = "+7";

                    if (digits.Length > 1)
                    {
                        formatted += "(" + digits.Substring(1, Math.Min(3, digits.Length - 1));
                    }

                    if (digits.Length > 4)
                    {
                        formatted += ")" + digits.Substring(4, Math.Min(3, digits.Length - 4));
                    }

                    if (digits.Length > 7)
                    {
                        formatted += "-" + digits.Substring(7, Math.Min(2, digits.Length - 7));
                    }

                    if (digits.Length > 9)
                    {
                        formatted += "-" + digits.Substring(9, Math.Min(2, digits.Length - 9));
                    }

                    textBox.Text = formatted;
                    textBox.CaretIndex = textBox.Text.Length;
                }

                textBox.TextChanged += PhoneNumber_TextChanged;
            }
        }
    }
}