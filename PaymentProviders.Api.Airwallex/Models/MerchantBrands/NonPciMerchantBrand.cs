using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciMerchantBrand
{
    /// <summary>Unique identifier for the merchant brand.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>URL of the merchant brand logo image.</summary>
    [JsonProperty("logo_url")]
    public string? LogoUrl { get; set; }

    /// <summary>Current name of the merchant brand. Please note, this is subject to change at any time, please do not rely on it for business logic.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
