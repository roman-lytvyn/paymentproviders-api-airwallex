using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Card information. This must be provided.</summary>
public class PaymentMethodsUpdateRequestCard
{
    /// <summary>Billing information.</summary>
    [JsonProperty("billing")]
    public PaymentMethodsUpdateRequestCardBilling? Billing { get; set; }

    /// <summary>Two digit number representing the card’s expiration month.</summary>
    [JsonProperty("expiry_month")]
    public string? ExpiryMonth { get; set; }

    /// <summary>Four digit number representing the card’s expiration year.</summary>
    [JsonProperty("expiry_year")]
    public string? ExpiryYear { get; set; }
}
