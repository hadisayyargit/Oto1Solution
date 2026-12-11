namespace oto1;

using System.Threading.Tasks;

public partial class SplashPage : ContentPage
{
    private bool _started;

    public SplashPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // جلوگیری از اجرای دوباره هنگام بازگشت به صفحه
        if (_started)
            return;

        _started = true;
        await StartAnimationAsync();
    }

    private async Task StartAnimationAsync()
    {
        LogoFrame.Scale = 0;
        TitleLabel.Opacity = 0;
        SubTitleLabel.Opacity = 0;

        await Task.WhenAll(
            LogoFrame.ScaleTo(1, 1000, Easing.CubicOut),
            TitleLabel.FadeTo(1, 1000),
            SubTitleLabel.FadeTo(1, 1000)
        );

        await Task.Delay(2000);

        await SplashContent.FadeTo(0, 500, Easing.CubicIn);

        MainThread.BeginInvokeOnMainThread(() =>
        {
            Application.Current!.MainPage = new AppShell();
        });
    }
}
