namespace TaxApp.Shared.DTOs;

public record SlipDto(
    Guid Id,
    string OriginalFileName,
    string ContentType,
    DateTime UploadedAt,
    bool Processed,
    decimal? ExtractedAmount,
    DateTime? ExtractedDate,
    string? ExtractedVendor);

public record OcrResultDto(
    decimal? Amount,
    DateTime? Date,
    string? Vendor,
    string? RawText);
