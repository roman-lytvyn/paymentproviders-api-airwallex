using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>My Bank information.</summary>
public class Mybank
{
    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}
