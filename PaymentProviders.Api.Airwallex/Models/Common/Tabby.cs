using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Tabby information.</summary>
public class Tabby
{
    /// <summary>The ISO 639-1 alpha-2 language code.</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>The email of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }

    /// <summary>The phone of the shopper.</summary>
    [JsonProperty("shopper_phone")]
    public string? ShopperPhone { get; set; }
}
