using TaxApp.MAUI.Services;
using TaxApp.Shared.DTOs;

namespace TaxApp.MAUI.Pages;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _api;

    public LoginPage(ApiService api)
    {
        _api = api;
        Title = "Sign In";
        BackgroundColor = Color.FromArgb("#0F172A");

        var email = new Entry { Placeholder = "Email", AutomationId = "login-email",
            BackgroundColor = Color.FromArgb("#1E293B"), TextColor = Colors.White };
        var password = new Entry { Placeholder = "Password", IsPassword = true, AutomationId = "login-password",
            BackgroundColor = Color.FromArgb("#1E293B"), TextColor = Colors.White };
        var loginBtn = new Button { Text = "Sign In", AutomationId = "login-submit-btn",
            BackgroundColor = Color.FromArgb("#FBBF24"), TextColor = Color.FromArgb("#0F172A") };
        var registerBtn = new Button { Text = "Create account", AutomationId = "register-link-btn" };
        var error = new Label { TextColor = Colors.Red, IsVisible = false, AutomationId = "login-error" };

        loginBtn.Clicked += async (_, __) =>
        {
            var resp = await _api.LoginAsync(email.Text ?? "", password.Text ?? "");
            if (resp is null) { error.Text = "Invalid credentials"; error.IsVisible = true; return; }
            Application.Current!.MainPage = new NavigationPage(new DashboardPage(_api));
        };

        registerBtn.Clicked += async (_, __) =>
        {
            var name = await DisplayPromptAsync("Register", "Your name");
            if (string.IsNullOrWhiteSpace(name)) return;
            if (string.IsNullOrWhiteSpace(email.Text) || string.IsNullOrWhiteSpace(password.Text))
            { error.Text = "Fill email & password first"; error.IsVisible = true; return; }
            var resp = await _api.RegisterAsync(email.Text, password.Text, name);
            if (resp is null) { error.Text = "Registration failed"; error.IsVisible = true; return; }
            Application.Current!.MainPage = new NavigationPage(new DashboardPage(_api));
        };

        Content = new VerticalStackLayout
        {
            Padding = 24, Spacing = 14,
            Children =
            {
                new Label { Text = "💰 TaxApp", FontSize = 28, TextColor = Color.FromArgb("#FBBF24"),
                    HorizontalTextAlignment = TextAlignment.Center },
                email, password, loginBtn, registerBtn, error
            }
        };

        _ = RestoreSessionAsync();
    }

    private async Task RestoreSessionAsync()
    {
        await _api.RestoreTokenAsync();
        if (_api.IsAuthenticated)
            Application.Current!.MainPage = new NavigationPage(new DashboardPage(_api));
    }
}