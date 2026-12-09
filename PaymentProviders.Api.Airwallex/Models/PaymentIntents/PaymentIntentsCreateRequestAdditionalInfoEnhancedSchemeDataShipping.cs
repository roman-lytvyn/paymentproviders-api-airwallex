using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Shipping information.</summary>
public class PaymentIntentsCreateRequestAdditionalInfoEnhancedSchemeDataShipping
{
    /// <summary>Shipping address.</summary>
    [JsonProperty("address")]
    public PaymentIntentsCreateRequestAdditionalInfoEnhancedSchemeDataShippingAddress? Address { get; set; }

    /// <summary>The date the goods were shipped to the destination, in YYYY-MM-DD format.</summary>
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>Shipping fee amount. This amount must be expressed in the same currency as the transaction amount.</summary>
    [JsonProperty("fee_amount")]
    public decimal? FeeAmount { get; set; }

    /// <summary>The postcode of the location the goods are being shipped from. Maximum of 10 characters.</summary>
    [JsonProperty("from_postcode")]
    public string? FromPostcode { get; set; }
}
