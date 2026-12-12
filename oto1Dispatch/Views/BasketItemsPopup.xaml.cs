using CommunityToolkit.Maui.Views;
using MauiPersianToolkit;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using oto1.Models;
using oto1.Services;
using System.Collections.ObjectModel;

namespace oto1;

public partial class BasketItemsPopup : Popup
{

    public long ServiceId { get; set; }
    public CustomerServiceController myCustomerServiceController { get; set; }
    List<CustomerServiceGroupModel> myGroupServices = new List<CustomerServiceGroupModel>();
   
    public BasketItemsPopup(long serviceid)
    {
        InitializeComponent();

        this.ServiceId = serviceid;
        RefreshForm();
    }


    private async void RefreshForm()
    {
        activityIndicator.IsRunning = true;
        activityIndicator.IsVisible = true;


        this.myCustomerServiceController = new CustomerServiceController();

        List<CustomerServiceViewModel> myOrders = new List<CustomerServiceViewModel>();
        List<CustomerServiceGroupModel> myGroupServices = new List<CustomerServiceGroupModel>();
        List<CustomerServiceItemViewModel> myOrdersItems = new List<CustomerServiceItemViewModel>();

        myOrdersItems = await myCustomerServiceController.GetCustomerServiceItem(this.ServiceId);

        foreach (var item in myOrdersItems)
        {
            item.ThumbnailPhotoFile = "https://khordadnet.ir/mysites/oto1/assets/part/prt" + item.PartId.ToString() + ".png";
        }

        collectionviewBasket.ItemsSource = myOrdersItems;

        activityIndicator.IsRunning = false;
        activityIndicator.IsVisible = false;
    }

    private async void btnDelivery_Clicked(object sender, EventArgs e)
    {
        if (txtDeliveryCode.Text == null || txtDeliveryCode.Text == "")
        {
            await Shell.Current.DisplayAlert("تایید", "کد تحویل را وارد کن", "قبول");
            return;
        }

        var button = (Button)sender;
        // var servicesitems = (CustomerServiceGroupModel)button.BindingContext;

        var servicesitems = collectionviewBasket.ItemsSource;

        this.myCustomerServiceController = new CustomerServiceController();

        try
        {


            List<CustomerServiceViewModel> myOrders = new List<CustomerServiceViewModel>();
            myOrders = await myCustomerServiceController.GetCustomerService(this.ServiceId);
            CustomerServiceViewModel newcustomerServiceView = myOrders.FirstOrDefault();

            CustomerServiceModel newcustomerServiceModel = new CustomerServiceModel() { ServiceId = this.ServiceId, DeliveryCode = (string.IsNullOrEmpty(txtDeliveryCode.Text) ? null : txtDeliveryCode.Text), ServicesDesc = txtServicesDesc.Text, DiscountCode = newcustomerServiceView.DiscountCode, DiscountAmount = newcustomerServiceView.DiscountAmount, ServiceDateTime = DateTime.Now, ExtraAmount = newcustomerServiceView.ExtraAmount, ShippingAmount = newcustomerServiceView.ShippingAmount, TotalAmount = newcustomerServiceView.TotalAmount, ServiceStatus = (byte)GlobalClass.enumServiceStatus.servicestatus_Done, PostmanId = newcustomerServiceView.PostmanId, };

            bool res = await myCustomerServiceController.UpdateCustomerService(newcustomerServiceModel);
            await Shell.Current.DisplayAlert("تایید", "سفارش توسط مشتری تحویل و پذیرفته شد", "قبول");

        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("خطا", ex.Message, "قبول");
            return;
        }

        await Task.Delay(1000);

        ((AppShell)App.Current.MainPage).UpdateBasket();

        //await Navigation.PopAsync();
        btnCancel_Clicked(this, null);
    }
    //private async void btnUpdateServiceItem_Clicked(object sender, EventArgs e)
    //{
    //    var button = (Button)sender;
    //    var item = (CustomerServiceItemViewModel)button.BindingContext;
    //    long id = item.ServiceItemId;
    //    int qty = item.Quantity;
    //    try
    //    {
    //        bool res = await myCustomerServiceController.UpdateCustomerServiceItemQuantity(id, qty);
    //        await DisplayAlert("تایید", "بروزرسانی شد", "قبول");
    //    }
    //    catch
    //    {

    //    }
    //}

    private async void btnReject_Clicked(object sender, EventArgs e)
    {

        bool answer = await Shell.Current.DisplayAlert("هشدار", "سفارش برگشت خورد؟", "بله", "خیر");


        if (answer)
        {
            if (txtServicesDesc.Text == null || txtServicesDesc.Text == "")
            {
                await Shell.Current.DisplayAlert("تایید", "علت برگشت را وارد کن", "قبول");
                return;
            }
            try
            {
                List<CustomerServiceViewModel> myOrders = new List<CustomerServiceViewModel>();
                myOrders = await myCustomerServiceController.GetCustomerService(this.ServiceId);
                CustomerServiceViewModel newcustomerServiceView = myOrders.FirstOrDefault();

                CustomerServiceModel newcustomerServiceModel = new CustomerServiceModel() { ServiceId = this.ServiceId, ServicesDesc = txtServicesDesc.Text, DiscountCode = newcustomerServiceView.DiscountCode, DiscountAmount = newcustomerServiceView.DiscountAmount, ServiceDateTime = DateTime.Now, ExtraAmount = newcustomerServiceView.ExtraAmount, ShippingAmount = newcustomerServiceView.ShippingAmount, TotalAmount = newcustomerServiceView.TotalAmount, ServiceStatus = (byte)GlobalClass.enumServiceStatus.servicestatus_Reject, PostmanId = newcustomerServiceView.PostmanId };

                bool res = await myCustomerServiceController.UpdateCustomerService(newcustomerServiceModel);
                //await myCustomerServiceController.UpdateCustomerServiceStatus(this.ServiceId, (byte)GlobalClass.enumServiceStatus.servicestatus_Refusal);

                await Shell.Current.DisplayAlert("تایید", "سفارش توسط مشتری پذیرفته نشد", "قبول");
                // await Navigation.PopAsync();
                btnCancel_Clicked(this, null);
            }
            catch
            {

            }
        }

        await Task.Delay(1000);

        ((AppShell)App.Current.MainPage).UpdateBasket();

    }

    private void chkHasQuantity_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        //string s=e.Value.ToString();

    }
    private void TapNavigateBack_Tapped(object sender, TappedEventArgs e)
    {
       // Navigation.PopAsync();
        btnCancel_Clicked(this, null);
    }
    private async void btnCancel_Clicked(object sender, EventArgs e) => await CloseAsync();

}