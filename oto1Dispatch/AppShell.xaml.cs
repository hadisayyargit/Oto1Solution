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
        base.OnNavigating(e);

        if ((e.Target.Location.OriginalString.ToLower().Contains("request")) && (GlobalClass.m_UserId == "" || GlobalClass.m_UserId == null))
        {
            DisplayAlert("هشدار", "به عنوان کاربر معتبر وارد برنامه نشده‌ای", "ok");
            e.Cancel();
            tabbarShell.CurrentItem = tabHome;
            return;
        }
    }

    private void OnNavigated(object sender, ShellNavigatedEventArgs e)
    {
        string s;
        s = "";


        // کد برای مدیریت رویداد ناوبری بعد از تغییر تب
        //var currentTab = this.CurrentItem;
        //Console.WriteLine("Navigated to: " + currentTab.Title);
        // انجام عملیات مورد نظر با استفاده از currentTab

        //await Shell.Current.GoToAsync("../../route");
        //await Shell.Current.GoToAsync("//animals/monkeys");
        //Shell.Current.GoToAsync("//Lubricant");
    }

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
            //string fileUrl = "https://khordadnet.ir/mysites/oto1/assets/person/a" + GlobalClass.m_PersonId.ToString() + ".png";

            string fileUrl = $"https://khordadnet.ir/mysites/oto1/assets/person/p{GlobalClass.m_PersonId}.png?v={Guid.NewGuid().ToString().Substring(0, 8)}";

            bool fileExists = await NetClass.CheckNetFileExists(fileUrl);

            if (fileExists) toolbaritemUser.IconImageSource = fileUrl;

        }
    }

    private async void toolbaritemUser_Clicked(object sender, EventArgs e)
    {    if (Shell.Current.CurrentPage is SignInPage) 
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
            case "tabNewRequests":
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    tabbarShell.CurrentItem = tabNewRequests;
                });
                break;

        }
    }
    private void toolbaritemBasket_Clicked(object sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            tabbarShell.CurrentItem = tabNewRequests;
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

        string strServiceStatus = ((byte)GlobalClass.enumServiceStatus.servicestatus_Sending).ToString();

        List<CustomerServiceViewModel> myOrdersItems2 = await myCustomerServiceController.GetCustomerService(postmanid: GlobalClass.m_PersonId, servicestatusserie: strServiceStatus);
        int orderscount = myOrdersItems2
                .Select(x => x.ServiceId)
                .Distinct()
                .Count();

        toolbaritemBasket.Text = $"🛒 {orderscount}";

    }

}
