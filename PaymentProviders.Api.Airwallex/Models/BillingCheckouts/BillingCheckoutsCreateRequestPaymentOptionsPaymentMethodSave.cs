using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Settings for saving this payment method for future use.</summary>
public class BillingCheckoutsCreateRequestPaymentOptionsPaymentMethodSave
{
    /// <summary>Controls whether the payment method can be saved for future use. Possible values: <c>ENABLED</c>, <c>DISABLED</c>, or <c>COLLECT_CONSENT</c>. <c>ENABLED</c>: The payment method will be saved for future use. <c>DISABLED</c>: The payment method will not be saved. <c>COLLECT_CONSENT</c>: The checkout UI asks the customer whether they want to save the payment method. Only applicable to cards.</summary>
    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <summary>Indicates who will use the saved payment source to trigger future payments. One of <c>MERCHANT</c> or <c>CUSTOMER</c>. If <c>MERCHANT</c>, a Payment Source is created for future use. If <c>CUSTOMER</c>, the payment method is saved only with the payment provider.</summary>
    [JsonProperty("next_triggered_by")]
    public string? NextTriggeredBy { get; set; }
}
