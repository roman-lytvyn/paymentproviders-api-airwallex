using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Authentication method.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethod
{
    /// <summary>EMV data.</summary>
    [JsonProperty("emv")]
    public PaymentIntentsConfirmRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethodEmv? Emv { get; set; }

    /// <summary>3D-Secure authentication data.</summary>
    [JsonProperty("three_ds")]
    public PaymentIntentsConfirmRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethodThreeDs? ThreeDs { get; set; }

    /// <summary>The authentication method type. One of <c>emv</c> or <c>three_ds</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
