using CommunityToolkit.Mvvm.Messaging;
using oto1;
using oto1.Models;
using oto1.Services;

namespace oto1;

public partial class Requests : ContentPage
{
    public Requests()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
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
    }

    private async Task RefreshForm()
    {
        await DisplayAlert("تست", "پیام رفرش دریافت شد!", "ok");

    }

    private void toolbarItemOrder_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Orders());
    }
}
