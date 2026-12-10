namespace oto1;

using oto1.Models;
using oto1.Services;
using Microsoft.Maui.Controls;
using System.Diagnostics;

public partial class Requests : ContentPage
{
    // فیلدها و لیست‌ها (همان‌هایی که خودت تعریف کردی)
    public ServiceController MyServiceController { get; set; }
    public CustomerServiceController myCustomerServiceController { get; set; }
    List<CustomerServiceItemViewModel> mySaleServices = new List<CustomerServiceItemViewModel>();
    List<CustomerServiceItemViewModel> myLocationServices = new List<CustomerServiceItemViewModel>();
    List<CustomerServiceItemViewModel> mySiteServices = new List<CustomerServiceItemViewModel>();
    List<CustomerServiceItemViewModel> myTowingServices = new List<CustomerServiceItemViewModel>();

    public Requests()
    {
        InitializeComponent();

        // ۱. مقداردهی لیست‌ها (دقیقاً طبق کدهای خودت)
        InitializeData();

        // ۲. مقداردهی اولیه لیست (بسیار مهم)
        listviewServiceItemType.ItemsSource = mySaleServices;
    }

    private void InitializeData()
    {
        // کدهای Add کردن آیتم‌ها را اینجا قرار بده (همان کدهایی که فرستادی)
        // برای خلاصه شدن، من اینجا تکرار نمی‌کنم، اما حتماً در کد خودت باشند.
        mySaleServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "خرید روغن موتور", ThumbnailPhotoFile = "oil3.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_Part, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_LubricantSale, tmp_Flag = "lubricant", tmp_OpacityControl = "1", tmp_IsActiveControl = true });
        // ... بقیه add ها ...
        mySaleServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "خرید باتری", ThumbnailPhotoFile = "carbattery2.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_Part, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_BatterySale, tmp_Flag = "battery", tmp_OpacityControl = "1", tmp_IsActiveControl = true });
        mySaleServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "خرید لاستیک", ThumbnailPhotoFile = "tire13.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_Part, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_tiresale, tmp_Flag = "tire", tmp_OpacityControl = "1", tmp_IsActiveControl = true });
        mySaleServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "خرید قطعه و لوازم یدکی", ThumbnailPhotoFile = "sparkplug.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_Part, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_PartSale, tmp_Flag = "part", tmp_OpacityControl = "1", tmp_IsActiveControl = true });

        myLocationServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "پنچرگیری", ThumbnailPhotoFile = "tirepuncture2.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnLocationService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_tirepuncture, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        myLocationServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "قفل و درب خودرو", ThumbnailPhotoFile = "car_door_lock.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnLocationService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_lock, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        myLocationServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "برق خودرو", ThumbnailPhotoFile = "carbattery2.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnLocationService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_carwire, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        myLocationServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "تعویض تسمه تایم", ThumbnailPhotoFile = "timingbelt2.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnLocationService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_timingbelt, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        myLocationServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "سوخت رسانی", ThumbnailPhotoFile = "fuel1.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnLocationService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_Fuel, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        myLocationServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "امداد در محل فوری", ThumbnailPhotoFile = "cartroubleshooting.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnLocationService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_customerplaceservice, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });

        mySiteServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "تعویض روغن", ThumbnailPhotoFile = "oil1.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnSiteService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_LubricantService, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        mySiteServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "شیشه خودرو", ThumbnailPhotoFile = "window2.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnSiteService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_carwindow, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        mySiteServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "پنچرگیری", ThumbnailPhotoFile = "tirepuncture1.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnSiteService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_tirepuncture, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        mySiteServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "تعویض تسمه تایم", ThumbnailPhotoFile = "timingbelt2.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnSiteService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_timingbelt, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        mySiteServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "شستشوی خودرو", ThumbnailPhotoFile = "carwash1.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnSiteService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_carwash, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        mySiteServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "برق خودرو", ThumbnailPhotoFile = "carbattery2.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnSiteService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_carwire, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        mySiteServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "عیب یابی", ThumbnailPhotoFile = "cartroubleshooting.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_OnSiteService, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_troubleshooting, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });

        myTowingServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "حمل خودرو سبک", ThumbnailPhotoFile = "towtruck2.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_CarTowing, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_towing_light, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
        myTowingServices.Add(new CustomerServiceItemViewModel() { ServiceItemTypeName = "حمل خودرو سنگین", ThumbnailPhotoFile = "towtruck3.png", ServiceType = (byte)GlobalClass.enumServiceType.servicetype_CarTowing, ServiceItemType = (byte)GlobalClass.enumServiceItemType.serviceitemtype_towing_Heavy, tmp_OpacityControl = "0.5", tmp_IsActiveControl = false });
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // ۱. مقداردهی اولیه Global مدل اگر خالی بود
        if (GlobalClass.m_CustomerServiceItemView == null)
        {
            GlobalClass.m_CustomerServiceItemView = new CustomerServiceItemViewModel();
            GlobalClass.m_CustomerServiceItemView.ServiceType = (byte)GlobalClass.enumServiceType.servicetype_Part;
        }

        // ۲. همگام‌سازی رادیوباتن‌ها و لیست با وضعیت GlobalClass
        SyncUIWithGlobalState();
    }

    private void SyncUIWithGlobalState()
    {
        // ابتدا رادیوباتن‌ها را بر اساس وضعیت فعلی تنظیم می‌کنیم
        switch (GlobalClass.m_CustomerServiceItemView.ServiceType)
        {
            case (byte)GlobalClass.enumServiceType.servicetype_Part:
                rdoPart.IsChecked = true;
                listviewServiceItemType.ItemsSource = mySaleServices;
                break;
            case (byte)GlobalClass.enumServiceType.servicetype_OnLocationService:
                rdoLocationService.IsChecked = true;
                listviewServiceItemType.ItemsSource = myLocationServices;
                break;
            case (byte)GlobalClass.enumServiceType.servicetype_OnSiteService:
                rdoSiteService.IsChecked = true;
                listviewServiceItemType.ItemsSource = mySiteServices;
                break;
            case (byte)GlobalClass.enumServiceType.servicetype_CarTowing:
                rdoTowing.IsChecked = true;
                listviewServiceItemType.ItemsSource = myTowingServices;
                break;
            default:
                rdoPart.IsChecked = true;
                listviewServiceItemType.ItemsSource = mySaleServices;
                break;
        }
    }

    private void RadioButton_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        // فقط اگر رادیوباتن تیک خورده بود، لیست را عوض کن (برای جلوگیری از تداخل در OnAppearing)
        if (!e.Value) return;

        if (rdoPart.IsChecked)
            listviewServiceItemType.ItemsSource = mySaleServices;
        else if (rdoLocationService.IsChecked)
            listviewServiceItemType.ItemsSource = myLocationServices;
        else if (rdoSiteService.IsChecked)
            listviewServiceItemType.ItemsSource = mySiteServices;
        else if (rdoTowing.IsChecked)
            listviewServiceItemType.ItemsSource = myTowingServices;
    }

    private void listviewServiceItemType_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is CustomerServiceItemViewModel selectedItem)
        {
            GlobalClass.m_CustomerServiceItemView = selectedItem;
        }
    }

    private void btnNextStep_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(GlobalClass.m_UserId))
        {
            DisplayAlert("هشدار", "به عنوان کاربر معتبر وارد برنامه نشده ای", "ok");
            return;
        }

        // بررسی اینکه آیا آیتمی در لیست انتخاب شده یا خیر
        if (listviewServiceItemType.SelectedItem == null)
        {
            DisplayAlert("خطا", "لطفاً یک سرویس را از لیست انتخاب کنید", "ok");
            return;
        }

        // مطمئن می‌شویم مدل انتخاب شده با GlobalClass همگام است
        GlobalClass.m_CustomerServiceItemView = (CustomerServiceItemViewModel)listviewServiceItemType.SelectedItem;

        // انتقال به صفحه نقشه بر اساس نوع خدمت
        switch (GlobalClass.m_CustomerServiceItemView.ServiceType)
        {
            case (byte)GlobalClass.enumServiceType.servicetype_NoSelect:
                break;
            case (byte)GlobalClass.enumServiceType.servicetype_Part:
                Shell.Current.GoToAsync(nameof(MapPage));
                break;
            case (byte)GlobalClass.enumServiceType.servicetype_OnLocationService:
                DisplayAlert("آگاهی", "این خدمت هنوز ارائه نشده است", "ok");
                break;
            case (byte)GlobalClass.enumServiceType.servicetype_OnSiteService:
                DisplayAlert("آگاهی", "این خدمت هنوز ارائه نشده است", "ok");
                break;
            case (byte)GlobalClass.enumServiceType.servicetype_CarTowing:
                DisplayAlert("آگاهی", "این خدمت هنوز ارائه نشده است", "ok");
                break;
        }
    }
}
