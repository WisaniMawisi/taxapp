using Microsoft.EntityFrameworkCore;
using TaxApp.Application.Interfaces;
using TaxApp.Domain.Entities;
using TaxApp.Shared.DTOs;

namespace TaxApp.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IAppDbContext _db;

    public ExpenseService(IAppDbContext db) => _db = db;

    public async Task<ExpenseDto> CreateAsync(Guid userId, CreateExpenseRequest r, CancellationToken ct = default)
    {
        var expense = new Expense
        {
            UserId = userId,
            Amount = r.Amount,
            Category = r.Category,
            Vendor = r.Vendor,
            Notes = r.Notes,
            Date = r.Date,
            SlipId = r.SlipId,
            Source = r.SlipId.HasValue ? ExpenseSource.Ocr : ExpenseSource.Manual
        };
        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync(ct);
        return ToDto(expense);
    }

    public async Task<ExpenseDto> UpdateAsync(Guid userId, Guid expenseId, UpdateExpenseRequest r, CancellationToken ct = default)
    {
        var e = await _db.Expenses.FirstOrDefaultAsync(x => x.Id == expenseId && x.UserId == userId, ct)
            ?? throw new KeyNotFoundException("Expense not found");
        e.Amount = r.Amount;
        e.Category = r.Category;
        e.Vendor = r.Vendor;
        e.Notes = r.Notes;
        e.Date = r.Date;
        await _db.SaveChangesAsync(ct);
        return ToDto(e);
    }

    public async Task DeleteAsync(Guid userId, Guid expenseId, CancellationToken ct = default)
    {
        var e = await _db.Expenses.FirstOrDefaultAsync(x => x.Id == expenseId && x.UserId == userId, ct)
            ?? throw new KeyNotFoundException("Expense not found");
        _db.Expenses.Remove(e);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<List<ExpenseDto>> GetAllAsync(Guid userId, int? year = null, int? month = null, CancellationToken ct = default)
    {
        var q = _db.Expenses.Where(x => x.UserId == userId);
        if (year.HasValue) q = q.Where(x => x.Date.Year == year.Value);
        if (month.HasValue) q = q.Where(x => x.Date.Month == month.Value);
        return await q.OrderByDescending(x => x.Date)
            .Select(x => new ExpenseDto(x.Id, x.Amount, x.Category, x.Vendor, x.Notes, x.Date, x.Source, x.SlipId))
            .ToListAsync(ct);
    }

    public async Task<ExpenseDto?> GetAsync(Guid userId, Guid expenseId, CancellationToken ct = default)
    {
        var e = await _db.Expenses.FirstOrDefaultAsync(x => x.Id == expenseId && x.UserId == userId, ct);
        return e is null ? null : ToDto(e);
    }

    private static ExpenseDto ToDto(Expense e) =>
        new(e.Id, e.Amount, e.Category, e.Vendor, e.Notes, e.Date, e.Source, e.SlipId);
}