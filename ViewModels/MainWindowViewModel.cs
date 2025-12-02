using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Lab3.Services;
using Lab3.Views;
using ReactiveUI;

namespace Lab3.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        public event Action<IEnumerable<string>>? OnColumnsChanged;

        private List<Dictionary<string, string>> _allItems;
        private ObservableCollection<Dictionary<string, string>> _filteredItems;
        private Dictionary<string, string>? _selectedItem;
        
        private List<string> _currentKeys;

        public ObservableCollection<SearchFieldViewModel> SearchFields { get; }

        public Window? OwnerWindow { get; set; }

        public MainWindowViewModel()
        {
            _allItems = new List<Dictionary<string, string>>();
            _filteredItems = new ObservableCollection<Dictionary<string, string>>();
            _currentKeys = new List<string>();
            SearchFields = new ObservableCollection<SearchFieldViewModel>();

            LoadCommand = new RelayCommand(async _ => await LoadData());
            SaveCommand = new RelayCommand(async _ => await SaveData());
            AddCommand = new RelayCommand(async _ => await AddItem());
            EditCommand = new RelayCommand(async _ => await EditItem());
            DeleteCommand = new RelayCommand(_ => DeleteItem());
            AboutCommand = new RelayCommand(async _ => await ShowAbout());
            ClearSearchCommand = new RelayCommand(_ => ClearSearch());
        }

        public ObservableCollection<Dictionary<string, string>> FilteredItems
        {
            get => _filteredItems;
            set => RaiseAndSetIfChanged(ref _filteredItems, value);
        }

        public Dictionary<string, string>? SelectedItem
        {
            get => _selectedItem;
            set => RaiseAndSetIfChanged(ref _selectedItem, value);
        }

        // --- ЛОГІКА ---

        private async Task LoadData()
        {
            if (OwnerWindow == null) return;
            var topLevel = TopLevel.GetTopLevel(OwnerWindow);
            
            var files = await topLevel!.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Відкрити JSON",
                AllowMultiple = false,
                FileTypeFilter = new[] { new FilePickerFileType("JSON Files") { Patterns = new[] { "*.json" } } }
            });

            if (files.Count >= 1)
            {
                _allItems = await FileService.LoadAsync(files[0].Path.LocalPath);
                
                UpdateKeys();
                
                GenerateSearchFields();
                
                ApplyFilter();
            }
        }

        private void UpdateKeys()
        {
            _currentKeys = _allItems.SelectMany(d => d.Keys).Distinct().ToList();
            
            OnColumnsChanged?.Invoke(_currentKeys);
        }

        private void GenerateSearchFields()
        {
            SearchFields.Clear();
            foreach (var key in _currentKeys)
            {
                var field = new SearchFieldViewModel(key);
                
                field.PropertyChanged += (s, e) => 
                {
                    if (e.PropertyName == nameof(SearchFieldViewModel.Value))
                        ApplyFilter();
                };
                
                SearchFields.Add(field);
            }
        }

        private void ApplyFilter()
        {
            var query = _allItems.AsEnumerable();

            foreach (var field in SearchFields)
            {
                if (!string.IsNullOrWhiteSpace(field.Value))
                {
                    query = query.Where(item => 
                        item.ContainsKey(field.Key) && 
                        item[field.Key].Contains(field.Value, StringComparison.OrdinalIgnoreCase));
                }
            }

            FilteredItems = new ObservableCollection<Dictionary<string, string>>(query.ToList());
        }

        private void ClearSearch()
        {
            foreach (var field in SearchFields)
            {
                field.Value = string.Empty; 
            }
        }

        private async Task SaveData()
        {
            if (OwnerWindow == null) return;
            var topLevel = TopLevel.GetTopLevel(OwnerWindow);

            var file = await topLevel!.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Зберегти JSON",
                DefaultExtension = "json",
                FileTypeChoices = new[] { new FilePickerFileType("JSON Files") { Patterns = new[] { "*.json" } } }
            });

            if (file != null)
            {
                await FileService.SaveAsync(file.Path.LocalPath, _allItems);
            }
        }

        private async Task AddItem()
        {
            if (OwnerWindow == null) return;
            // Передаємо ключі, щоб знати, які поля створювати
            var vm = new ItemEditorViewModel(_currentKeys);
            var window = new ItemEditorWindow { DataContext = vm };

            var result = await window.ShowDialog<bool>(OwnerWindow);
            if (result)
            {
                _allItems.Add(vm.GetItem());
                ApplyFilter();
            }
        }

        private async Task EditItem()
        {
            if (SelectedItem == null || OwnerWindow == null) return;

            var vm = new ItemEditorViewModel(_currentKeys, SelectedItem);
            var window = new ItemEditorWindow { DataContext = vm };

            var result = await window.ShowDialog<bool>(OwnerWindow);
            if (result)
            {
                var newItem = vm.GetItem();
                int index = _allItems.IndexOf(SelectedItem);
                if (index != -1)
                {
                    _allItems[index] = newItem;
                    ApplyFilter();
                }
            }
        }

        private void DeleteItem()
        {
            if (SelectedItem != null)
            {
                _allItems.Remove(SelectedItem);
                ApplyFilter();
            }
        }

        private async Task ShowAbout()
        {
            if (OwnerWindow == null) return;
            var window = new AboutWindow { DataContext = new AboutViewModel() };
            await window.ShowDialog(OwnerWindow);
        }
        
        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AboutCommand { get; }
        public ICommand ClearSearchCommand { get; }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        public RelayCommand(Action<object?> execute) { _execute = execute; }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => _execute(parameter);
        public event EventHandler? CanExecuteChanged;
    }
}