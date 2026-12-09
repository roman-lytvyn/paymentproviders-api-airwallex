using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Airwallex Pay information.</summary>
public class AirwallexPay
{
    /// <summary>Name of the payer. Only returned for successful payments.</summary>
    [JsonProperty("payer_name")]
    public string? PayerName { get; set; }
}
