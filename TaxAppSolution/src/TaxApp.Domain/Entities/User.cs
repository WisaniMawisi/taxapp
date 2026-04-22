namespace TaxApp.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;

    // Null for Google-only accounts
    public string? PasswordHash { get; set; }

    // Google OAuth subject (sub claim) – null for email/password accounts
    public string? GoogleId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MonthlyRecord> MonthlyRecords { get; set; } = new List<MonthlyRecord>();
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public ICollection<Slip> Slips { get; set; } = new List<Slip>();
}
