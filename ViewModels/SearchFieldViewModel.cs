using ReactiveUI;

namespace Lab3.ViewModels
{
    public class SearchFieldViewModel : ViewModelBase
    {
        private string _value = string.Empty;

        public string Key { get; }
        
        public string Value
        {
            get => _value;
            set => RaiseAndSetIfChanged(ref _value, value);
        }

        public SearchFieldViewModel(string key, string initialValue = "")
        {
            Key = key;
            Value = initialValue;
        }
    }
}