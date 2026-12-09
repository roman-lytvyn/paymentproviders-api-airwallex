using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>i DEAL information.</summary>
public class Ideal
{
    /// <summary>The name of the bank.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}
