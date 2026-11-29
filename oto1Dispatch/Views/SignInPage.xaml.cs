using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using oto1;
using oto1.Models;
using oto1.Services;
using static System.Net.Mime.MediaTypeNames;

namespace oto1;

public partial class SignInPage : ContentPage
{
    public ServiceController MyServiceController { get; set; }



    public SignInPage()
    {
        InitializeComponent();
    }

    private async void btnSignIn_Clicked(object sender, EventArgs e)
    {
        AppUserModel myUser = new AppUserModel();
        string username = txtUsername.Text;
        string password = txtPassword.Text;
        
        myactivityIndicator.IsRunning = true;
        myactivityIndicator.IsVisible = true;

        if (NetClass.CheckNetConnection() == false)
        {
            myactivityIndicator.IsRunning = false;
            myactivityIndicator.IsVisible = false;
            await DisplayAlert("پیام", "خطا در اتصال", "ok");
            return;
        }

        MyServiceController = new ServiceController();
        myUser = await MyServiceController.AuthenticateUser(username, password);

        if (myUser != null)
        {
            var toast = Toast.Make("هویت شما شناسایی شد", CommunityToolkit.Maui.Core.ToastDuration.Long, 12);

            await toast.Show();

            await AuthorizeUser(username);

            if (GlobalClass.m_PersonId != 0 && myUser.UserRole== (byte)GlobalClass.enumUserRole.userrole_postman)
            {
                toast = Toast.Make("دسترسی شما شناسایی شد", CommunityToolkit.Maui.Core.ToastDuration.Long, 12);
                await toast.Show();

                ///updating appshell toolbar
                ///<HADI 14050503></HADI>
                // MessagingCenter.Send(this, "updateUserToolbarItem", "");
                WeakReferenceMessenger.Default.Send(new AppShell.UserToolbarMessage("updateUserToolbarItem"));

                GlobalClass.m_CurrentAddress = await MyServiceController.GetCurrentAddress(-1, -1, GlobalClass.m_PersonId);

                CustomerServiceController myCustomerServiceController = new CustomerServiceController();

                List<CustomerServiceItemViewModel> myOrdersItemsNew = await myCustomerServiceController.GetCustomerServiceItem(postmanid: GlobalClass.m_PersonId, servicestatus: (byte)GlobalClass.enumServiceStatus.servicestatus_Sending);
                int partCount = myOrdersItemsNew
                        .Select(x => x.PartId)
                        .Distinct()
                        .Count();

                WeakReferenceMessenger.Default.Send(new AppShell.UserToolbarMessage($"basket:{partCount.ToString()}"));



                myactivityIndicator.IsRunning = false;
                myactivityIndicator.IsVisible = false;
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", "به این برنامه دسترسی نداری", "OK");
                myactivityIndicator.IsRunning = false;
                myactivityIndicator.IsVisible = false;
            }
        }
        else
        {
            GlobalClass.m_UserId = "";
            GlobalClass.m_PersonId = 0;
            await DisplayAlert("Error", "شناسه یا گذرواژه نادرست است", "OK");
            myactivityIndicator.IsRunning = false;
            myactivityIndicator.IsVisible = false;
        }

    }


    private async Task<PersonModel> AuthorizeUser(string username)
    {
        MyServiceController = new ServiceController();
        PersonModel myperson = new PersonModel();

        try
        {
            myperson = await MyServiceController.GetPersonByUserId(username);
            GlobalClass.m_UserId = username;
            GlobalClass.m_PersonName = myperson.FName + ' ' + myperson.LName;
            GlobalClass.m_PersonId = myperson.PersonId;

        }
        catch (Exception ex)
        {
            GlobalClass.m_UserId = "";
            GlobalClass.m_PersonId = 0;
        }


        return await Task.FromResult(myperson);

    }



    private void OnSignUpTapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new SignUp());
    }
}