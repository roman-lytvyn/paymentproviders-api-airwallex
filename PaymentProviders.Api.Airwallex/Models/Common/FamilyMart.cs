using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Family Mart information.</summary>
public class FamilyMart
{
    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }

    /// <summary>Phone number of the shopper.</summary>
    [JsonProperty("shopper_phone")]
    public string? ShopperPhone { get; set; }
}
