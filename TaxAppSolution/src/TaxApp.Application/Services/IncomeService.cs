using Microsoft.EntityFrameworkCore;
using TaxApp.Application.Interfaces;
using TaxApp.Domain.Entities;
using TaxApp.Shared.DTOs;

namespace TaxApp.Application.Services;

public class IncomeService : IIncomeService
{
    private readonly IAppDbContext _db;

    public IncomeService(IAppDbContext db) => _db = db;

    public async Task<MonthlyRecordDto> UpsertAsync(Guid userId, MonthlyRecordRequest request, CancellationToken ct = default)
    {
        if (request.Month < 1 || request.Month > 12)
            throw new ArgumentException("Month must be between 1 and 12");

        var existing = await _db.MonthlyRecords
            .FirstOrDefaultAsync(r => r.UserId == userId && r.Year == request.Year && r.Month == request.Month, ct);

        if (existing is null)
        {
            existing = new MonthlyRecord
            {
                UserId = userId,
                Month = request.Month,
                Year = request.Year,
                Income = request.Income,
                TaxPaid = request.TaxPaid
            };
            _db.MonthlyRecords.Add(existing);
        }
        else
        {
            existing.Income = request.Income;
            existing.TaxPaid = request.TaxPaid;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return new MonthlyRecordDto(existing.Id, existing.Month, existing.Year, existing.Income, existing.TaxPaid);
    }

    public async Task<List<MonthlyRecordDto>> GetAllAsync(Guid userId, int? year = null, CancellationToken ct = default)
    {
        var q = _db.MonthlyRecords.Where(r => r.UserId == userId);
        if (year.HasValue) q = q.Where(r => r.Year == year.Value);
        return await q
            .OrderBy(r => r.Year).ThenBy(r => r.Month)
            .Select(r => new MonthlyRecordDto(r.Id, r.Month, r.Year, r.Income, r.TaxPaid))
            .ToListAsync(ct);
    }

    public async Task<MonthlyRecordDto?> GetAsync(Guid userId, int year, int month, CancellationToken ct = default)
    {
        var r = await _db.MonthlyRecords
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Year == year && x.Month == month, ct);
        return r is null ? null : new MonthlyRecordDto(r.Id, r.Month, r.Year, r.Income, r.TaxPaid);
    }

    public async Task DeleteAsync(Guid userId, Guid recordId, CancellationToken ct = default)
    {
        var r = await _db.MonthlyRecords.FirstOrDefaultAsync(x => x.Id == recordId && x.UserId == userId, ct)
            ?? throw new KeyNotFoundException("Record not found");
        _db.MonthlyRecords.Remove(r);
        await _db.SaveChangesAsync(ct);
    }
}