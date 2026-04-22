namespace TaxApp.Domain.Entities;

public enum ExpenseCategory
{
    Transport = 0,
    Medical = 1,
    Education = 2,
    Business = 3,
    Other = 4
}

public enum ExpenseSource
{
    Manual = 0,
    Ocr = 1
}

public class Expense
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid? SlipId { get; set; }
    public decimal Amount { get; set; }
    public ExpenseCategory Category { get; set; } = ExpenseCategory.Other;
    public string? Vendor { get; set; }
    public string? Notes { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public ExpenseSource Source { get; set; } = ExpenseSource.Manual;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Slip? Slip { get; set; }
}
