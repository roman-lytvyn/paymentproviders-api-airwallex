using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The Payment Method options for Afterpay.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodOptionsAfterpay
{
    /// <summary>Whether the Payment Intent should be automatically captured after authorization. Defaults to <c>true</c>.</summary>
    [JsonProperty("auto_capture")]
    public bool? AutoCapture { get; set; }
}
