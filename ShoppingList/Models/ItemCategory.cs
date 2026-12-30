using System.Collections.ObjectModel;
using System.ComponentModel;

namespace ShoppingList.Models
{
    public class ItemCategory : INotifyPropertyChanged
    {
        private bool _isExpanded = true;
        public string Name { get; set; } = "";
        public ObservableCollection<ShoppingListItem> Items { get; set; } = new();
        public event PropertyChangedEventHandler? PropertyChanged;

        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded == value) return;
                _isExpanded = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsExpanded)));
            }
        }

        public void AddItem(ShoppingListItem item)
        {
            int index = Items.Count(i => !i.Status);
            Items.Insert(index, item);
        }

        public void SortItems()
        {
            var sorted = Items.OrderBy(i => i.Status).ToList();

            for (int i = 0; i < sorted.Count; i++)
            {
                int current = Items.IndexOf(sorted[i]);
                if (current != i)
                    Items.Move(current, i);
            }
        }

    }
}
