using karina_serbanicaLab7.Models;
using Plugin.LocalNotification;

namespace karina_serbanicaLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    // Salvarea magazinului
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    // Stergerea magazinului (Sarcina suplimentara)
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.DeleteShopAsync(shop);
        await Navigation.PopAsync();
    }

    // Butonul Show on Map + Notificare
    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        try
        {
            var shop = (Shop)BindingContext;
            var address = shop.Adress;

            if (string.IsNullOrEmpty(address))
            {
                await DisplayAlert("Eroare", "Nu ai introdus o adresa!", "OK");
                return;
            }

            var locations = await Geocoding.GetLocationsAsync(address);
            var location = locations?.FirstOrDefault();

            if (location == null)
            {
                await DisplayAlert("Eroare", "Nu am putut gasi locatia.", "OK");
                return;
            }

            var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };

            // --- Logica pentru Notificare ---
            try
            {
                var myLocation = await Geolocation.GetLastKnownLocationAsync();
                if (myLocation == null)
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(5));
                    myLocation = await Geolocation.GetLocationAsync(request);
                }

                if (myLocation != null)
                {
                    var distance = myLocation.CalculateDistance(location, DistanceUnits.Kilometers);

                    // Am lasat limita la 50km ca sa fii sigura ca se activeaza in demo
                    if (distance < 50)
                    {
                        var notifRequest = new NotificationRequest
                        {
                            NotificationId = 100,
                            Title = "Ai de facut cumparaturi!",
                            Description = address,
                            Schedule = new NotificationRequestSchedule { NotifyTime = DateTime.Now.AddSeconds(1) }
                        };
                        await LocalNotificationCenter.Current.Show(notifRequest);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Eroare la locatie: " + ex.Message);
            }

            await Map.OpenAsync(location, options);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", "Nu s-a putut deschide harta: " + ex.Message, "OK");
        }
    }
}