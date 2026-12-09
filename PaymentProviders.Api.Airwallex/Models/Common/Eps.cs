using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>EPS information.</summary>
public class Eps
{
    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}
