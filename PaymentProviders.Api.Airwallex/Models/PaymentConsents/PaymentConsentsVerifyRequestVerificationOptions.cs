using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional information needed to verify a Payment Consent.</summary>
public class PaymentConsentsVerifyRequestVerificationOptions
{
    /// <summary>Apple pay information for verifying Payment Consent.</summary>
    [JsonProperty("applepay")]
    public PaymentConsentsVerifyRequestVerificationOptionsApplepay? Applepay { get; set; }

    /// <summary>Card information for verifying Payment Consent.</summary>
    [JsonProperty("card")]
    public PaymentConsentsVerifyRequestVerificationOptionsCard? Card { get; set; }

    /// <summary>Google pay information for verifying Payment Consent.</summary>
    [JsonProperty("googlepay")]
    public PaymentConsentsVerifyRequestVerificationOptionsGooglepay? Googlepay { get; set; }

    /// <summary>WeChat Pay information for verifying Payment Consent.</summary>
    [JsonProperty("wechatpay")]
    public PaymentConsentsVerifyRequestVerificationOptionsWechatpay? Wechatpay { get; set; }
}
