using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Atome information.</summary>
public class Atome
{
    /// <summary>Customer's mobile number, formatted in E.164 standard.</summary>
    [JsonProperty("shopper_phone")]
    public string? ShopperPhone { get; set; }
}
