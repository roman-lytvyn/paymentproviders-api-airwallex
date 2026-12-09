using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PaymentIntentsCreateRequestAdditionalInfoCustomerActivityDataPurchaseSummariesItem
{
    /// <summary>The currency of successful purchase volume in 3-letter ISO 4217 currency code. Please refer to supported currencies.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The date on which the customer completed their first purchase in the merchant's system with the specified payment method type.</summary>
    [JsonProperty("first_successful_purchase_date")]
    public string? FirstSuccessfulPurchaseDate { get; set; }

    /// <summary>The date on which the customer completed their last purchase in the merchant's system with the specified payment method type.</summary>
    [JsonProperty("last_successful_purchase_date")]
    public string? LastSuccessfulPurchaseDate { get; set; }

    /// <summary>Payment method type, one of <c>affirm</c>, <c>afterpay</c>, <c>atome</c>, <c>klarna</c>, and <c>other</c>.</summary>
    [JsonProperty("payment_method_type")]
    public string? PaymentMethodType { get; set; }

    /// <summary>Total volume of successful purchases. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("successful_purchase_amount")]
    public decimal? SuccessfulPurchaseAmount { get; set; }

    /// <summary>Total number of successful purchases.</summary>
    [JsonProperty("successful_purchase_count")]
    public long? SuccessfulPurchaseCount { get; set; }
}
