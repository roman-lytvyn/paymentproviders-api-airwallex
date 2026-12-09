using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The Payment Method options for wechatpay.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodOptionsWechatpay
{
    /// <summary>Indicates whether funds split will be enabled for this WeChat Pay order.</summary>
    [JsonProperty("enable_funds_split")]
    public bool? EnableFundsSplit { get; set; }
}
