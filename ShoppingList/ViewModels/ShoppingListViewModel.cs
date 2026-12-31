using System;
using System.Collections.Generic;
using System.Text;
using ShoppingList.Services;
using ShoppingList.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Collections.Specialized;
using System.ComponentModel;

namespace ShoppingList.ViewModels
{
    public class ShoppingListViewModel
    {
        private ShoppingListStorage _storage = new();
        private bool _isLoading;
        private bool _isLoaded;

        public ObservableCollection<ItemCategory> Categories { get; } = new();

        public ICommand AddCategoryCommand { get; }
        public ICommand DeleteCategoryCommand { get; }
        public ICommand ExpandCommand { get; }
        public ICommand AddItemCommand { get; }
        public ICommand DeleteItemCommand { get; }
        public ICommand IncreaseCommand { get; }
        public ICommand DecreaseCommand { get; }

        public ShoppingListViewModel()
        {
            Categories.CollectionChanged += OnCategoriesChanged;

            AddCategoryCommand = new Command(() =>
            {
                Categories.Add(new ItemCategory { Name = "Nowa kategoria" });
            });

            DeleteCategoryCommand = new Command<ItemCategory>(category =>
            {
                if (category != null)
                {
                    Categories.Remove(category);
                }
            });
            
            ExpandCommand = new Command<ItemCategory>(category =>
            {
                if (category != null)
                {
                    category.IsExpanded = !category.IsExpanded;
                }
            });

            AddItemCommand = new Command<ItemCategory>(category =>
            {
                if (category != null)
                {
                    category.AddItem(new ShoppingListItem());
                }
            });

            DeleteItemCommand = new Command<ShoppingListItem>(item =>
            {
                if (item != null)
                {
                    Categories.FirstOrDefault(c => c.Items.Contains(item))?.Items.Remove(item);
                }
            });

            IncreaseCommand = new Command<ShoppingListItem>(item =>
            {
                if (item != null)
                {
                    item.Amount++;
                }
            });

            DecreaseCommand = new Command<ShoppingListItem>(item =>
            {
                if (item != null && item.Amount > 0)
                {
                    item.Amount--;
                }
            });
        }
        public async Task LoadAsync()
        {
            if (_isLoaded) return;
            _isLoaded = true;

            bool seeded = false;
            _isLoading = true;

            try
            {
                var loaded = await _storage.LoadAsync();
                if (loaded is null || loaded.Count == 0)
                {
                    loaded = CreateDefaultCategories();
                    seeded = true;
                }
                foreach (var category in loaded)
                {
                    category.SortItems();
                    Categories.Add(category);
                }
            }
            finally
            {
                _isLoading = false;
            }
            if (seeded) RequestSave();
        }
        
        private static List<ItemCategory> CreateDefaultCategories()
        {
            string[] defaults = { "Warzywa i owoce", "Nabiał", "Mięso", "Pieczywo", "Chemia" };
            return defaults.Select(name => new ItemCategory { Name = name }).ToList();
        }

        private void OnCategoriesChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if(e.OldItems != null)
            {
                foreach (ItemCategory oldCategory in e.OldItems)
                {
                    Detach(oldCategory);
                }
            }
            if(e.NewItems != null)
            {
                foreach (ItemCategory newCategory in e.NewItems)
                {
                    Attach(newCategory);
                }
            }

            RequestSave();
        }
        private void Attach(ItemCategory category)
        {
            category.PropertyChanged += OnCategoryPropertyChanged;
            category.Items.CollectionChanged += OnItemsCollectionChanged;
            foreach (var item in category.Items)
            {
                item.PropertyChanged += OnItemPropertyChanged;
            }
        }
        private void Detach(ItemCategory category)
        {
            category.PropertyChanged -= OnCategoryPropertyChanged;
            category.Items.CollectionChanged -= OnItemsCollectionChanged;
            foreach (var item in category.Items)
            {
                item.PropertyChanged -= OnItemPropertyChanged;
            }
        }
        private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if(e.OldItems != null)
            {
                foreach (ShoppingListItem oldItem in e.OldItems)
                {
                    oldItem.PropertyChanged -= OnItemPropertyChanged;
                }
            }
            if(e.NewItems != null)
            {
                foreach (ShoppingListItem newItem in e.NewItems)
                {
                   newItem.PropertyChanged += OnItemPropertyChanged;
                }
            }
            RequestSave();
        }


        private void OnCategoryPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            RequestSave();
        }

        private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if(e.PropertyName == nameof(ShoppingListItem.Status) && sender is ShoppingListItem item)
            {
                Categories.FirstOrDefault(c => c.Items.Contains(item))?.SortItems();
            }

            RequestSave();
        }

        private void RequestSave()
        {
            if (!_isLoading) _storage.Save(Categories);
        }

    }
}
