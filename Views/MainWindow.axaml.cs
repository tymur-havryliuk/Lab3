using Avalonia.Controls;
using Avalonia.Data;
using Lab3.ViewModels;
using System.Collections.Generic;

namespace Lab3.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        protected override void OnDataContextChanged(System.EventArgs e)
        {
            base.OnDataContextChanged(e);
            if (DataContext is MainWindowViewModel vm)
            {
                vm.OwnerWindow = this;
                vm.OnColumnsChanged += UpdateGridColumns;
            }
        }

        private void UpdateGridColumns(IEnumerable<string> keys)
        {
            var grid = this.FindControl<DataGrid>("MainGrid");
            if (grid == null) return;

            grid.Columns.Clear();

            foreach (var key in keys)
            {
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = key,
                    Binding = new Binding($"[{key}]"),
                    Width = new DataGridLength(1, DataGridLengthUnitType.Star)
                });
            }
        }
    }
}