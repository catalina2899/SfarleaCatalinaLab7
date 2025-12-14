using Microsoft.Maui.Devices.Sensors;
using Plugin.LocalNotification;
using SfarleaCatalinaLab7.Models;

namespace SfarleaCatalinaLab7;

public partial class ShopPage : ContentPage
{
	public ShopPage()
	{
        InitializeComponent();
	}

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }

    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;
        var locations = await Geocoding.GetLocationsAsync(address);

        var options = new MapLaunchOptions{ Name = "Magazinul meu preferat" };
        var shoplocation = locations?.FirstOrDefault();
        /* var shoplocation= new Location(46.7492379, 23.5745597);//pentru
        Windows Machine */
        var myLocation = await Geolocation.GetLocationAsync();
        /* var myLocation = new Location(46.7731796289, 23.6213886738);
       //pentru Windows Machine */
        var distance = myLocation.CalculateDistance(shoplocation,
       DistanceUnits.Kilometers);
        if (distance < 5)
        {
            var request = new NotificationRequest
            {
                Title = "Ai de facut cumparaturi in apropiere!",
                Description = address,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Now.AddSeconds(1)
                }
            };
            LocalNotificationCenter.Current.Show(request);
        }
        await Map.OpenAsync(shoplocation, options);
    }

    async void OnDeleteShopButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        if (shop == null || shop.ID == 0)
        {
            await DisplayAlert("Eroare",
                               "Magazinul nu a fost salvat inca.",
                               "OK");
            return;
        }

        bool confirmare = await DisplayAlert(
            "Stergere magazin",
            $"Sigur doresti sa stergi magazinul „{shop.ShopName}”?",
            "Da",
            "Nu");

        if (!confirmare)
            return;

        await App.Database.DeleteShopAsync(shop);
        await Navigation.PopAsync();
    }


}