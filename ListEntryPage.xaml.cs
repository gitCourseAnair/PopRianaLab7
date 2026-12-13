using PopRianaLab7.Data;
using PopRianaLab7.Models;

namespace PopRianaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Se execută de fiecare dată când pagina devine vizibilă,
    // deci și la revenirea din pagina ListPage.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadListsAsync(searchBar.Text);
    }

    // Dacă textul este gol, afișează toate listele;
    // altfel afișează doar listele a căror descriere conține textul.
    async Task LoadListsAsync(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            collectionView.ItemsSource = await database.GetShopListsAsync();
        else
            collectionView.ItemsSource = await database.SearchShopListsAsync(text);
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadListsAsync(e.NewTextValue);
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        // deselectăm elementul, ca aceeași listă să poată fi aleasă din nou
        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}
