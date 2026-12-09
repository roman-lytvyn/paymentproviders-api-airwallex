using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Structured merchant information for nested-flow transfers.</summary>
public class ConnectedAccountTransfersCreateRequestAdditionalInfoMerchantData
{
    /// <summary>The merchant's official legal name.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>The date when the merchant's business was registered, in <c>YYYY-MM-DD</c> format. For example, <c>2025-03-15</c>.</summary>
    [JsonProperty("business_registration_date")]
    public string? BusinessRegistrationDate { get; set; }

    /// <summary>The merchant's Business Registration Number (BRN) or equivalent identifier.</summary>
    [JsonProperty("business_registration_number")]
    public string? BusinessRegistrationNumber { get; set; }

    /// <summary>The merchant's trading or DBA (doing business as) name.</summary>
    [JsonProperty("business_trading_name")]
    public string? BusinessTradingName { get; set; }

    /// <summary>The merchant's industry category code.</summary>
    [JsonProperty("industry_category_code")]
    public string? IndustryCategoryCode { get; set; }

    /// <summary>The merchant's unique identifier on the platform.</summary>
    [JsonProperty("merchant_identifier")]
    public string? MerchantIdentifier { get; set; }

    /// <summary>The merchant's country of registration in ISO 3166-1 alpha-2 format. For example, <c>CN</c> or <c>HK</c>.</summary>
    [JsonProperty("registration_country")]
    public string? RegistrationCountry { get; set; }

    /// <summary>The merchant's store URL(s).</summary>
    [JsonProperty("store_urls")]
    public List<string>? StoreUrls { get; set; }
}
