using System.Text.Json;
using ShoppingList.Models;

namespace ShoppingList.Services
{
    public class ShoppingListStorage
    {
        private readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "shoppinglistcategories.json");
        public async Task<List<ItemCategory>?> LoadAsync()
        {
            if (!File.Exists(_filePath))
                return null;

            try
            {
                string json = await File.ReadAllTextAsync(_filePath);
                return JsonSerializer.Deserialize<List<ItemCategory>>(json);

            }
            catch (JsonException)
            {
                return null;
            }

        }
        public void Save(IEnumerable<ItemCategory> categories)
        {
            string json = JsonSerializer.Serialize(categories);
            File.WriteAllTextAsync(_filePath, json);
        }
    }
}
