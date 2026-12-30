using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class ShoppingListItemView : ContentView
{
    public event EventHandler? DeleteRequested;
    public event EventHandler? ItemEdited;
    public ShoppingListItemView()
    {
        InitializeComponent();
    }

    private void OnFieldEdited(object? sender, EventArgs e)
    {
        ItemEdited?.Invoke(this, EventArgs.Empty);
    }

    private void OnDecreaseClicked(object sender, EventArgs e)
    {
        if (BindingContext is ShoppingListItem item && item.Amount > 0)
        {
            item.Amount--;
            ItemEdited?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnIncreaseClicked(object sender, EventArgs e)
    {
        if (BindingContext is ShoppingListItem item)
        {
            item.Amount++;
            ItemEdited?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnAmountTextChanged(object sender, TextChangedEventArgs e)
    {
        Entry entry = (Entry)sender;

        string text = e.NewTextValue ?? "";
        string digits = new string(text.Where(char.IsDigit).ToArray());

        if (digits != text)
        {
            entry.Text = digits;
        }
        if (digits.Length == 0 && BindingContext is ShoppingListItem item)
        {
            item.Amount = 0;
        }

    }
    private void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        DeleteRequested?.Invoke(this, EventArgs.Empty);
    }
}