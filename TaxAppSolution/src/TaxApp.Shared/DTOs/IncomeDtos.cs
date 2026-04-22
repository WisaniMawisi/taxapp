namespace TaxApp.Shared.DTOs;

public class MonthlyRecordRequest
{
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal Income { get; set; }
    public decimal TaxPaid { get; set; }
}

public record MonthlyRecordDto(
    Guid Id,
    int Month,
    int Year,
    decimal Income,
    decimal TaxPaid);
