using TaxApp.Shared.DTOs;

namespace TaxApp.MAUI.Services;

public class UploadService
{
    private readonly ApiService _api;
    public UploadService(ApiService api) => _api = api;

    public async Task<ExpenseDto?> ScanAsync(FileResult photo)
    {
        await using var stream = await photo.OpenReadAsync();
        var ct = string.IsNullOrWhiteSpace(photo.ContentType) ? "image/jpeg" : photo.ContentType;
        return await _api.ScanSlipAsync(stream, photo.FileName, ct);
    }
}
