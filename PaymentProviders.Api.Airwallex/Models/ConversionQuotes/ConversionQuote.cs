using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ConversionQuote
{
    /// <summary>The conversion rate from the merchant currency to the shopper currency.</summary>
    [JsonProperty("conversion_rate")]
    public decimal? ConversionRate { get; set; }

    /// <summary>Time at which this Conversion Quote was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Time at which this Conversion Quote expires.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>Unique identifier of the Conversion Quote.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The currency used by the merchant for pricing or payment (3-letter ISO 4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("merchant_currency")]
    public string? MerchantCurrency { get; set; }

    /// <summary>The currency that the shopper prefers to use (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("shopper_currency")]
    public string? ShopperCurrency { get; set; }

    /// <summary>Status of the Conversion Quote - CREATED: The conversion quote has been created and is valid for use. - EXPIRED: The conversion quote has expired.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The period for which the conversion quote remains valid. One of <c>HR_1</c>, <c>HR_24</c>.</summary>
    [JsonProperty("validity_period")]
    public string? ValidityPeriod { get; set; }
}
