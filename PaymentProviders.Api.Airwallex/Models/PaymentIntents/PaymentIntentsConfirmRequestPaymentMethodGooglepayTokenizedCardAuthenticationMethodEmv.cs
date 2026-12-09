using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>EMV data.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodGooglepayTokenizedCardAuthenticationMethodEmv
{
    /// <summary>Output from the Secure Element.</summary>
    [JsonProperty("emv_data")]
    public string? EmvData { get; set; }

    /// <summary>The PIN encrypted using the bank’s key.</summary>
    [JsonProperty("encrypted_pin_data")]
    public string? EncryptedPinData { get; set; }
}
