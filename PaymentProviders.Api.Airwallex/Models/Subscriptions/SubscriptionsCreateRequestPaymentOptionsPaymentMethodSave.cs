using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Settings that control whether and how a payment method provided by a customer while paying a subscription invoice is saved for future use. Only applicable when the Subscription uses the <c>AUTO_CHARGE</c> collection method. When not provided, defaults to <c>mode=ENABLED</c> and <c>next_triggered_by=MERCHANT</c>.</summary>
public class SubscriptionsCreateRequestPaymentOptionsPaymentMethodSave
{
    /// <summary>Controls whether the payment method can be saved for future use. Possible values: <c>ENABLED</c>, <c>DISABLED</c>, or <c>COLLECT_CONSENT</c>. - <c>ENABLED</c>: The payment method will be saved for future use. - <c>DISABLED</c>: The payment method will not be saved. - <c>COLLECT_CONSENT</c>: The invoice UI asks the customer whether they want to save the payment method. Only applicable to cards.</summary>
    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <summary>Indicates who will use the saved payment source to trigger future payments. One of <c>MERCHANT</c> or <c>CUSTOMER</c>. If <c>MERCHANT</c>, a Payment Source is created for future use. If <c>CUSTOMER</c>, the payment method is saved only with the payment provider.</summary>
    [JsonProperty("next_triggered_by")]
    public string? NextTriggeredBy { get; set; }
}
