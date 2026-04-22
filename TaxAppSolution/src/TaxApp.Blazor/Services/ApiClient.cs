using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using TaxApp.Shared.DTOs;

namespace TaxApp.Blazor.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _storage;
    private readonly AuthenticationStateProvider _auth;
    private const string TokenKey = "taxapp_token";

    public ApiClient(HttpClient http, ILocalStorageService storage, AuthenticationStateProvider auth)
    {
        _http = http;
        _storage = storage;
        _auth = auth;
    }

    private async Task AttachTokenAsync()
    {
        var token = await _storage.GetItemAsStringAsync(TokenKey);
        _http.DefaultRequestHeaders.Authorization =
            string.IsNullOrWhiteSpace(token)
                ? null
                : new AuthenticationHeaderValue("Bearer", token.Trim('"'));
    }

    // ---- Auth ----
    public async Task<AuthResponse?> RegisterAsync(RegisterRequest r)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/register", r);
        if (!resp.IsSuccessStatusCode) return null;

        var auth = await resp.Content.ReadFromJsonAsync<AuthResponse>();
        if (auth != null) await PersistAsync(auth);
        return auth;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest r)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/login", r);
        if (!resp.IsSuccessStatusCode) return null;

        var auth = await resp.Content.ReadFromJsonAsync<AuthResponse>();
        if (auth != null) await PersistAsync(auth);
        return auth;
    }

    public async Task<AuthResponse?> GoogleLoginAsync(string idToken)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/google", new GoogleLoginRequest(idToken));
        if (!resp.IsSuccessStatusCode) return null;

        var auth = await resp.Content.ReadFromJsonAsync<AuthResponse>();
        if (auth != null) await PersistAsync(auth);
        return auth;
    }

    public async Task LogoutAsync()
    {
        await _storage.RemoveItemAsync(TokenKey);
        ((JwtAuthStateProvider)_auth).NotifyChanged();
    }

    private async Task PersistAsync(AuthResponse a)
    {
        await _storage.SetItemAsStringAsync(TokenKey, a.Token);
        ((JwtAuthStateProvider)_auth).NotifyChanged();
    }

    // ---- Income ----
    public async Task<List<MonthlyRecordDto>> GetIncomeAsync(int? year = null)
    {
        await AttachTokenAsync();
        var url = year.HasValue ? $"/api/income?year={year}" : "/api/income";
        return await _http.GetFromJsonAsync<List<MonthlyRecordDto>>(url) ?? new();
    }

    public async Task<MonthlyRecordDto?> SaveIncomeAsync(MonthlyRecordRequest r)
    {
        await AttachTokenAsync();
        var resp = await _http.PostAsJsonAsync("/api/income", r);
        return resp.IsSuccessStatusCode
            ? await resp.Content.ReadFromJsonAsync<MonthlyRecordDto>()
            : null;
    }

    // ---- Expenses ----
    public async Task<List<ExpenseDto>> GetExpensesAsync(int? year = null, int? month = null)
    {
        await AttachTokenAsync();

        var q = new List<string>();
        if (year.HasValue) q.Add($"year={year}");
        if (month.HasValue) q.Add($"month={month}");

        var url = "/api/expenses" + (q.Count > 0 ? "?" + string.Join("&", q) : "");
        return await _http.GetFromJsonAsync<List<ExpenseDto>>(url) ?? new();
    }

    public async Task<ExpenseDto?> CreateExpenseAsync(CreateExpenseRequest r)
    {
        await AttachTokenAsync();

        var resp = await _http.PostAsJsonAsync("/api/expenses", r);
        return resp.IsSuccessStatusCode
            ? await resp.Content.ReadFromJsonAsync<ExpenseDto>()
            : null;
    }

    public async Task DeleteExpenseAsync(Guid id)
    {
        await AttachTokenAsync();
        await _http.DeleteAsync($"/api/expenses/{id}");
    }

    // ---- Slips ----
    public async Task<List<SlipDto>> GetSlipsAsync()
    {
        await AttachTokenAsync();
        return await _http.GetFromJsonAsync<List<SlipDto>>("/api/slips") ?? new();
    }

    public async Task<ExpenseDto?> ScanSlipAsync(Stream stream, string fileName, string contentType)
    {
        await AttachTokenAsync();

        using var content = new MultipartFormDataContent();
        var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        content.Add(fileContent, "file", fileName);

        var resp = await _http.PostAsync("/api/slips/scan", content);
        return resp.IsSuccessStatusCode
            ? await resp.Content.ReadFromJsonAsync<ExpenseDto>()
            : null;
    }

    public async Task<SlipDto?> UploadSlipAsync(Stream stream, string fileName, string contentType)
    {
        await AttachTokenAsync();

        using var content = new MultipartFormDataContent();
        var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        content.Add(fileContent, "file", fileName);

        var resp = await _http.PostAsync("/api/slips", content);
        return resp.IsSuccessStatusCode
            ? await resp.Content.ReadFromJsonAsync<SlipDto>()
            : null;
    }

    // ---- Tax ----
    public async Task<TaxSummaryDto?> GetTaxSummaryAsync(int year)
    {
        await AttachTokenAsync();
        return await _http.GetFromJsonAsync<TaxSummaryDto>($"/api/tax/summary/{year}");
    }
}