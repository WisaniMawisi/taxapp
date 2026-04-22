using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TaxApp.Application.Interfaces;
using TaxApp.Infrastructure.Configuration;
using TaxApp.Shared.DTOs;

/// <summary>
/// OCR implementation using Google Gemini Vision (generateContent REST API).
/// Sends image inline as base64 and asks the model to return structured JSON.
/// </summary>
public class GeminiOcrService : IOcrService
{
    private readonly HttpClient _http;
    private readonly GeminiSettings _settings;
    private readonly ILogger<GeminiOcrService> _logger;

    private const string Prompt = @"You are an OCR engine for purchase receipts/slips.
Read this receipt image and return ONLY a JSON object (no markdown, no commentary) with these keys:
{
  ""amount"": <number or null – the TOTAL amount paid>,
  ""date"": <ISO 8601 date string ""YYYY-MM-DD"" or null>,
  ""vendor"": <store/merchant name as string or null>,
  ""raw_text"": <full plain-text transcription of the receipt>
}
If a field is unreadable, use null. Never invent values.";

    public GeminiOcrService(HttpClient http, IOptions<GeminiSettings> settings, ILogger<GeminiOcrService> logger)
    {
        _http = http;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<OcrResultDto> ExtractAsync(Stream imageStream, string contentType, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            throw new InvalidOperationException("Gemini API key not configured (Gemini:ApiKey).");

        using var ms = new MemoryStream();
        await imageStream.CopyToAsync(ms, ct);
        var base64 = Convert.ToBase64String(ms.ToArray());

        var mimeType = NormalizeMime(contentType);

        var url = $"{_settings.Endpoint.TrimEnd('/')}/{_settings.Model}:generateContent?key={_settings.ApiKey}";

        var body = new
        {
            contents = new[]
            {
                new
                {
                    parts = new object[]
                    {
                        new { text = Prompt },
                        new { inline_data = new { mime_type = mimeType, data = base64 } }
                    }
                }
            },
            generationConfig = new { temperature = 0.1, response_mime_type = "application/json" }
        };

        using var resp = await _http.PostAsJsonAsync(url, body, ct);
        var json = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
        {
            _logger.LogError("Gemini OCR failed {Status}: {Body}", resp.StatusCode, json);
            throw new InvalidOperationException($"Gemini OCR failed: {resp.StatusCode}");
        }

        var text = ExtractTextFromResponse(json);
        return ParseOcrJson(text);
    }

    private static string NormalizeMime(string ct)
    {
        ct = (ct ?? "").ToLowerInvariant();
        return ct switch
        {
            "image/jpg" => "image/jpeg",
            "" => "image/jpeg",
            _ => ct
        };
    }

    private static string ExtractTextFromResponse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
            return "{}";
        var content = candidates[0].GetProperty("content");
        var parts = content.GetProperty("parts");
        return parts[0].GetProperty("text").GetString() ?? "{}";
    }

    private static OcrResultDto ParseOcrJson(string text)
    {
        text = Regex.Replace(text.Trim(), @"^```(?:json)?|```$", "", RegexOptions.Multiline).Trim();

        try
        {
            using var doc = JsonDocument.Parse(text);
            var r = doc.RootElement;

            decimal? amount = null;
            if (r.TryGetProperty("amount", out var a) && a.ValueKind != JsonValueKind.Null)
            {
                if (a.ValueKind == JsonValueKind.Number) amount = a.GetDecimal();
                else if (a.ValueKind == JsonValueKind.String &&
                         decimal.TryParse(a.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var pd))
                    amount = pd;
            }

            DateTime? date = null;
            if (r.TryGetProperty("date", out var d) && d.ValueKind == JsonValueKind.String &&
                DateTime.TryParse(d.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var pdate))
                date = pdate.ToUniversalTime();

            string? vendor = r.TryGetProperty("vendor", out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
            string? raw = r.TryGetProperty("raw_text", out var rt) && rt.ValueKind == JsonValueKind.String ? rt.GetString() : null;

            return new OcrResultDto(amount, date, vendor, raw);
        }
        catch
        {
            return new OcrResultDto(null, null, null, text);
        }
    }
}