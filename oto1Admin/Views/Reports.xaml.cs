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
        toolbarItemOrders_Clicked(this,null);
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

    private void toolbarItemReportNotSending_Clicked(object sender, EventArgs e)
    {

    }

    private void toolbarItemReportNotCheck_Clicked(object sender, EventArgs e)
    {

    }
}
