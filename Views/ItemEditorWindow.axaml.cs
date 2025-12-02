using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Lab3.Views
{
    public partial class ItemEditorWindow : Window
    {
        public ItemEditorWindow() => InitializeComponent();

        private void OnOkClick(object? sender, RoutedEventArgs e) => Close(true);
        private void OnCancelClick(object? sender, RoutedEventArgs e) => Close(false);
    }
}