using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Authentication method.</summary>
public class PaymentConsentsVerifyRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethod
{
    /// <summary>EMV data.</summary>
    [JsonProperty("emv")]
    public PaymentConsentsVerifyRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethodEmv? Emv { get; set; }

    /// <summary>3D-Secure authentication data.</summary>
    [JsonProperty("three_ds")]
    public PaymentConsentsVerifyRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethodThreeDs? ThreeDs { get; set; }

    /// <summary>The authentication method type. One of <c>emv</c> or <c>three_ds</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
