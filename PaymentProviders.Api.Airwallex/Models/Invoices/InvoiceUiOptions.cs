using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>UI configuration for the digital invoice page.</summary>
public class InvoiceUiOptions
{
    /// <summary>ID of the theme to apply to this invoice, overriding the theme configured for its legal entity.</summary>
    [JsonProperty("theme_id")]
    public string? ThemeId { get; set; }
}
