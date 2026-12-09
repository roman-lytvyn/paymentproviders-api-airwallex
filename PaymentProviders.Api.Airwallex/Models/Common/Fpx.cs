using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>FPX information.</summary>
public class Fpx
{
    /// <summary>The name of the bank.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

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
