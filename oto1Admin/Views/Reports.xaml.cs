using CommunityToolkit.Mvvm.Messaging;
using oto1;
using oto1.Models;
using oto1.Services;

namespace oto1;

public partial class Reports : ContentPage
{
    public Reports()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
       
       
    }

    private void toolbarItemOrders_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Orders());
    }
}
