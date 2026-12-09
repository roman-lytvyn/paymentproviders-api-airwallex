using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Business details including the type of business, primary place of business, and industry type.</summary>
public class AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetails
{
    /// <summary>Reference to uploaded files of business documentation. (For file upload instructions, refer to 'File Service API'.).</summary>
    [JsonProperty("attachments")]
    public AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsAttachments? Attachments { get; set; }

    /// <summary>Local business registration number i.e. an official signal of identification for the business.</summary>
    [JsonProperty("business_identifiers")]
    public List<AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessIdentifiersItem>? BusinessIdentifiers { get; set; }

    /// <summary>The official legal name of the business as registered with the relevant government authority..</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>The official legal name of the business as registered with the relevant government authority. (in ASCII characters only, e.g. romanization of non-Latin characters).</summary>
    [JsonProperty("business_name_english")]
    public string? BusinessNameEnglish { get; set; }

    /// <summary>Details identifying the related persons of the business.</summary>
    [JsonProperty("business_person_details")]
    public List<AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessPersonDetailsItem>? BusinessPersonDetails { get; set; }

    /// <summary>Type of business structure.</summary>
    /// <seealso cref="AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessStructure"/>
    [JsonProperty("business_structure")]
    public string? BusinessStructure { get; set; }

    /// <summary>Primary business phone number.</summary>
    [JsonProperty("contact_number")]
    public string? ContactNumber { get; set; }

    /// <summary>Free text description of goods or services. Max length is 500 characters.</summary>
    [JsonProperty("description_of_goods_or_services")]
    public string? DescriptionOfGoodsOrServices { get; set; }

    /// <summary>Free text description of business activities conducted in high-risk countries if any. Max length is 500 characters.</summary>
    [JsonProperty("explanation_for_high_risk_countries_exposure")]
    public string? ExplanationForHighRiskCountriesExposure { get; set; }

    /// <summary>The code of the industry category most aligned with your business. Please navigate to the 'Supporting Services' &gt; 'Reference Data' &gt; 'Industry categories' section for an endpoint to pull a tree of categories.</summary>
    [JsonProperty("industry_category_code")]
    public string? IndustryCategoryCode { get; set; }

    /// <summary>The countries in which the business conducts its operations, such as selling products or services, or providing support to customers. Multiple country codes (2-letter ISO 3166-2 country code) may be provided.</summary>
    [JsonProperty("operating_country")]
    public List<string>? OperatingCountry { get; set; }

    /// <summary>Address where the business is registered.</summary>
    [JsonProperty("registration_address")]
    public AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsRegistrationAddress? RegistrationAddress { get; set; }

    /// <summary>Address where the business is registered. (in ASCII characters only, e.g. romanization of non-Latin characters).</summary>
    [JsonProperty("registration_address_english")]
    public AccountsCreateRequestAccountDetailsTrusteeDetailsBusinessDetailsRegistrationAddressEnglish? RegistrationAddressEnglish { get; set; }

    /// <summary>Websites associated with the business, such as its official website, social media pages, or other online profiles.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
