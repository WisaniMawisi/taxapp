namespace TaxApp.Infrastructure.Configuration;

public class GeminiSettings
{
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "gemini-2.0-flash"; // fast & cheap vision model
    public string Endpoint { get; set; } = "https://generativelanguage.googleapis.com/v1beta/models";
}

public class JwtSettings
{
    public string Issuer { get; set; } = "TaxApp";
    public string Audience { get; set; } = "TaxApp";
    public string Secret { get; set; } = string.Empty; // 32+ chars
    public int ExpiryHours { get; set; } = 24 * 7;
}

public class GoogleAuthSettings
{
    public string ClientId { get; set; } = string.Empty;
}