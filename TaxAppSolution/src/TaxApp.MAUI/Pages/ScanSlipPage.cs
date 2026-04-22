using TaxApp.MAUI.Services;

namespace TaxApp.MAUI.Pages;

public partial class ScanSlipPage : ContentPage
{
    private readonly ApiService _api;
    private readonly CameraService _camera;
    private readonly UploadService _upload;

    private readonly Image _preview = new() { HeightRequest = 280, Aspect = Aspect.AspectFit };
    private readonly Label _status = new() { TextColor = Colors.White };
    private FileResult? _currentPhoto;

    public ScanSlipPage(ApiService api, CameraService camera, UploadService upload)
    {
        _api = api; _camera = camera; _upload = upload;
        Title = "Scan Slip";
        BackgroundColor = Color.FromArgb("#0F172A");

        var captureBtn = new Button { Text = "📸 Capture", AutomationId = "capture-btn",
            BackgroundColor = Color.FromArgb("#FBBF24"), TextColor = Color.FromArgb("#0F172A") };
        var pickBtn = new Button { Text = "Pick from gallery", AutomationId = "pick-btn" };
        var scanBtn = new Button { Text = "Process & Create Expense", AutomationId = "scan-process-btn",
            IsEnabled = false, BackgroundColor = Color.FromArgb("#FBBF24"), TextColor = Color.FromArgb("#0F172A") };

        captureBtn.Clicked += async (_, __) =>
        {
            _currentPhoto = await _camera.CaptureAsync();
            if (_currentPhoto is null) { _status.Text = "Capture cancelled"; return; }
            _preview.Source = ImageSource.FromFile(_currentPhoto.FullPath);
            scanBtn.IsEnabled = true;
            _status.Text = "Ready to scan.";
        };

        pickBtn.Clicked += async (_, __) =>
        {
            _currentPhoto = await _camera.PickAsync();
            if (_currentPhoto is null) { _status.Text = "No image selected"; return; }
            _preview.Source = ImageSource.FromFile(_currentPhoto.FullPath);
            scanBtn.IsEnabled = true;
            _status.Text = "Ready to scan.";
        };

        scanBtn.Clicked += async (_, __) =>
        {
            if (_currentPhoto is null) return;
            _status.Text = "Uploading & running OCR…";
            var expense = await _upload.ScanAsync(_currentPhoto);
            if (expense is null) { _status.Text = "OCR failed"; return; }
            _status.Text = $"Expense created: {expense.Vendor ?? "(unknown)"} — {expense.Amount:N2} on {expense.Date:yyyy-MM-dd}";
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 20, Spacing = 14,
                Children = { _preview, captureBtn, pickBtn, scanBtn, _status }
            }
        };
    }
}