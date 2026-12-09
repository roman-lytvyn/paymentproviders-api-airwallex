using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class ConversionQuotesCreateRequest
{
    /// <summary>The currency used by the merchant for pricing or payment (3-letter ISO 4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("merchant_currency")]
    public string? MerchantCurrency { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The currency that the shopper prefers to use (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("shopper_currency")]
    public string? ShopperCurrency { get; set; }

    /// <summary>The period for which the conversion quote remains valid. If not specified, the default value is <c>HR_1</c>.</summary>
    /// <seealso cref="ConversionQuotesCreateRequestValidityPeriod"/>
    [JsonProperty("validity_period")]
    public string? ValidityPeriod { get; set; }
}
