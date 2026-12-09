using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationConfirmPaymentIntent
{
    /// <summary>The payment intent that has been confirmed.</summary>
    [JsonProperty("payment_intent")]
    public SimulationPaymentIntentInfo? PaymentIntent { get; set; }

    /// <summary>Terminal unique identifier.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }
}
