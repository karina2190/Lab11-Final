using karina_serbanicaLab7.Models;
   
   namespace karina_serbanicaLab7;
   
   public partial class ShopEntryPage : ContentPage
   {
       public ShopEntryPage()
       {
           InitializeComponent();
       }
   
       protected override async void OnAppearing()
       {
           base.OnAppearing();
           // Incarcam magazinele de pe server cand apare pagina
           listView.ItemsSource = await App.Database.GetShopsAsync();
       }
   
       async void OnShopAddedClicked(object sender, EventArgs e)
       {
           // Mergem la pagina de editare cu un magazin nou (gol)
           await Navigation.PushAsync(new ShopPage
           {
               BindingContext = new Shop()
           });
       }
   
       async void OnListViewItemSelected(object sender, SelectedItemChangedEventArgs e)
       {
           if (e.SelectedItem != null)
           {
               // Mergem la pagina de editare cu magazinul selectat
               await Navigation.PushAsync(new ShopPage
               {
                   BindingContext = e.SelectedItem as Shop
               });
           }
       }
   }