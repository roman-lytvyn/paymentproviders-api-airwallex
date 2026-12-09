using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>3D-Secure authentication data.</summary>
public class PaymentConsentsVerifyRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethodThreeDs
{
    /// <summary>Electronic Commerce Indicator, as defined by 3-D Secure.</summary>
    [JsonProperty("eci_indicator")]
    public string? EciIndicator { get; set; }

    /// <summary>Online payment cryptogram, as defined by 3-D Secure.</summary>
    [JsonProperty("online_payment_cryptogram")]
    public string? OnlinePaymentCryptogram { get; set; }
}
