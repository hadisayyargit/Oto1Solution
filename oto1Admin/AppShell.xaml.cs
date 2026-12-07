using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;

using oto1.Services;
using System.Windows.Input;
using oto1.Models;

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

        /*

        RefreshCommand = new Command(() =>
        {
            // ارسال پیام به صفحه فعلی و فعال
            WeakReferenceMessenger.Default.Send(new PageMessageModel());
        });

        */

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

        // اگر مقصد، روتر مربوط به منوی کشویی بود
        if (e.Target.Location.OriginalString.Contains("FlyoutHomeRoute"))
        {
            e.Cancel();
            tabbarShell.CurrentItem = tabHome;
        }
        else if(e.Target.Location.OriginalString.Contains("FlyoutAboutRoute"))
    {
            e.Cancel();
            tabbarShell.CurrentItem = tabProfile;
        }
   
        //MainThread.BeginInvokeOnMainThread(() =>
        //{
        //    tabbarShell.CurrentItem = tabHome;
        //});
    }

    private void OnNavigated(object sender, ShellNavigatedEventArgs e)
    {

    }
    
    private async void updateUserToolbarItem(string s)
    {
        toolbaritemUser.IconImageSource = "user5.png";

        if (GlobalClass.m_UserId != "" && GlobalClass.m_PersonId != null)
        {
            //string fileUrl = "https://khordadnet.ir/mysites/oto1/assets/person/a" + GlobalClass.m_PersonId.ToString() + ".png";

            string fileUrl = $"https://khordadnet.ir/mysites/oto1/assets/person/a{GlobalClass.m_PersonId}.png?v={Guid.NewGuid().ToString().Substring(0, 8)}";

            bool fileExists = await NetClass.CheckNetFileExists(fileUrl);

            if (fileExists) toolbaritemUser.IconImageSource = fileUrl;
            
            // toolbaritemUser.IconImageSource = "https://khordadnet.ir/mysites/oto1/assets/person/a2.png";

        }

    }
    

    private async void toolbaritemUser_Clicked(object sender, EventArgs e)
    {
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

    private void toolbarItemRefresh_Clicked(object sender, EventArgs e)
    {
       // System.Diagnostics.Debug.WriteLine("DEBUG: ToolbarItem Clicked via Event!");

        // ارسال پیام به همه جا
        WeakReferenceMessenger.Default.Send(new PageMessageModel());
    }

    private void toolbaritemLogoff_Clicked(object sender, EventArgs e)
    {
        GlobalClass.m_UserId = "";
        toolbaritemUser.IconImageSource = "user1.png";
        toolbaritemBasket.Text = $"🛒";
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

            case "tabCms":
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    tabbarShell.CurrentItem = tabCms;
                });
                break;
            case "tabProfile":
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    tabbarShell.CurrentItem = tabProfile;
                });
                break;
            case "tabReport":
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    tabbarShell.CurrentItem = tabReport;
                });
                break;
        }
    }

    private async void toolbaritemBasket_Clicked(object sender, EventArgs e)
    {
        if (GlobalClass.m_UserId == "" || GlobalClass.m_UserId == null)
        {
            DisplayAlert("هشدار", "به عنوان کاربر معتبر وارد برنامه نشده ای", "ok");
            return;
        }

        /*
        MainThread.BeginInvokeOnMainThread(() =>
        {
           // tabbarShell.CurrentItem = tabHome;


        });
        */


        /*
        List<CustomerServiceItemViewModel> myOrdersItems2 = await myCustomerServiceController.GetCustomerServiceItem(customerid: GlobalClass.m_CustomerId, servicestatus: (byte)GlobalClass.enumServiceStatus.servicestatus_Ticketing);
        int partCount = myOrdersItems2
                .Select(x => x.PartId)
                .Distinct()
                .Count();

        toolbaritemBasket.Text = $"🛒 {partCount}";
        **/
    }


}
