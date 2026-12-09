using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>WeChat Pay information for verifying Payment Consent.</summary>
public class PaymentConsentsVerifyRequestVerificationOptionsWechatpay
{
    /// <summary>Indicates the currency of subsequent Payment Intent that will be processed with this Payment Consent. Please refer to supported currencies.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
