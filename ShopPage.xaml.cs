using karina_serbanicaLab7.Models;
   
   namespace karina_serbanicaLab7;
   
   public partial class ShopPage : ContentPage
   {
       public ShopPage()
       {
           InitializeComponent();
       }
   
       async void OnSaveButtonClicked(object sender, EventArgs e)
       {
           var shop = (Shop)BindingContext;
           
           // Trimitem magazinul la server pentru salvare
           // Nota: isNewItem va fi true daca ID-ul este 0
           await App.Database.SaveShopAsync(shop, shop.ID == 0);
           
           // Ne intoarcem la lista
           await Navigation.PopAsync();
       }
   
       async void OnDeleteButtonClicked(object sender, EventArgs e)
       {
           var shop = (Shop)BindingContext;
           
           // Trimitem cererea de stergere la server
           await App.Database.DeleteShopAsync(shop);
           
           // Ne intoarcem la lista
           await Navigation.PopAsync();
       }
   
       async void OnShowMapButtonClicked(object sender, EventArgs e)
       {
           var shop = (Shop)BindingContext;
           var address = shop.Adress;
           var locations = await Geocoding.GetLocationsAsync(address);
   
           var options = new MapLaunchOptions
           {
               Name = "My favorite Shop"
           };
           var location = locations?.FirstOrDefault();
           // var myLocation = await Geolocation.GetLocationAsync(); 
           
           if (location != null)
           {
               await Map.OpenAsync(location, options);
           }
       }
   }