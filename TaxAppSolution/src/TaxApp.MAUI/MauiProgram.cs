using Microsoft.Extensions.Logging;
using TaxApp.MAUI.Pages;
using TaxApp.MAUI.Services;

namespace TaxApp.MAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddSingleton<CameraService>();
        builder.Services.AddSingleton<UploadService>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<ScanSlipPage>();
        builder.Services.AddTransient<SummaryPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}