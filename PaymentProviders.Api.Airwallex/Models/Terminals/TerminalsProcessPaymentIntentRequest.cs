using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class TerminalsProcessPaymentIntentRequest
{
    /// <summary>Unique identifier of Payment Intent.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }

    /// <summary>The Payment Method to use for the Payment Intent. If unfilled, the default payment method set on the terminal will be used.</summary>
    [JsonProperty("payment_method")]
    public TerminalsProcessPaymentIntentRequestPaymentMethod? PaymentMethod { get; set; }

    /// <summary>Options for Payment Method.</summary>
    [JsonProperty("payment_method_options")]
    public TerminalsProcessPaymentIntentRequestPaymentMethodOptions? PaymentMethodOptions { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
