using TaxApp.MAUI.Services;
using TaxApp.Shared.DTOs;

namespace TaxApp.MAUI.Pages;

public partial class DashboardPage : ContentPage
{
    private readonly ApiService _api;
    private readonly Label _income = MakeStat("Income");
    private readonly Label _tax = MakeStat("Tax paid");
    private readonly Label _refund = MakeStat("Refund / Owed");

    public DashboardPage(ApiService api)
    {
        _api = api;
        Title = "Dashboard";
        BackgroundColor = Color.FromArgb("#0F172A");

        var scanBtn = new Button { Text = "📸 Scan Slip", AutomationId = "nav-scan-btn",
            BackgroundColor = Color.FromArgb("#FBBF24"), TextColor = Color.FromArgb("#0F172A"), FontSize = 16 };
        var summaryBtn = new Button { Text = "Tax Summary", AutomationId = "nav-summary-btn" };
        var logoutBtn = new Button { Text = "Logout", AutomationId = "logout-btn" };

        scanBtn.Clicked += async (_, __) => await Navigation.PushAsync(new ScanSlipPage(_api, new CameraService(), new UploadService(_api)));
        summaryBtn.Clicked += async (_, __) => await Navigation.PushAsync(new SummaryPage(_api));
        logoutBtn.Clicked += async (_, __) =>
        {
            await _api.Logout();
            Application.Current!.MainPage = new NavigationPage(new LoginPage(_api));
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 20, Spacing = 14,
                Children =
                {
                    new Label { Text = "Your Year at a Glance", FontSize = 22,
                        TextColor = Color.FromArgb("#FBBF24") },
                    _income, _tax, _refund,
                    scanBtn, summaryBtn, logoutBtn
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var s = await _api.GetTaxSummaryAsync(DateTime.UtcNow.Year);
        if (s is null) return;
        _income.Text = $"Income: {s.TotalIncome:N2}";
        _tax.Text = $"Tax paid: {s.TotalTaxPaid:N2}";
        _refund.Text = s.RefundOrOwed >= 0
            ? $"Estimated refund: {s.RefundOrOwed:N2}"
            : $"Estimated owed: {Math.Abs(s.RefundOrOwed):N2}";
    }

    private static Label MakeStat(string placeholder) => new()
    {
        Text = placeholder,
        FontSize = 16, Padding = 14,
        BackgroundColor = Color.FromArgb("#1E293B"),
        TextColor = Colors.White
    };
}