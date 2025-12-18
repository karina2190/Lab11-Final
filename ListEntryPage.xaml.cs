using karina_serbanicaLab7.Models;

namespace karina_serbanicaLab7;

public partial class ListEntryPage : ContentPage
{
    public ListEntryPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Incarcam datele de pe server
        listView.ItemsSource = await App.Database.GetShopListsAsync();
    }

    // Aceasta este functia pe care o cauta butonul de sus
    async void OnShopAddedClicked(object sender, EventArgs e)
    {
        // Navigarea catre pagina de adaugare (momentan dezactivata ca sa nu dea erori)
        await Navigation.PushAsync(new ListPage
        {
            BindingContext = new ShopList()
        });
    }

    // Aceasta este functia pe care o cauta lista
    async void OnListViewItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem != null)
        {
            await Navigation.PushAsync(new ListPage
            {
                BindingContext = e.SelectedItem as ShopList
            });
        }
    }
}