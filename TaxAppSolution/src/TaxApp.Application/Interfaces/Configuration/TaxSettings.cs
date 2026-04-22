namespace TaxApp.Application.Configuration;

/// <summary>
/// Tax bracket configuration. Defaults (in appsettings.json) match
/// South Africa SARS PAYE 2024/2025 brackets but everything is configurable.
/// </summary>
public class TaxSettings
{
    public string Country { get; set; } = "ZA";
    public string Currency { get; set; } = "ZAR";
    public List<TaxBracket> Brackets { get; set; } = new();

    /// <summary>Primary annual tax rebate (SA-style). Set to 0 if not applicable.</summary>
    public decimal PrimaryRebate { get; set; }

    /// <summary>Annual tax threshold below which no tax is due (after rebate).</summary>
    public decimal TaxThreshold { get; set; }
}

public class TaxBracket
{
    public decimal UpTo { get; set; } // annual income upper bound (0 = infinity)
    public decimal BaseTax { get; set; }
    public decimal RatePercent { get; set; } // e.g. 18 means 18%
    public decimal Over { get; set; } // annual income lower bound of this bracket
}
