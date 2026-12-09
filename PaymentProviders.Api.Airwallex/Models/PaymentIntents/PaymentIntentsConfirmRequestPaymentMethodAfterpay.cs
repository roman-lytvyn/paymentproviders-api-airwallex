using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Afterpay information. This must be provided if <c>type</c> is set to <c>afterpay</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodAfterpay
{
    /// <summary>Billing information.</summary>
    [JsonProperty("billing")]
    public PaymentIntentsConfirmRequestPaymentMethodAfterpayBilling? Billing { get; set; }

    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }
}
