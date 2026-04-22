namespace TaxApp.Domain.Entities;

public class Slip
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public bool Processed { get; set; }

    // OCR extracted data (raw)
    public decimal? ExtractedAmount { get; set; }
    public DateTime? ExtractedDate { get; set; }
    public string? ExtractedVendor { get; set; }
    public string? RawOcrText { get; set; }

    public User? User { get; set; }
    public Expense? Expense { get; set; }
}
