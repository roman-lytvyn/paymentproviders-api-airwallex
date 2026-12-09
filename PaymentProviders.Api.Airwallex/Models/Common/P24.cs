using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>P24 information.</summary>
public class P24
{
    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}
