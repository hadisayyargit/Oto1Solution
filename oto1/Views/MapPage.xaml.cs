using Microsoft.Maui.Maps;
using Microsoft.Maui.Controls.Maps;
using oto1.Services;
using Microsoft.Maui.Controls.PlatformConfiguration;
using System.Diagnostics;
using oto1.Models;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui.Devices.Sensors;

namespace oto1;

public partial class MapPage : ContentPage
{
    public ServiceController MyServiceController { get; set; }

    List<LocationAddressModel> myLocationList = new List<LocationAddressModel>();
    List<CityModel> filteredcities = new List<CityModel>();
    public long? LocationAddressId { get; set; }

    public MapPage()
    {
        InitializeComponent();
        this.MyServiceController = new ServiceController();

        InitmyMap();

    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        string currentPath = Shell.Current.CurrentState.Location.ToString();

        if (currentPath.ToLower().Contains("myprofile"))
        {
            btnNextStep.IsVisible = false;
        }
        FillLocationCollection();
        await LoadProvinces();
    }

    private void ImageButtonRefreshMap_Clicked(object sender, EventArgs e)
    {
        ///Move To Location
        goToMap(35.6891975, 51.3889736);


        /*

        /// Zoom
        double zoomLevel =2.0;
        double latlongDegrees = 360 / (Math.Pow(2, zoomLevel));
        if (mymap.VisibleRegion != null)
        {
            mymap.MoveToRegion(new MapSpan(mymap.VisibleRegion.Center, latlongDegrees, latlongDegrees));
        }
        */



        /*
         map.PinDragStart += (_, e) => labelDragStatus.Text = $"DragStart - {PrintPin(e.Pin)}";
map.PinDragging += (_, e) => labelDragStatus.Text = $"Dragging - {PrintPin(e.Pin)}";
map.PinDragEnd += (_, e) => labelDragStatus.Text = $"DragEnd - {PrintPin(e.Pin)}";
         
         */


        // Content = stack1;
    }

    void goToMap(double Latitude, double Longitude)
    {
        Location location = new Location(Latitude, Longitude);
        MapSpan mapSpan = new MapSpan(location, 0.01, 0.01);
        mymap.MoveToRegion(mapSpan);
    }


    private async void InitmyMap()
    {
#if ANDROID || IOS
        await Platform.WaitForActivityAsync();
#endif

        mymap.IsShowingUser = true;
        mymap.MapType = MapType.Street;

        GlobalClass.m_MapSelected = false;

        if (NetClass.CheckNetConnection() == false)
        {
            await DisplayAlert("پیام", "internet connection fail", "ok");
        }


        ///رفتن به موقعیت GPS
        var geoLocationRequest = new GeolocationRequest(GeolocationAccuracy.High, TimeSpan.FromSeconds(10));
        try
        {
            var location = await Geolocation.GetLocationAsync(geoLocationRequest);
            mymap.MoveToRegion(MapSpan.FromCenterAndRadius(location, Distance.FromKilometers(10)));

        }
        catch (Exception ex)
        {
            ///رفتن به موقعیت انتخابی
            Location location1 = new Location(35.6891975, 51.3889736);
            goToMap(location1.Latitude, location1.Longitude);

        }

        try
        {
            GeolocationRequest request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(2));
            var _gpsCheckCts = new CancellationTokenSource();
            Location location2 = await Geolocation.Default.GetLocationAsync(request, _gpsCheckCts.Token);
        }
        catch (FeatureNotEnabledException)
        {

            var toast = Toast.Make("GPS خاموشه", CommunityToolkit.Maui.Core.ToastDuration.Long, 12);
            await toast.Show();
        }


        FillLocationCollection();
    }

    private async void MapClicked(object sender, MapClickedEventArgs e)
    {

        //if(mymap.IsZoomEnabled=2)
        //DisplayAlert("پیام", e.Location.Latitude.ToString(), "ok");
        Pin pin = new Pin
        {
            Label = "label",
            Address = "The city with a boardwalk",
            Type = PinType.Place,
            Location = new Location(e.Location.Latitude, e.Location.Longitude)

        };


        mymap.Pins.Clear();
        mymap.Pins.Add(pin);


        GlobalClass.m_Latitude = Convert.ToDecimal(e.Location.Latitude);
        GlobalClass.m_Longitude = Convert.ToDecimal(e.Location.Longitude);
        txtPName.Text = "";

        CityModel result = await GetCityFromLocation(GlobalClass.m_Latitude.Value, GlobalClass.m_Longitude.Value);
        collectionviewLocations.SelectedItem = null;
    }

    private async void btnAddLocation_Clicked(object sender, EventArgs e)
    {
        if (NetClass.CheckNetConnection() == false)
        {
            await DisplayAlert("پیام", "Internet Connection Fail", "ok");
        }

        if (txtPName.Text == null || txtPName.Text == "")
        {
            await DisplayAlert("خطا", "عنوان نشانی را وارد کن", "ok");
            return;
        }

        if (pickerCity.SelectedItem == null)
        {
            await DisplayAlert("خطا", "شهر را انتخاب کن", "ok");
            return;
        }

        int cityid = ((CityModel)pickerCity.ItemsSource[pickerCity.SelectedIndex]).CityId;

        LocationAddressModel loc1 = new LocationAddressModel();
        LocationAddressModel newLoc = new LocationAddressModel();

        try
        {

            loc1.PName = txtPName.Text;
            loc1.CustomerId = GlobalClass.m_CustomerId;
            loc1.Latitude = GlobalClass.m_Latitude;
            loc1.Longitude = GlobalClass.m_Longitude;
            loc1.Address = txtAddress.Text;
            loc1.CityId = cityid;

            newLoc = await this.MyServiceController.AddLocationAddress(loc1);

            if (newLoc != null)
            {
                await DisplayAlert("پیام", "نشانی ذخیره شد", "ok");
                //await DisplayAlert("", newLoc.Id.ToString(), "ok");

                FillLocationCollection();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("", ex.Message, "ok");
        }

    }


    private async void FillLocationCollection()
    {

        if (NetClass.CheckNetConnection() == false)
        {
            await DisplayAlert("پیام", "Internet Connection Fail", "ok");
        }
        else
        {
            myLocationList = await MyServiceController.GetAllLocationAddressess(GlobalClass.m_CustomerId, -1, -1);
            collectionviewLocations.ItemsSource = myLocationList;
        }


        if (GlobalClass.m_MapSelected)
        {

            // txtLongitude.Text = GlobalClass.Longitude.ToString();
            //  txtLatitude.Text = GlobalClass.Latitude.ToString();
        }
    }




    private async void SwipeItem_Clicked(object sender, EventArgs e)
    {
        SwipeItem item1 = (SwipeItem)sender;


        var Loc1 = (LocationAddressModel)item1.BindingContext;


        try
        {
            bool res = await this.MyServiceController.DeleteLocationAddress(Loc1.LocationAddressId);
            if (res)
            {
                await DisplayAlert("", "نشانی پاک شد", "ok");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("", ex.Message, "ok");
        }

        FillLocationCollection();
    }

    private async void collectionviewLocations_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        LocationAddressModel loc = (LocationAddressModel)e.CurrentSelection.FirstOrDefault();
        if (loc == null) return;

        if (loc.CityId != null)
        {
            // ۱. دریافت استان از سرویس
            ProvinceModel myprovince = await MyServiceController.GetProvinceOfCity(loc.CityId.Value);

            //pickerProvince.SelectedIndex = 4;

            if (myprovince != null)
            {
                int provinceIndex = GlobalClass.m_AllProvinces.FindIndex(p => p.ProvinceId == myprovince.ProvinceId);

                if (provinceIndex != -1)
                {
                    pickerProvince.SelectedIndex = provinceIndex;

                    var cities = await MyServiceController.GetCitiesOfProvince(myprovince.ProvinceId);
                    pickerCity.ItemsSource = cities;

                    CityModel city = cities.FirstOrDefault(c => c.CityId == loc.CityId.Value);
                    if (city != null)
                    {
                        pickerCity.SelectedItem = city;
                    }
                }
            }

        }

        this.LocationAddressId = loc.LocationAddressId;
        txtPName.Text = loc.PName;
        txtAddress.Text = loc.Address;
        GlobalClass.m_Latitude = loc.Latitude;
        GlobalClass.m_Longitude = loc.Longitude;

        double latitude1 = Convert.ToDouble(GlobalClass.m_Latitude);
        double longitude1 = Convert.ToDouble(GlobalClass.m_Longitude);

        Pin pin = new Pin
        {
            Label = "label",
            Address = "The city with a boardwalk",
            Type = PinType.Place,
            Location = new Location(latitude1, longitude1)
        };

        mymap.Pins.Clear();
        mymap.Pins.Add(pin);
        goToMap(latitude1, longitude1);

        GetCityFromLocation(GlobalClass.m_Latitude.Value, GlobalClass.m_Longitude.Value);
    }



    private void btnNextStep_Clicked(object sender, EventArgs e)
    {
        GlobalClass.m_Address = txtAddress.Text;

        //var m2 = Shell.Current.CurrentItem.CurrentItem.CurrentItem.Route;
        //Shell.Current.GoToAsync("//Lubricant");


        if (GlobalClass.m_UserId == "" || GlobalClass.m_UserId == null)
        {
            DisplayAlert("هشدار", "به عنوان کاربر معتبر وارد برنامه نشده‌ای", "ok");
            return;
        }


        if (GlobalClass.m_CustomerServiceItemView == null)
        {
            DisplayAlert("هشدار", "نوع خدمت را انتخاب نکرده‌ای", "ok");
            return;

        }

        if (GlobalClass.m_CityId == null || GlobalClass.m_CityId == 0)
        {
            DisplayAlert("هشدار", "شهر نامشخص است", "ok");
            return;
        }

        switch (GlobalClass.m_CustomerServiceItemView.ServiceType)
        {
            case (byte)GlobalClass.enumServiceType.servicetype_Part:
                Navigation.PushAsync(new GetPart());
                break;
            default:
                DisplayAlert("آگاهی", "این خدمت هنوز ارائه نشده است", "ok");
                break;
        }


    }

    private async void SearchBar_SearchButtonPressed(object sender, EventArgs e)
    {
        var searchBar = (SearchBar)sender;
        string query = searchBar.Text;

        if (string.IsNullOrWhiteSpace(query))
            return;

        try
        {
            // ۱. تلاش برای پیدا کردن مختصات از روی متن (Geocoding)
            var locations = await Geocoding.GetLocationsAsync(query);
            // mylocation = await Geolocation.Default.GetLastKnownLocationAsync();

            var foundLocation = locations?.FirstOrDefault();

            if (foundLocation != null)
            {
                // ۲. نمایش یک پیام کوچک یا فقط حرکت به سمت مقصد (اختیاری)
                // در اینجا مستقیم به نقشه می‌رویم

                // ۳. حرکت به سمت مختصات پیدا شده
                goToMap(foundLocation.Latitude, foundLocation.Longitude);

                // ۴. اضافه کردن یک Pin برای مشخص شدن محل دقیق روی نقشه
                // ابتدا پین‌های قبلی را پاک می‌کنیم تا نقشه شلوغ نشود
                mymap.Pins.Clear();

                Pin searchPin = new Pin
                {
                    Label = "محل جستجو شده",
                    Address = query,
                    Type = PinType.Place,
                    Location = foundLocation
                };

                mymap.Pins.Add(searchPin);

                // پاک کردن متن جستجو برای جستجوی بعدی
                searchBar.Text = string.Empty;
            }
            else
            {
                // اگر هیچ مکانی پیدا نشد
                await DisplayAlert("خطا", "مکان مورد نظر پیدا نشد. لطف‌تر نام یا آدرس را وارد کنید.", "باشه");
            }
        }
        catch (Exception ex)
        {
            // مدیریت خطاهای احتمالی مثل نبود اینترنت یا خطای سرویس نقشه‌
            await DisplayAlert("خطای سیستم", "خطایی در جستجو رخ داد. لطفا اتصال اینترنت خود را بررسی کنید.", "باشه");
            // برای دیباگ خودتان می‌توانید در کنسول هم چاپ کنید:
            System.Diagnostics.Debug.WriteLine($"Search Error: {ex.Message}");
        }
    }


    private async void btnBeforeStep_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();

    }

    private async Task LoadProvinces()
    {
        GlobalClass.m_AllProvinces = await MyServiceController.GetAllProvince();
        GlobalClass.m_AllCities = await MyServiceController.GetAllCity();
        pickerProvince.ItemsSource = GlobalClass.m_AllProvinces;
        pickerCity.ItemsSource = new List<CityModel>(); // در ابتدا خالی باشد
    }

    private async Task<CityModel> GetCityFromLocation(decimal Latitude, decimal Longitude)
    {
        CityModel mycity= new CityModel();
 

        try
        {
            mycity = await MyServiceController.GetCityFromLocation(Latitude, Longitude);

            int provinceIndex = GlobalClass.m_AllProvinces.FindIndex(p => p.ProvinceId == mycity.ProvinceId);
            pickerProvince.SelectedIndex = provinceIndex;
            Task.Delay(300);


                pickerCity.SelectedItem = mycity;

        }
        catch
        {

        }

        return mycity;
        /* 
        try
        {
            var placemarks = await Microsoft.Maui.Devices.Sensors.Geocoding
                .Default.GetPlacemarksAsync(location);

            var placemark = placemarks?.FirstOrDefault();

            if (placemark == null)
                return "مکان یافت نشد";

            string city = placemark.Locality ?? "";
            string province = placemark.AdminArea ?? "";

            if (string.IsNullOrWhiteSpace(city) &&
                string.IsNullOrWhiteSpace(province))
                return "مکان نامشخص";

            return string.IsNullOrWhiteSpace(city)
                ? province
                : string.IsNullOrWhiteSpace(province)
                    ? city
                    : $"{city}، {province}";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Reverse geocoding error: {ex}");
            return "خطا در تشخیص مکان";
        }

        */
    }
    private async void pickerProvince_SelectedIndexChanged(object sender, EventArgs e)
    {
        var selectedProvince = pickerProvince.SelectedItem as ProvinceModel;

        filteredcities = await MyServiceController.GetCitiesOfProvince(selectedProvince.ProvinceId);
        pickerCity.ItemsSource = filteredcities;
        pickerCity.SelectedIndex = -1; // ریست کردن شهر
        txtAddress.Text = "";
        txtPName.Text = "";
    }

    private void pickerCity_SelectedIndexChanged(object sender, EventArgs e)
    {
        
        // اینجا می‌توانید بر اساس شهر انتخاب شده، نقشه را به آن نقطه ببرید یا فیلتر کنید
        var selectedCity = pickerCity.SelectedItem as CityModel;
        if (selectedCity != null)
        {
            GlobalClass.m_CityId = selectedCity.CityId;

        }
    }
}