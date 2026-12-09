using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The Payment Method to use for the Payment Intent. If unfilled, the default payment method set on the terminal will be used.</summary>
public class TerminalsProcessPaymentIntentRequestPaymentMethod
{
    /// <summary>Type of the Payment Method (e.g. card_present, pay_now, wechatpay).</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
