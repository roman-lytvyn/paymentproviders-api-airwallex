using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Options for Payment Method.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodOptions
{
    /// <summary>The Payment Method options for Afterpay.</summary>
    [JsonProperty("afterpay")]
    public PaymentIntentsConfirmRequestPaymentMethodOptionsAfterpay? Afterpay { get; set; }

    /// <summary>The Payment Method options for card.</summary>
    [JsonProperty("card")]
    public PaymentIntentsConfirmRequestPaymentMethodOptionsCard? Card { get; set; }

    /// <summary>The Payment Method options for Klarna.</summary>
    [JsonProperty("klarna")]
    public PaymentIntentsConfirmRequestPaymentMethodOptionsKlarna? Klarna { get; set; }

    /// <summary>The Payment Method options for wechatpay.</summary>
    [JsonProperty("wechatpay")]
    public PaymentIntentsConfirmRequestPaymentMethodOptionsWechatpay? Wechatpay { get; set; }
}
