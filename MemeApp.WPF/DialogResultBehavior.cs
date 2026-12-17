using System.Windows;

namespace MemeApp.WPF
{
    /// <summary>
    /// Присоединённое свойство для закрытия окна через привязку DialogResult в XAML.
    /// </summary>
    public static class DialogResultBehavior
    {
        public static readonly DependencyProperty ResultProperty =
            DependencyProperty.RegisterAttached(
                "Result",
                typeof(bool?),
                typeof(DialogResultBehavior),
                new PropertyMetadata(null, OnResultChanged));

        public static bool? GetResult(DependencyObject obj) => (bool?)obj.GetValue(ResultProperty);

        public static void SetResult(DependencyObject obj, bool? value) => obj.SetValue(ResultProperty, value);

        private static void OnResultChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Window window && e.NewValue is bool result)
            {
                window.DialogResult = result;
            }
        }
    }
}