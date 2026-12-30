using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace ShoppingList.Models
{
    public class AllShoppingListItems
    {
        private readonly string _filePath =
            Path.Combine(FileSystem.AppDataDirectory, "shoppinglistcategories.json");


        private readonly SemaphoreSlim _saveLock = new(1, 1);

        public ObservableCollection<ItemCategory> Categories { get; } = new();

        public async Task LoadAsync()
        {
            Categories.Clear();

            if (!File.Exists(_filePath))
            {
                ShowDefaultCategories();
                await SaveAsync();
                return;
            }
                

            try
            {
                string json = await File.ReadAllTextAsync(_filePath);
                var categories = JsonSerializer.Deserialize<List<ItemCategory>>(json);

                if (categories is null)
                    return;

                foreach (var category in categories)
                {
                    category.SortItems();
                    Categories.Add(category);
                }
                if(Categories.Count == 0)
                {
                    ShowDefaultCategories();
                }
            }
            catch (JsonException)
            {
                ShowDefaultCategories();
            }
            
        }

        private void ShowDefaultCategories()
        {
            string[] defaults = { "Warzywa i owoce", "Nabiał", "Mięso i ryby", "Pieczywo", "Elektronika", "Chemia" };

            foreach (var name in defaults)
                Categories.Add(new ItemCategory { Name = name });
        }

        public async Task SaveAsync()
        {
            await _saveLock.WaitAsync();
            try
            {
                string json = JsonSerializer.Serialize(Categories);
                await File.WriteAllTextAsync(_filePath, json);
            }
            finally
            {
                _saveLock.Release();
            }
        }

        public async Task AddCategoryAsync()
        {
            Categories.Add(new ItemCategory());
            await SaveAsync();
        }

        public async Task RemoveCategoryAsync(ItemCategory category)
        {
            Categories.Remove(category);
            await SaveAsync();
        }
        
    }
}