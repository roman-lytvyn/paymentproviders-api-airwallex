using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>UI configuration for the digital invoice page.</summary>
public class InvoicesUpdateRequestUiOptions
{
    /// <summary>ID of the theme to apply to this invoice, overriding the theme configured for its legal entity. You can find the theme ID in the Airwallex web app under Settings &gt; Themes.</summary>
    [JsonProperty("theme_id")]
    public string? ThemeId { get; set; }
}
