using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class ItemCategoryView : ContentView
{
	public event EventHandler? CategoryChanged;
	public event EventHandler? CategoryDelete;
	public ItemCategoryView()
	{
		InitializeComponent();
	}
	private ItemCategory? Category => BindingContext as ItemCategory;

    private void OnAddItemClicked(object sender, EventArgs e)
    {
        Category?.AddItem(new ShoppingListItem());
        CategoryChanged?.Invoke(this, EventArgs.Empty);
    }
    
    private void OnDeleteCategoryClicked(object sender, EventArgs e)
    {
        CategoryDelete?.Invoke(this, EventArgs.Empty);
    }

    private void OnItemEdited(object sender, EventArgs e)
    {
        Category?.SortItems();
        CategoryChanged?.Invoke(this, EventArgs.Empty);
    }
    private void OnItemDeleteRequested(object? sender, EventArgs e)
    {
        if (sender is ShoppingListItemView { BindingContext: ShoppingListItem item })
        {
            Category?.Items.Remove(item);
            CategoryChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnNameEdited(object sender, EventArgs e)
    {
        CategoryChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnExpand(object sender, EventArgs e)
    {
        if (Category is { } category)
        {
            category.IsExpanded = !category.IsExpanded;
        }
    }
}