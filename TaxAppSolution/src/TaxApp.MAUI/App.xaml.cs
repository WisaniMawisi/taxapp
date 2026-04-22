using TaxApp.MAUI.Pages;
using TaxApp.MAUI.Services;

namespace TaxApp.MAUI;

public partial class App : Application
{
    public static ApiService? Api { get; private set; }

    public App(ApiService api)
    {
        InitializeComponent();
        Api = api;
        MainPage = new NavigationPage(new LoginPage(api));
    }
}
