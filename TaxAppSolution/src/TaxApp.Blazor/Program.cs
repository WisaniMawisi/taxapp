using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using TaxApp.Blazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthStateProvider>();
builder.Services.AddScoped<ApiClient>();
builder.Services.AddHttpClient<ApiClient>(c =>
{
    var apiBase = builder.Configuration["Api:BaseUrl"] ?? "https://localhost:7001";
    c.BaseAddress = new Uri(apiBase);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Error");
app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();