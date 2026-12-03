namespace oto1;

public partial class SplashPage : ContentPage
{
	public SplashPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await Task.Delay(10000); // مکث برای نمایش انیمیشن (مثلا 3 ثانیه)

        Application.Current.MainPage = new AppShell();

    }
}