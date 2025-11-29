using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace PolytechActive.Helpers
{
    public static class TextHighlighter
    {
        public static readonly DependencyProperty SearchTextProperty =
            DependencyProperty.RegisterAttached(
                "SearchText",
                typeof(string),
                typeof(TextHighlighter),
                new PropertyMetadata(string.Empty, OnSearchTextChanged));

        public static string GetSearchText(DependencyObject obj)
        {
            return (string)obj.GetValue(SearchTextProperty);
        }

        public static void SetSearchText(DependencyObject obj, string value)
        {
            obj.SetValue(SearchTextProperty, value);
        }

        private static readonly DependencyProperty IsHookedProperty =
            DependencyProperty.RegisterAttached(
                "IsHooked",
                typeof(bool),
                typeof(TextHighlighter),
                new PropertyMetadata(false));

        private static readonly DependencyProperty IsUpdatingProperty =
            DependencyProperty.RegisterAttached(
                "IsUpdating",
                typeof(bool),
                typeof(TextHighlighter),
                new PropertyMetadata(false));

        private static void OnSearchTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBlock textBlock)
            {
                if (!(bool)textBlock.GetValue(IsHookedProperty))
                {
                    var descriptor = DependencyPropertyDescriptor.FromProperty(TextBlock.TextProperty, typeof(TextBlock));
                    descriptor.AddValueChanged(textBlock, (s, args) => UpdateHighlight(textBlock));
                    textBlock.SetValue(IsHookedProperty, true);
                }

                UpdateHighlight(textBlock);
            }
        }

        private static void UpdateHighlight(TextBlock textBlock)
        {
            if ((bool)textBlock.GetValue(IsUpdatingProperty)) return;

            string searchText = GetSearchText(textBlock);
            string fullText = textBlock.Text;

            if (string.IsNullOrEmpty(fullText)) return;

            if (string.IsNullOrEmpty(searchText))
            {
                textBlock.SetValue(IsUpdatingProperty, true);
                textBlock.Inlines.Clear();
                textBlock.Inlines.Add(new Run(fullText));
                textBlock.SetValue(IsUpdatingProperty, false);
                return;
            }

            textBlock.SetValue(IsUpdatingProperty, true);
            textBlock.Inlines.Clear();

            int currentIndex = 0;
            while (currentIndex < fullText.Length)
            {
                int index = fullText.IndexOf(searchText, currentIndex, StringComparison.OrdinalIgnoreCase);

                if (index == -1)
                {
                    textBlock.Inlines.Add(new Run(fullText.Substring(currentIndex)));
                    break;
                }

                if (index > currentIndex)
                {
                    textBlock.Inlines.Add(new Run(fullText.Substring(currentIndex, index - currentIndex)));
                }

                var highlightRun = new Run(fullText.Substring(index, searchText.Length))
                {
                    Background = Brushes.Yellow,
                    Foreground = Brushes.Black   
                };
                textBlock.Inlines.Add(highlightRun);

                currentIndex = index + searchText.Length;
            }

            textBlock.SetValue(IsUpdatingProperty, false);
        }
    }
}