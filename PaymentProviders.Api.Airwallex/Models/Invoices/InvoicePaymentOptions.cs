using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payment settings of this Invoice. Only applicable if collection_method is <c>CHARGE_ON_CHECKOUT</c>.</summary>
public class InvoicePaymentOptions
{
    /// <summary>Settings for saving this payment method for future use.</summary>
    [JsonProperty("payment_method_save")]
    public InvoicePaymentMethodSave? PaymentMethodSave { get; set; }

    /// <summary>Specify which payment methods to display on the digital invoice page and set their display order. Only methods supported for the specified currency and the customer's country code will appear on the digital invoice page.</summary>
    [JsonProperty("payment_method_types")]
    public List<string>? PaymentMethodTypes { get; set; }
}
