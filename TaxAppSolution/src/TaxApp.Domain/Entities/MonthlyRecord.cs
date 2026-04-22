namespace TaxApp.Domain.Entities;

public class MonthlyRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public int Month { get; set; } // 1-12
    public int Year { get; set; }
    public decimal Income { get; set; }
    public decimal TaxPaid { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
}
