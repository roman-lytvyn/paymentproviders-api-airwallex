using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Authentication method.</summary>
public class PaymentIntentsCreateRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethod
{
    /// <summary>EMV data.</summary>
    [JsonProperty("emv")]
    public PaymentIntentsCreateRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethodEmv? Emv { get; set; }

    /// <summary>3D-Secure authentication data.</summary>
    [JsonProperty("three_ds")]
    public PaymentIntentsCreateRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethodThreeDs? ThreeDs { get; set; }

    /// <summary>The authentication method type. One of <c>emv</c> or <c>three_ds</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
