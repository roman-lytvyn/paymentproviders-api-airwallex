using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The Payment Method options for card.</summary>
public class TerminalsProcessPaymentIntentRequestPaymentMethodOptionsCard
{
    /// <summary>The authorization type of the card payment. One of <c>final_auth</c>, <c>pre_auth</c>. Default to <c>final_auth</c>. Set it to <c>pre_auth</c> if you want to place a hold on your customer’s card for more than 7 days. Currently only available when the card brand is visa or mastercard. You must also set <c>auto_capture</c> to be <c>false</c> if you want to do pre-auth.</summary>
    [JsonProperty("authorization_type")]
    public string? AuthorizationType { get; set; }

    /// <summary>Specifies whether the funds should be requested automatically after the payment is authorized. Default to <c>true</c>. Set it to <c>false</c> if you want to capture the funds sometimes later.</summary>
    [JsonProperty("auto_capture")]
    public bool? AutoCapture { get; set; }
}
