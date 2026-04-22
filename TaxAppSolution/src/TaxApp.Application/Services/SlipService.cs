using Microsoft.EntityFrameworkCore;
using TaxApp.Application.Interfaces;
using TaxApp.Domain.Entities;
using TaxApp.Shared.DTOs;

namespace TaxApp.Application.Services;

public class SlipService : ISlipService
{
    private readonly IAppDbContext _db;
    private readonly IFileStorageService _storage;
    private readonly IOcrService _ocr;

    public SlipService(IAppDbContext db, IFileStorageService storage, IOcrService ocr)
    {
        _db = db;
        _storage = storage;
        _ocr = ocr;
    }

    public async Task<SlipDto> UploadAsync(Guid userId, Stream stream, string originalFileName, string contentType, CancellationToken ct = default)
    {
        var path = await _storage.SaveAsync(stream, originalFileName, userId, ct);
        var slip = new Slip
        {
            UserId = userId,
            FilePath = path,
            OriginalFileName = originalFileName,
            ContentType = contentType,
            Processed = false
        };
        _db.Slips.Add(slip);
        await _db.SaveChangesAsync(ct);
        return ToDto(slip);
    }

    public async Task<SlipDto> ProcessOcrAsync(Guid userId, Guid slipId, CancellationToken ct = default)
    {
        var slip = await _db.Slips.FirstOrDefaultAsync(s => s.Id == slipId && s.UserId == userId, ct)
            ?? throw new KeyNotFoundException("Slip not found");

        await using var fs = await _storage.OpenReadAsync(slip.FilePath, ct);
        var result = await _ocr.ExtractAsync(fs, slip.ContentType, ct);

        slip.ExtractedAmount = result.Amount;
        slip.ExtractedDate = result.Date;
        slip.ExtractedVendor = result.Vendor;
        slip.RawOcrText = result.RawText;
        slip.Processed = true;
        await _db.SaveChangesAsync(ct);

        return ToDto(slip);
    }

    public async Task<ExpenseDto> ScanAndCreateExpenseAsync(Guid userId, Stream stream, string originalFileName, string contentType, CancellationToken ct = default)
    {
        var slipDto = await UploadAsync(userId, stream, originalFileName, contentType, ct);
        var processed = await ProcessOcrAsync(userId, slipDto.Id, ct);

        var expense = new Expense
        {
            UserId = userId,
            SlipId = processed.Id,
            Amount = processed.ExtractedAmount ?? 0m,
            Vendor = processed.ExtractedVendor,
            Date = processed.ExtractedDate ?? DateTime.UtcNow,
            Category = ExpenseCategory.Other,
            Source = ExpenseSource.Ocr
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync(ct);

        return new ExpenseDto(expense.Id, expense.Amount, expense.Category, expense.Vendor, expense.Notes, expense.Date, expense.Source, expense.SlipId);
    }

    public async Task<List<SlipDto>> GetAllAsync(Guid userId, CancellationToken ct = default) =>
        await _db.Slips.Where(s => s.UserId == userId)
            .OrderByDescending(s => s.UploadedAt)
            .Select(s => new SlipDto(s.Id, s.OriginalFileName, s.ContentType, s.UploadedAt, s.Processed,
                s.ExtractedAmount, s.ExtractedDate, s.ExtractedVendor))
            .ToListAsync(ct);

    public async Task<SlipDto?> GetAsync(Guid userId, Guid slipId, CancellationToken ct = default)
    {
        var s = await _db.Slips.FirstOrDefaultAsync(x => x.Id == slipId && x.UserId == userId, ct);
        return s is null ? null : ToDto(s);
    }

    public async Task<(Stream stream, string contentType, string fileName)> DownloadAsync(Guid userId, Guid slipId, CancellationToken ct = default)
    {
        var s = await _db.Slips.FirstOrDefaultAsync(x => x.Id == slipId && x.UserId == userId, ct)
            ?? throw new KeyNotFoundException("Slip not found");
        var stream = await _storage.OpenReadAsync(s.FilePath, ct);
        return (stream, s.ContentType, s.OriginalFileName);
    }

    private static SlipDto ToDto(Slip s) =>
        new(s.Id, s.OriginalFileName, s.ContentType, s.UploadedAt, s.Processed,
            s.ExtractedAmount, s.ExtractedDate, s.ExtractedVendor);
}