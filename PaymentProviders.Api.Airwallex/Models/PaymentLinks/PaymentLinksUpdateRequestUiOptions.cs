using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>UI configuration for the payment checkout page.</summary>
public class PaymentLinksUpdateRequestUiOptions
{
    /// <summary>ID of the theme to apply to this payment link, overriding the theme configured for its account. You can find the theme ID in the Airwallex web app under Settings &gt; Themes.</summary>
    [JsonProperty("theme_id")]
    public string? ThemeId { get; set; }
}
