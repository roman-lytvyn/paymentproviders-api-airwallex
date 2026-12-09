using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Merchant Description.</summary>
public class SimulatedIssuingNotifyThreedsRequestMerchantInfo
{
    /// <summary>Acquirer unique identifier.</summary>
    [JsonProperty("acquirer_id")]
    public string? AcquirerId { get; set; }

    /// <summary>Merchant Category Code.</summary>
    [JsonProperty("merchant_category_code")]
    public string? MerchantCategoryCode { get; set; }

    /// <summary>Merchant Country Code.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("merchant_country_code")]
    public string? MerchantCountryCode { get; set; }

    /// <summary>Merchant unique identifier.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>Merchant Name.</summary>
    [JsonProperty("merchant_name")]
    public string? MerchantName { get; set; }

    /// <summary>Merchant URL.</summary>
    [JsonProperty("merchant_url")]
    public string? MerchantUrl { get; set; }
}
