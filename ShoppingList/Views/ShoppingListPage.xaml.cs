using ShoppingList.ViewModels;


namespace ShoppingList.Views;

public partial class ShoppingListPage : ContentPage
{
    private ShoppingListViewModel _viewModel = new();
    public ShoppingListPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}