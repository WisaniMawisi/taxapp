using TaxApp.Shared.DTOs;

namespace TaxApp.Application.Interfaces;

public interface IIncomeService
{
    Task<MonthlyRecordDto> UpsertAsync(Guid userId, MonthlyRecordRequest request, CancellationToken ct = default);
    Task<List<MonthlyRecordDto>> GetAllAsync(Guid userId, int? year = null, CancellationToken ct = default);
    Task<MonthlyRecordDto?> GetAsync(Guid userId, int year, int month, CancellationToken ct = default);
    Task DeleteAsync(Guid userId, Guid recordId, CancellationToken ct = default);
}

public interface IExpenseService
{
    Task<ExpenseDto> CreateAsync(Guid userId, CreateExpenseRequest request, CancellationToken ct = default);
    Task<ExpenseDto> UpdateAsync(Guid userId, Guid expenseId, UpdateExpenseRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid userId, Guid expenseId, CancellationToken ct = default);
    Task<List<ExpenseDto>> GetAllAsync(Guid userId, int? year = null, int? month = null, CancellationToken ct = default);
    Task<ExpenseDto?> GetAsync(Guid userId, Guid expenseId, CancellationToken ct = default);
}

public interface ISlipService
{
    Task<SlipDto> UploadAsync(Guid userId, Stream stream, string originalFileName, string contentType, CancellationToken ct = default);
    Task<SlipDto> ProcessOcrAsync(Guid userId, Guid slipId, CancellationToken ct = default);
    Task<ExpenseDto> ScanAndCreateExpenseAsync(Guid userId, Stream stream, string originalFileName, string contentType, CancellationToken ct = default);
    Task<List<SlipDto>> GetAllAsync(Guid userId, CancellationToken ct = default);
    Task<SlipDto?> GetAsync(Guid userId, Guid slipId, CancellationToken ct = default);
    Task<(Stream stream, string contentType, string fileName)> DownloadAsync(Guid userId, Guid slipId, CancellationToken ct = default);
}

public interface ITaxService
{
    Task<TaxSummaryDto> GetAnnualSummaryAsync(Guid userId, int year, CancellationToken ct = default);
    decimal CalculateAnnualTax(decimal taxableIncome);
    decimal CalculateMonthlyEstimate(decimal monthlyIncome);
}
