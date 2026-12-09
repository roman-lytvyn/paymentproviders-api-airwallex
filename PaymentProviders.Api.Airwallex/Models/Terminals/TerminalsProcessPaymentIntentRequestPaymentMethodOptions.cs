using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Options for Payment Method.</summary>
public class TerminalsProcessPaymentIntentRequestPaymentMethodOptions
{
    /// <summary>The Payment Method options for card.</summary>
    [JsonProperty("card")]
    public TerminalsProcessPaymentIntentRequestPaymentMethodOptionsCard? Card { get; set; }
}
