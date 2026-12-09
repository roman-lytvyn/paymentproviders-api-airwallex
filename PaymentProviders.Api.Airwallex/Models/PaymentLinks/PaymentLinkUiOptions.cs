using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>UI configuration for the payment checkout page.</summary>
public class PaymentLinkUiOptions
{
    /// <summary>ID of the theme to apply to this payment link, overriding the theme configured for its account.</summary>
    [JsonProperty("theme_id")]
    public string? ThemeId { get; set; }
}
