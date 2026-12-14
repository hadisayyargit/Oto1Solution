using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using oto1.Models;
using oto1.Services;

namespace oto1;

public partial class AppShell : Shell
{
    public class UserToolbarMessage : ValueChangedMessage<string>
    {
        public UserToolbarMessage(string value) : base(value) { }
    }

    public AppShell()
    {
        InitializeComponent();

        this.Navigating += OnNavigating;
        this.Navigated += OnNavigated;

        //MessagingCenter.Subscribe<myRequests,string>(this, "UpdateToolbarItem", (sender,item) =>
        //{
        //    UpdateToolbarItem(item);

        //});


        ///<HADI 14050503></HADI>
        //MessagingCenter.Subscribe<SignInPage, string>(this, "updateUserToolbarItem", (sender, item) =>
        //{
        //    updateUserToolbarItem(item);

        //});


        WeakReferenceMessenger.Default.Register<UserToolbarMessage>(this, (r, m) =>
        {

            MainThread.BeginInvokeOnMainThread(() =>
            {
                // 1. اگر پیام برای آپدیت پروفایل کاربر بود
                if (m.Value == "updateUserToolbarItem")
                {
                    updateUserToolbarItem(m.Value);
                }
                // 2. اگر پیام حاوی عدد یا متن برای سبد خرید بود (مثلاً هر چیزی که "updateBasket:" با آن شروع شود)
                else if (m.Value.StartsWith("basket:"))
                {
                    string count = m.Value.Replace("basket:", "");
                    if (count != "0" && count != "")
                        toolbaritemBasket.Text = $"🛒 {count}";
                    else
                        toolbaritemBasket.Text = $"🛒";

                }
            });
        });

    }

    private void OnNavigating(object sender, ShellNavigatingEventArgs e)
    {
        if ((e.Target.Location.OriginalString.ToLower().Contains("request")) && (GlobalClass.m_UserId == "" || GlobalClass.m_UserId == null))
        {
            DisplayAlert("هشدار", "به عنوان کاربر معتبر وارد برنامه نشده‌ای", "ok");
            e.Cancel();
            tabbarShell.CurrentItem = tabHome;
            return;
        }
        // کد برای مدیریت رویداد ناوبری قبل از تغییر تب
        //Console.WriteLine("Navigating from: " + e.Source.ToString());
    }

    private void OnNavigated(object sender, ShellNavigatedEventArgs e)
    {
        // کد برای مدیریت رویداد ناوبری بعد از تغییر تب
        //var currentTab = this.CurrentItem;
        //Console.WriteLine("Navigated to: " + currentTab.Title);
        // انجام عملیات مورد نظر با استفاده از currentTab
    }

    //private void UpdateToolbarItem(string s)
    //{

    //    toolbaritemBasket.Text = s;
    //}

    private async void updateUserToolbarItem(string s)
    {
        toolbaritemUser.IconImageSource = "user5.png";

        if (GlobalClass.m_UserId != "")
        {
            string fileUrl = $"https://khordadnet.ir/mysites/oto1/assets/customer/c{GlobalClass.m_CustomerId.ToString()}.png";

            bool fileExists = await NetClass.CheckNetFileExists(fileUrl);
            if (fileExists)
            {
                // toolbaritemUser.IconImageSource = fileUrl;

                using (var client = new HttpClient())
                {
                    var bytes = await client.GetByteArrayAsync(fileUrl);
                    toolbaritemUser.IconImageSource = ImageSource.FromStream(() => new MemoryStream(bytes));
                }
            }
        }

        if (GlobalClass.m_UserId != "" && GlobalClass.m_PersonId != null)
        {
            string fileUrl = $"https://khordadnet.ir/mysites/oto1/assets/person/v{GlobalClass.m_VendorId}.png?v={Guid.NewGuid().ToString().Substring(0, 8)}";

            bool fileExists = await NetClass.CheckNetFileExists(fileUrl);

            if (fileExists) toolbaritemUser.IconImageSource = fileUrl;

        }
    }

    private async void toolbaritemUser_Clicked(object sender, EventArgs e)
    {
        if (Shell.Current.CurrentPage is SignInPage)
            return;

        if (GlobalClass.m_UserId == "" || GlobalClass.m_UserId == null)
        {
            Navigation.PushAsync(new SignInPage());

        }
        else
        {

            bool answer = await DisplayAlert("هشدار", "از حساب خود خارج می‌شوی؟", "آره", "نه");

            if (answer == true)
            {
                toolbaritemLogoff_Clicked(this, null);
            }
        }
    }

    private void toolbaritemLogoff_Clicked(object sender, EventArgs e)
    {
        GlobalClass.m_UserId = "";
        toolbaritemUser.IconImageSource = "user1.png";

        toolbaritemBasket.Text = $"🛒";

        tabbarShell.CurrentItem = tabHome;
    }

    public void SwitchtoTab(string tabname)
    {
        switch (tabname)
        {
            case "tabHome":
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    tabbarShell.CurrentItem = tabHome;
                });
                break;
            case "tabRequest":
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    tabbarShell.CurrentItem = tabRequest;
                });
                break;
        }
    }

    private void toolbaritemBasket_Clicked(object sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            tabbarShell.CurrentItem = tabRequest;



            var aa = this.CurrentPage;
            // aa.CurrentPage = aa.Children[1];
        });

        UpdateBasket();
    }

    public async void UpdateBasket()
    {
        CustomerServiceController myCustomerServiceController = new CustomerServiceController();

        if (GlobalClass.m_UserId == "" || GlobalClass.m_UserId == null)
        {
            DisplayAlert("هشدار", "به عنوان کاربر معتبر وارد برنامه نشده‌ای", "ok");
            tabbarShell.CurrentItem = tabHome;
            return;
        }

        string strServiceStatus = ((byte)GlobalClass.enumServiceStatus.servicestatus_Payment).ToString()
         + "," + ((byte)GlobalClass.enumServiceStatus.servicestatus_Pending).ToString();

        List<CustomerServiceViewModel> myOrdersItems2 = await myCustomerServiceController.GetCustomerService(vendorid: GlobalClass.m_VendorId, servicestatusserie: strServiceStatus);
        int orderscount = myOrdersItems2
                .Select(x => x.ServiceId)
                .Distinct()
                .Count();

        toolbaritemBasket.Text = $"🛒 {orderscount}";

    }
}
