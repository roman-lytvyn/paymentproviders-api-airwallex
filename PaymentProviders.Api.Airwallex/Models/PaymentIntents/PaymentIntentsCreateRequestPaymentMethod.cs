using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The payment method details to confirm the Payment Intent. The Payment Intent will be confirmed automatically when <c>payment_method</c> is set.</summary>
public class PaymentIntentsCreateRequestPaymentMethod
{
    /// <summary>Applepay information. This must be provided if <c>type</c> is set to <c>applepay</c>.</summary>
    [JsonProperty("applepay")]
    public PaymentIntentsCreateRequestPaymentMethodApplepay? Applepay { get; set; }

    /// <summary>Information required for online card transactions. This must be provided if <c>type</c> is set to <c>card</c>.</summary>
    [JsonProperty("card")]
    public PaymentIntentsCreateRequestPaymentMethodCard? Card { get; set; }

    /// <summary>Information required for card-present transactions. This must be provided if <c>type</c> is set to <c>card_present</c>.</summary>
    [JsonProperty("card_present")]
    public PaymentIntentsCreateRequestPaymentMethodCardPresent? CardPresent { get; set; }

    /// <summary>Googlepay information. This must be provided if <c>type</c> is set to <c>googlepay</c>.</summary>
    [JsonProperty("googlepay")]
    public PaymentIntentsCreateRequestPaymentMethodGooglepay? Googlepay { get; set; }

    /// <summary>The ID of the payment method. If this field is provided, you must also include either <c>payment_consent</c> or <c>triggered_by</c>. Requests that include <c>payment_method.id</c> without either of these fields are rejected with a <c>validation_error</c>.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Pay now information. This must be provided if <c>type</c> is set to <c>pay_now</c>.</summary>
    [JsonProperty("pay_now")]
    public PaymentIntentsCreateRequestPaymentMethodPayNow? PayNow { get; set; }

    /// <summary>Type of the Payment Method. One of <c>card</c>, <c>card_present</c>, <c>applepay</c>, <c>googlepay</c>, <c>wechatpay</c>, <c>pay_now</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Wechatpay information. This must be provided if <c>type</c> is set to <c>wechatpay</c>.</summary>
    [JsonProperty("wechatpay")]
    public PaymentIntentsCreateRequestPaymentMethodWechatpay? Wechatpay { get; set; }
}
