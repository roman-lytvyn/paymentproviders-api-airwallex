using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Seller details.</summary>
public class SellersCreateRequest
{
    /// <summary>Business address.</summary>
    [JsonProperty("address")]
    public SellersCreateRequestAddress? Address { get; set; }

    /// <summary>Business identification number.</summary>
    [JsonProperty("business_identification_number")]
    public string? BusinessIdentificationNumber { get; set; }

    /// <summary>Contact email.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Industry code.</summary>
    [JsonProperty("industry_code")]
    public string? IndustryCode { get; set; }

    /// <summary>Legal entity name.</summary>
    [JsonProperty("legal_entity_name")]
    public string? LegalEntityName { get; set; }

    /// <summary>Merchant category code.</summary>
    [JsonProperty("merchant_category_code")]
    public string? MerchantCategoryCode { get; set; }

    /// <summary>Phone number.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>Registration country code.</summary>
    [JsonProperty("registration_country")]
    public string? RegistrationCountry { get; set; }

    /// <summary>Registration date in YYYY-MM-DD format.</summary>
    [JsonProperty("registration_date")]
    public string? RegistrationDate { get; set; }

    /// <summary>Trading name.</summary>
    [JsonProperty("trading_name")]
    public string? TradingName { get; set; }

    /// <summary>List of websites.</summary>
    [JsonProperty("websites")]
    public List<SellersCreateRequestWebsitesItem>? Websites { get; set; }
}
