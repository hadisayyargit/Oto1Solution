using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Mvvm.Messaging;
using MauiPersianToolkit;
using Microsoft.Maui.Controls;
using oto1.Models;
using oto1.Services;
using System.Globalization;

namespace oto1;

public partial class Orders : ContentPage
{
    ServiceController MyServiceController = new ServiceController();
    public CustomerServiceController myCustomerServiceController { get; set; }
    public List<CustomerServiceViewModel> m_Orders { get; set; } = new();
    public CustomerServiceViewModel SelectedOrder { get; set; }
    private List<CustomerServiceViewModel> filteredOrder = new();

    public List<BasicPrimeModel> servicestatuslist = new List<BasicPrimeModel>();

    public Command RefreshCommand { get; set; }

    private const int PageSize = 10;
    private int currentPage = 0;

    private bool _isRefreshing;

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set
        {
            if (_isRefreshing != value)
            {
                _isRefreshing = value;
                OnPropertyChanged(nameof(IsRefreshing));
            }
        }
    }

    public Orders()
    {
        InitializeComponent();

        RefreshCommand = new Command(async () => await RefreshForm());
        BindingContext = this;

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
        servicestatuslist = await MyServiceController.GetBasicPrime("SERVICESTATUS");
        pickerServiceStatus.ItemsSource = servicestatuslist;

        pickerServiceStatus.SelectedIndex = 1;

        // System.Diagnostics.Debug.WriteLine("DEBUG: Requests Page Appearing");
        // گوش دادن به پیام رفرش
        WeakReferenceMessenger.Default.Register<PageMessageModel>(this, (r, m) =>
                                {
                                    MainThread.BeginInvokeOnMainThread(async () =>
                                    {
                                        await RefreshForm();
                                    });
                                });


    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        // جلوگیری از Memory Leak
        WeakReferenceMessenger.Default.Unregister<PageMessageModel>(this);

        //await Navigation.PopAsync();
    }


    private async void ClearForm()
    {
        m_Orders.Clear();
       // pickerServiceStatus.SelectedIndex = -1;
    }

    private async Task RefreshForm()
    {
        IsRefreshing = true;

        activityIndicator.IsRunning = true;
        activityIndicator.IsVisible = true;

        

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


        try
        {

            this.myCustomerServiceController = new CustomerServiceController();

            long serviceid = -1;
            long customerid = -1;
            int postmanid = -1;
            int vendorid = -1;

            ///default
            string servicestatusserie = ((byte)GlobalClass.enumServiceStatus.servicestatus_Payment).ToString();

            if (pickerServiceStatus.SelectedIndex >= 0)
            {
                servicestatusserie = ((BasicPrimeModel)pickerServiceStatus.ItemsSource[pickerServiceStatus.SelectedIndex]).CodeValue.ToString();
            }

            m_Orders = await myCustomerServiceController.GetCustomerService(serviceid, customerid, vendorid, postmanid, ticketdatetimeBegin, ticketdatetimeEnd, servicestatusserie);

            m_Orders = m_Orders ?? new List<CustomerServiceViewModel>();

            await Task.Delay(1000);


            ApplyFilter();
        }
        catch (Exception ex)
        {
        }
        finally
        {
            IsRefreshing = false;
            activityIndicator.IsRunning = false;
            activityIndicator.IsVisible = false;
        }
    }


    private void btnClear_Clicked(object sender, EventArgs e)
    {
        CustomerServiceViewModel item1 = this.SelectedOrder;
        ClearForm();
        ApplyFilter();
    }

    protected async override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await RefreshForm();
    }

    private async void btnOrderItem_Clicked(object sender, EventArgs e)
    {
        
        if (sender is Button button &&
            button.BindingContext is CustomerServiceViewModel item)
        {
            //  DisplayAlertAsync("order", item.ServiceId.ToString(), "ok");
          //  var button = (Button)sender;

            var popup = new OrderItemsPopup(item.ServiceId);
            this.ShowPopupAsync(popup);

            Task.Delay(2000);
        }

    }


    private void ApplyFilter()
    {
        string searchText = sbSearch.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(searchText))
        {
            filteredOrder = m_Orders.ToList();
        }
        else
        {
            filteredOrder = m_Orders
                .Where(x =>
            (!string.IsNullOrWhiteSpace(x.CustomerName) &&
             x.CustomerName.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            ||
                (x.ServiceId != null && x.ServiceId.ToString(CultureInfo.InvariantCulture)
                    .Contains(searchText, StringComparison.OrdinalIgnoreCase))).ToList();
        }

        currentPage = 0;
        ShowCurrentPage();
    }

    private void ShowCurrentPage()
    {
        int pageCount = (int)Math.Ceiling(
            filteredOrder.Count / (double)PageSize);

        var pageItems = filteredOrder
            .Skip(currentPage * PageSize)
            .Take(PageSize)
            .ToList();

        grdOrders.ItemsSource = pageItems;

        lblPage.Text = pageCount == 0
            ? "صفحه ۰ از ۰"
            : $"صفحه {currentPage + 1} از {pageCount}";

        btnPrevious.IsEnabled = currentPage > 0;
        btnNext.IsEnabled = pageCount > 0 && currentPage < pageCount - 1;
    }

    private void sbSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilter();
    }

    private void btnPrevious_Clicked(object sender, EventArgs e)
    {
        activityIndicator.IsRunning = true;
        activityIndicator.IsVisible = true;

        if (currentPage > 0)
        {
            currentPage--;
            ShowCurrentPage();
        }

        activityIndicator.IsRunning = false;
        activityIndicator.IsVisible = false;
    }

    private void btnNext_Clicked(object sender, EventArgs e)
    {
        activityIndicator.IsRunning = true;
        activityIndicator.IsVisible = true;


        int pageCount = (int)Math.Ceiling(
            filteredOrder.Count / (double)PageSize);

        if (currentPage < pageCount - 1)
        {
            currentPage++;
            ShowCurrentPage();
        }


        activityIndicator.IsRunning = false;
        activityIndicator.IsVisible = false;
    }

    private void pickerServiceStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        RefreshForm();
    }

}