using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Options for Payment Method.</summary>
public class PaymentIntentsCreateRequestPaymentMethodOptions
{
    /// <summary>The Payment Method options for card.</summary>
    [JsonProperty("card")]
    public PaymentIntentsCreateRequestPaymentMethodOptionsCard? Card { get; set; }

    /// <summary>The Payment Method options for wechatpay.</summary>
    [JsonProperty("wechatpay")]
    public PaymentIntentsCreateRequestPaymentMethodOptionsWechatpay? Wechatpay { get; set; }
}
