using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using TaxApp.Application.Interfaces;
using TaxApp.Infrastructure.Configuration;
using TaxApp.Infrastructure.Data;
using TaxApp.Infrastructure.Services;

namespace TaxApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.Configure<GeminiSettings>(config.GetSection("Gemini"));
        services.Configure<JwtSettings>(config.GetSection("Jwt"));
        services.Configure<GoogleAuthSettings>(config.GetSection("Google"));

        services.AddHttpClient();
        services.AddHttpClient<IOcrService, GeminiOcrService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}