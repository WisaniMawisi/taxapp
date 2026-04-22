using TaxApp.Shared.DTOs;

namespace TaxApp.Application.Interfaces;

public interface IOcrService
{
    Task<OcrResultDto> ExtractAsync(Stream imageStream, string contentType, CancellationToken ct = default);
}
