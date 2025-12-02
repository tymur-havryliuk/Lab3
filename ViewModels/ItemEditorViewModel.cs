using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using ReactiveUI;

namespace Lab3.ViewModels
{
    public class ItemEditorViewModel : ViewModelBase
    {
        public ObservableCollection<SearchFieldViewModel> Fields { get; }

        public ItemEditorViewModel(IEnumerable<string> keys, Dictionary<string, string>? existingItem = null)
        {
            Fields = new ObservableCollection<SearchFieldViewModel>();

            foreach (var key in keys)
            {
                string val = "";
                if (existingItem != null && existingItem.ContainsKey(key))
                {
                    val = existingItem[key];
                }
                Fields.Add(new SearchFieldViewModel(key, val));
            }
        }

        public Dictionary<string, string> GetItem()
        {
            return Fields.ToDictionary(f => f.Key, f => f.Value);
        }
    }
}