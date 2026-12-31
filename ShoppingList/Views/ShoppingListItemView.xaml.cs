using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class ShoppingListItemView : ContentView
{
    public ShoppingListItemView()
    {
        InitializeComponent();
    }

    private void OnAmountTextChanged(object sender, TextChangedEventArgs e)
    {
        Entry entry = (Entry)sender;

        string text = e.NewTextValue ?? "";
        string digits = new string(text.Where(char.IsDigit).ToArray());

        if (digits.Length == 0)
        {
            digits = "0";
        }
        if (digits != text)
        {
            entry.Text = digits;
        }

    }
}