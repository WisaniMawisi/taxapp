using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TaxApp.Application.Configuration;
using TaxApp.Application.Interfaces;
using TaxApp.Shared.DTOs;

namespace TaxApp.Application.Services;

public class TaxService : ITaxService
{
    private readonly IAppDbContext _db;
    private readonly TaxSettings _settings;

    public TaxService(IAppDbContext db, IOptions<TaxSettings> settings)
    {
        _db = db;
        _settings = settings.Value;
    }

    public decimal CalculateAnnualTax(decimal taxableIncome)
    {
        if (taxableIncome <= 0) return 0m;

        // Find the bracket where income falls: Over < income <= UpTo (UpTo=0 means infinity)
        var bracket = _settings.Brackets
            .OrderBy(b => b.Over)
            .FirstOrDefault(b => taxableIncome > b.Over && (b.UpTo == 0 || taxableIncome <= b.UpTo));

        if (bracket == null) return 0m;

        var tax = bracket.BaseTax + ((taxableIncome - bracket.Over) * bracket.RatePercent / 100m);
        tax -= _settings.PrimaryRebate;

        // If below threshold, no tax
        if (taxableIncome <= _settings.TaxThreshold) return 0m;

        return Math.Max(0m, Math.Round(tax, 2));
    }

    public decimal CalculateMonthlyEstimate(decimal monthlyIncome)
    {
        // Annualise then divide by 12
        var annual = monthlyIncome * 12m;
        return Math.Round(CalculateAnnualTax(annual) / 12m, 2);
    }

    public async Task<TaxSummaryDto> GetAnnualSummaryAsync(Guid userId, int year, CancellationToken ct = default)
    {
        var records = await _db.MonthlyRecords
            .Where(r => r.UserId == userId && r.Year == year)
            .OrderBy(r => r.Month)
            .ToListAsync(ct);

        var expenses = await _db.Expenses
            .Where(e => e.UserId == userId && e.Date.Year == year)
            .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;

        var totalIncome = records.Sum(r => r.Income);
        var totalTaxPaid = records.Sum(r => r.TaxPaid);

        // Simplified: expenses (deductible) reduce taxable income
        var taxableIncome = Math.Max(0m, totalIncome - expenses);
        var estimatedAnnualTax = CalculateAnnualTax(taxableIncome);
        var refundOrOwed = totalTaxPaid - estimatedAnnualTax;

        var monthsDto = records.Select(r => new MonthlyRecordDto(
            r.Id, r.Month, r.Year, r.Income, r.TaxPaid)).ToList();

        return new TaxSummaryDto(
            year,
            totalIncome,
            totalTaxPaid,
            expenses,
            taxableIncome,
            estimatedAnnualTax,
            refundOrOwed,
            monthsDto);
    }
}