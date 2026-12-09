using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The Payment Method options for card.</summary>
public class CardOption
{
    /// <summary>The authorization type of the card payment. One of <c>final_auth</c>, <c>pre_auth</c>. Default to <c>final_auth</c>. Currently only available when <c>brand</c> is <c>visa</c> or <c>mastercard</c>.</summary>
    [JsonProperty("authorization_type")]
    public string? AuthorizationType { get; set; }

    /// <summary>Specifies whether the funds should be requested automatically after the payment is authorized. Default to <c>true</c>.</summary>
    [JsonProperty("auto_capture")]
    public bool? AutoCapture { get; set; }
}
