using System.Collections.ObjectModel;
using System.Text.Json;
using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class ShoppingListPage : ContentPage
{
    private AllShoppingListItems _allItems = new();
    public ShoppingListPage()
    {
        InitializeComponent();
        categoriesView.ItemsSource = _allItems.Categories;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_allItems.Categories.Count == 0)
            await _allItems.LoadAsync();
    }
    private async void OnAddCategoryClicked(object sender, EventArgs e)
    {
        await _allItems.AddCategoryAsync();
    }

    private async void OnDeleteRequested(object? sender, EventArgs e)
    {
        if (sender is ItemCategoryView { BindingContext: ItemCategory category })
        {
            await _allItems.RemoveCategoryAsync(category);
        }
    }

    private async void OnCategoryChanged(object sender, EventArgs e)
    {
        await _allItems.SaveAsync();
    }
}