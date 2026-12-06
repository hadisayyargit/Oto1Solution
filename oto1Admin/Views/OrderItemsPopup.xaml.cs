using CommunityToolkit.Maui.Views;
using MauiPersianToolkit;
using Microsoft.Maui.Controls;
using oto1.Models;
using oto1.Services;
using System.Collections.ObjectModel;

namespace oto1;

public partial class OrderItemsPopup : Popup
{


    public long ServiceId { get; set; }
    public CustomerServiceController myCustomerServiceController { get; set; }
    List<CustomerServiceGroupModel> myGroupServices = new List<CustomerServiceGroupModel>();
    ServiceController MyServiceController = new ServiceController();

    public List<PersonModel> allcouriers { get; set; } = new List<PersonModel>();

    private PersonModel _courier;

    // لیست جدید برای نمایش در CollectionView
    public ObservableCollection<PersonModel> FilteredCouriers { get; set; } = new ObservableCollection<PersonModel>();

    public OrderItemsPopup(long serviceid)
    {
        InitializeComponent();

        this.ServiceId = serviceid;
        RefreshForm();
    }

    private async void RefreshForm()
    {
        //activityIndicator.IsRunning = true;
        //activityIndicator.IsVisible = true;

        ServiceController MyServiceController = new ServiceController();

        this.myCustomerServiceController = new CustomerServiceController();

        List<CustomerServiceViewModel> myOrders = new List<CustomerServiceViewModel>();
        List<CustomerServiceGroupModel> myGroupServices = new List<CustomerServiceGroupModel>();

        int vendorid = GlobalClass.m_VendorId;

        List<CustomerServiceItemViewModel> myOrdersItems = new List<CustomerServiceItemViewModel>();
        myOrdersItems = await myCustomerServiceController.GetCustomerServiceItem(this.ServiceId);
       

        foreach (var item in myOrdersItems)
        {
            item.ThumbnailPhotoFile = "https://khordadnet.ir/mysites/oto1/assets/part/prt" + item.PartId.ToString() + ".png";
        }

        Task.Delay(2000);

        collectionviewOrder.ItemsSource = myOrdersItems;

        Task.Delay(1000);

        activityIndicator.IsRunning = false;
        activityIndicator.IsVisible = false;
    }


    private void TapNavigateBack_Tapped(object sender, TappedEventArgs e)
    {
        btnCancel_Clicked(this, null);
    }

    private async void btnCancel_Clicked(object sender, EventArgs e) => await CloseAsync();

}