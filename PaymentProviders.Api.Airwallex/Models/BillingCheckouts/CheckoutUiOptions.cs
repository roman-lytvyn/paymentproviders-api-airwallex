using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>UI configuration for the hosted checkout page.</summary>
public class CheckoutUiOptions
{
    /// <summary>ID of the theme to apply to this billing checkout, overriding the theme configured for its legal entity.</summary>
    [JsonProperty("theme_id")]
    public string? ThemeId { get; set; }
}
