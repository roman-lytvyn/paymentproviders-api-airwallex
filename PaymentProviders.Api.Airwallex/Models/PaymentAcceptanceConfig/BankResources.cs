using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The resources provided to render your bank list.</summary>
public class BankResources
{
    /// <summary>URLs of the bank logos.</summary>
    [JsonProperty("logo_url")]
    public string? LogoUrl { get; set; }
}
