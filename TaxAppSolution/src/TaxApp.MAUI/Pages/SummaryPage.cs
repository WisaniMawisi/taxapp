using TaxApp.MAUI.Services;
using TaxApp.Shared.DTOs;

namespace TaxApp.MAUI.Pages;

public partial class SummaryPage : ContentPage
{
    private readonly ApiService _api;
    private readonly Entry _yearEntry = new() { Placeholder = "Year", Text = DateTime.UtcNow.Year.ToString(),
        Keyboard = Keyboard.Numeric, BackgroundColor = Color.FromArgb("#1E293B"), TextColor = Colors.White };
    private readonly VerticalStackLayout _details = new() { Spacing = 8 };

    public SummaryPage(ApiService api)
    {
        _api = api;
        Title = "Tax Summary";
        BackgroundColor = Color.FromArgb("#0F172A");

        var loadBtn = new Button { Text = "Load", BackgroundColor = Color.FromArgb("#FBBF24"),
            TextColor = Color.FromArgb("#0F172A"), AutomationId = "summary-load-btn" };
        loadBtn.Clicked += async (_, __) => await LoadAsync();

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 20, Spacing = 14,
                Children = { _yearEntry, loadBtn, _details }
            }
        };

        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (!int.TryParse(_yearEntry.Text, out var year)) return;
        var s = await _api.GetTaxSummaryAsync(year);
        _details.Children.Clear();
        if (s is null) { _details.Children.Add(new Label { Text = "No data", TextColor = Colors.White }); return; }

        void Row(string label, decimal value)
        {
            _details.Children.Add(new Label
            {
                Text = $"{label}: {value:N2}",
                TextColor = Colors.White, FontSize = 16
            });
        }

        Row("Total income", s.TotalIncome);
        Row("Total tax paid", s.TotalTaxPaid);
        Row("Total expenses", s.TotalExpenses);
        Row("Taxable income", s.TaxableIncome);
        Row("Estimated annual tax", s.EstimatedAnnualTax);

        var summary = s.RefundOrOwed >= 0
            ? $"Refund: {s.RefundOrOwed:N2}"
            : $"Owed: {Math.Abs(s.RefundOrOwed):N2}";
        _details.Children.Add(new Label
        {
            Text = summary, FontSize = 20,
            TextColor = s.RefundOrOwed >= 0 ? Colors.LightGreen : Colors.OrangeRed
        });
    }
}