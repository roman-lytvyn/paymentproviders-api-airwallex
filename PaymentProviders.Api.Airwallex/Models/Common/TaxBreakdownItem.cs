using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class TaxBreakdownItem
{
    /// <summary>The display name of this tax component.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The amount of tax charged for this component.</summary>
    [JsonProperty("tax_amount")]
    public decimal? TaxAmount { get; set; }

    /// <summary>The tax percent applied for this component.</summary>
    [JsonProperty("tax_percent")]
    public decimal? TaxPercent { get; set; }

    /// <summary>The portion of the subtotal that this tax component applies to.</summary>
    [JsonProperty("taxable_amount")]
    public decimal? TaxableAmount { get; set; }
}
