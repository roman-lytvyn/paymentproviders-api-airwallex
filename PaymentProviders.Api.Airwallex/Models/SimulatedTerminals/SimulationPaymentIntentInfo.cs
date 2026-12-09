using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The payment intent that has been confirmed.</summary>
public class SimulationPaymentIntentInfo
{
    /// <summary>The unique identifier of the payment intent.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The status of the payment intent.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
