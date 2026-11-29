using oto1;
using oto1.Models;
using oto1.Services;
using System.Globalization;

namespace oto1;

public partial class Orders : ContentPage
{
    //public ServiceController MyServiceController { get; set; }

    public CustomerServiceController myCustomerServiceController { get; set; }
    public List<BasicPrimeModel> servicestatuslist = new List<BasicPrimeModel>();

    public Orders()
    {
        InitializeComponent();

        PersianCalendar pc1 = new PersianCalendar();
        int year = pc1.GetYear(DateTime.Today);
        int month = pc1.GetMonth(DateTime.Today);
        int day = pc1.GetDayOfMonth(DateTime.Today);
        dtPickerBegin.SelectedPersianDate = $"{year}/{month:D2}/{day:D2}";
        dtPickerEnd.SelectedPersianDate = $"{year}/{month:D2}/{day:D2}";
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        ServiceController MyServiceController = new ServiceController();
        servicestatuslist =  await MyServiceController.GetBasicPrime("SERVICESTATUS");
        RefreshForm();
    }

    private async void RefreshForm()
    {
        activityIndicator.IsRunning = true;
        activityIndicator.IsVisible = true;

        this.myCustomerServiceController = new CustomerServiceController();

        List<CustomerServiceViewModel> myOrders = new List<CustomerServiceViewModel>();
        List<CustomerServiceGroupModel> myGroupServices = new List<CustomerServiceGroupModel>();

        long serviceid = -1;
        long customerid = -1;
        int postmanid = -1;
        int vendorid = GlobalClass.m_VendorId;

       // pickerServiceStatus.ItemsSource = servicestatuslist;

        string ticketdatetimeBegin = "2024-01-01";
        string ticketdatetimeEnd = DateTime.Today.ToString("yyyy-MM-dd");


        var d1 = dtPickerBegin.SelectedPersianDate;
        var d2 = dtPickerEnd.SelectedPersianDate;

        if (d1 != null)
        {
            System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();

            string[] ss = d1.ToString().Split("/");
            ticketdatetimeBegin = pc.ToDateTime(int.Parse(ss[0]), int.Parse(ss[1]), int.Parse(ss[2]), 0, 0, 0, 0).ToString("yyyy-MM-dd");
        }
        if (d2 != null)
        {
            System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();

            string[] ss = d2.ToString().Split("/");
            ticketdatetimeEnd = pc.ToDateTime(int.Parse(ss[0]), int.Parse(ss[1]), int.Parse(ss[2]), 0, 0, 0, 0).ToString("yyyy-MM-dd");
        }

        string servicestatusserie = ((byte)GlobalClass.enumServiceStatus.servicestatus_Sending).ToString()
            +","+ ((byte)GlobalClass.enumServiceStatus.servicestatus_Refusal).ToString()
            + "," + ((byte)GlobalClass.enumServiceStatus.servicestatus_Reject).ToString()
            + "," + ((byte)GlobalClass.enumServiceStatus.servicestatus_Payment).ToString()
            + "," + ((byte)GlobalClass.enumServiceStatus.servicestatus_Pending).ToString()
            + "," + ((byte)GlobalClass.enumServiceStatus.servicestatus_Imperfect).ToString()
            + "," + ((byte)GlobalClass.enumServiceStatus.servicestatus_Done).ToString()            
            ;
       /*
        if (pickerServiceStatus.SelectedIndex >= 0)
        {
             servicestatusserie =( (BasicPrimeModel)pickerServiceStatus.ItemsSource[pickerServiceStatus.SelectedIndex]).CodeValue.ToString();

        }
       */
        try
        {
            myOrders = await myCustomerServiceController.GetCustomerService(serviceid, customerid, vendorid,postmanid, ticketdatetimeBegin, ticketdatetimeEnd, servicestatusserie);

        }
        catch (Exception ex)
        {
            await DisplayAlert("پیام", ex.Message, "ok");

        }

        if (myOrders != null && myOrders.Count > 0)
        {
            foreach (var req in myOrders)
            {
                List<CustomerServiceItemViewModel> myOrdersItems = new List<CustomerServiceItemViewModel>();
                myOrdersItems = await myCustomerServiceController.GetCustomerServiceItem(req.ServiceId);
                foreach (var item in myOrdersItems)
                {
                    item.ThumbnailPhotoFile = "https://khordadnet.ir/mysites/oto1/assets/part/prt" + item.PartId.ToString() + ".png";
                }

                myGroupServices.Add(new CustomerServiceGroupModel(req.ServiceId, req.TicketDateTime, req.VendorName,req.CustomerName,req.Address, req.ServiceTypeName,req.ServiceStatusName,req.ItemCount,req.TotalAmount,req.CustomerThumbnailPhotoFile,req.ServicesDesc, myOrdersItems));

            }
        }

        collectionviewOrders.ItemsSource = myGroupServices;
        await Task.Delay(1000);

        activityIndicator.IsRunning = false;
        activityIndicator.IsVisible = false;
    }
    private void toolbaritemRefresh_Clicked(object sender, EventArgs e)
    {

        RefreshForm();
    }

    private void btnServiceItems_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var servicesitems = (CustomerServiceGroupModel)button.BindingContext;

        var myCustomerServiceGroup = servicesitems.ToList().FirstOrDefault();
        long id = servicesitems.ServiceId;


        Navigation.PushAsync(new OrderItems(id));
    }
  
    private void mnuAllCars_Clicked(object sender, EventArgs e)
    {
        //Navigation.PushAsync(new AllCars());

    }

    private void pickerServiceStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        RefreshForm();
    }
}