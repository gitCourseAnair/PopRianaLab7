using PopRianaLab7.Data;
using PopRianaLab7.Models;

namespace PopRianaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        await LoadListsAsync();
    }

    // text gol → toate listele; altfel → cautarea pe server
    async Task LoadListsAsync()
    {
        try
        {
            string text = searchBar.Text?.Trim() ?? string.Empty;

            collectionView.ItemsSource = string.IsNullOrEmpty(text)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }

    // tragere in jos → reincarcam listele de pe server
    async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadListsAsync();
        refreshView.IsRefreshing = false;
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadListsAsync();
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

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}


