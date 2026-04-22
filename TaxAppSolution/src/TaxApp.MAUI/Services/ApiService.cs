using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TaxApp.Shared.DTOs;

namespace TaxApp.MAUI.Services;

public class ApiService
{
    private readonly HttpClient _http;
    private string? _token;

    // NOTE: change this to the URL of your hosted API
#if ANDROID
    public const string BaseUrl = "https://10.0.2.2:7001"; // Android emulator → host
#else
    public const string BaseUrl = "https://localhost:7001";
#endif

    public ApiService()
    {
        var handler = new HttpClientHandler
        {
            // DEV ONLY – trust local dev cert
            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
        };
        _http = new HttpClient(handler) { BaseAddress = new Uri(BaseUrl) };
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(_token);

    private void Apply() => _http.DefaultRequestHeaders.Authorization =
        string.IsNullOrEmpty(_token) ? null : new AuthenticationHeaderValue("Bearer", _token);

    public async Task<AuthResponse?> LoginAsync(string email, string password)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        if (!resp.IsSuccessStatusCode) return null;
        var a = await resp.Content.ReadFromJsonAsync<AuthResponse>();
        if (a != null) { _token = a.Token; Apply();
            await SecureStorage.SetAsync("taxapp_token", a.Token); }
        return a;
    }

    public async Task<AuthResponse?> RegisterAsync(string email, string password, string fullName)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, password, fullName));
        if (!resp.IsSuccessStatusCode) return null;
        var a = await resp.Content.ReadFromJsonAsync<AuthResponse>();
        if (a != null) { _token = a.Token; Apply();
            await SecureStorage.SetAsync("taxapp_token", a.Token); }
        return a;
    }

    public async Task<AuthResponse?> GoogleLoginAsync(string idToken)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/google", new GoogleLoginRequest(idToken));
        if (!resp.IsSuccessStatusCode) return null;
        var a = await resp.Content.ReadFromJsonAsync<AuthResponse>();
        if (a != null) { _token = a.Token; Apply();
            await SecureStorage.SetAsync("taxapp_token", a.Token); }
        return a;
    }

    public async Task RestoreTokenAsync()
    {
        _token = await SecureStorage.GetAsync("taxapp_token");
        Apply();
    }

    public async Task Logout()
    {
        _token = null; Apply();
        SecureStorage.Remove("taxapp_token");
        await Task.CompletedTask;
    }

    public async Task<TaxSummaryDto?> GetTaxSummaryAsync(int year)
    {
        Apply();
        return await _http.GetFromJsonAsync<TaxSummaryDto>($"/api/tax/summary/{year}");
    }

    public async Task<ExpenseDto?> ScanSlipAsync(Stream stream, string fileName, string contentType)
    {
        Apply();
        using var form = new MultipartFormDataContent();
        var fc = new StreamContent(stream);
        fc.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        form.Add(fc, "file", fileName);
        var resp = await _http.PostAsync("/api/slips/scan", form);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<ExpenseDto>();
    }

    public async Task<MonthlyRecordDto?> SaveIncomeAsync(MonthlyRecordRequest r)
    {
        Apply();
        var resp = await _http.PostAsJsonAsync("/api/income", r);
        return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<MonthlyRecordDto>() : null;
    }
}