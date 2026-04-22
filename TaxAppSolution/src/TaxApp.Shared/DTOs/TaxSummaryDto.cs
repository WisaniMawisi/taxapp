namespace TaxApp.Shared.DTOs;

public record TaxSummaryDto(
    int Year,
    decimal TotalIncome,
    decimal TotalTaxPaid,
    decimal TotalExpenses,
    decimal TaxableIncome,
    decimal EstimatedAnnualTax,
    decimal RefundOrOwed, // positive = refund, negative = owed
    List<MonthlyRecordDto> Months);

public record MonthlyTaxEstimateDto(
    int Month,
    int Year,
    decimal Income,
    decimal EstimatedTax);
