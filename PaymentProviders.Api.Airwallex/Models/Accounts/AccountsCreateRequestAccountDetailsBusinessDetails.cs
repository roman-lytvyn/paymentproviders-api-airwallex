using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>General information about the business, such as its name, address, and other relevant details.</summary>
public class AccountsCreateRequestAccountDetailsBusinessDetails
{
    /// <summary>The intended purpose of the account, such as product usage and monthly turnover.</summary>
    [JsonProperty("account_usage")]
    public AccountsCreateRequestAccountDetailsBusinessDetailsAccountUsage? AccountUsage { get; set; }

    /// <summary>Whether this account is set up as a trustee on behalf of a trust.</summary>
    [JsonProperty("as_trustee")]
    public bool? AsTrustee { get; set; }

    /// <summary>Reference to uploaded files of business documentation. (For file upload instructions, refer to 'File Service API'.).</summary>
    [JsonProperty("attachments")]
    public AccountsCreateRequestAccountDetailsBusinessDetailsAttachments? Attachments { get; set; }

    /// <summary>Address where the business operates and conducts its activities.</summary>
    [JsonProperty("business_address")]
    public AccountsCreateRequestAccountDetailsBusinessDetailsBusinessAddress? BusinessAddress { get; set; }

    /// <summary>Local business registration number i.e. an official signal of identification for the business.</summary>
    [JsonProperty("business_identifiers")]
    public List<AccountsCreateRequestAccountDetailsBusinessDetailsBusinessIdentifiersItem>? BusinessIdentifiers { get; set; }

    /// <summary>The official legal name of the business as registered with the relevant government authority.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>The official legal name of the business as registered with the relevant government authority. (in ASCII characters only, e.g. romanization of non-Latin characters).</summary>
    [JsonProperty("business_name_english")]
    public string? BusinessNameEnglish { get; set; }

    /// <summary>Also known as a "doing business as" (DBA) name, refers to a name under which the business operates and conducts its activities, which may differ from its legal name.</summary>
    [JsonProperty("business_name_trading")]
    public string? BusinessNameTrading { get; set; }

    /// <summary>The date on which the business officially begins its operations in YYYY-MM-DD format.</summary>
    [JsonProperty("business_start_date")]
    public string? BusinessStartDate { get; set; }

    /// <summary>Type of business structure.</summary>
    /// <seealso cref="BusinessStructure"/>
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

    /// <summary>Indicate whether the business engages in the export of goods and/or services.</summary>
    [JsonProperty("exports_goods_or_services")]
    public bool? ExportsGoodsOrServices { get; set; }

    /// <summary>Business fax number.</summary>
    [JsonProperty("fax_number")]
    public string? FaxNumber { get; set; }

    /// <summary>Indicate whether the NZ business has a governing document (e.g. a constitution, charter, rules, or a shareholders' agreement). Leave null when undeclared (do not default to false).</summary>
    [JsonProperty("has_governing_document")]
    public bool? HasGoverningDocument { get; set; }

    /// <summary>Indicate whether the customer, close family member, or business partner holds public office.</summary>
    [JsonProperty("has_member_holding_public_office")]
    public bool? HasMemberHoldingPublicOffice { get; set; }

    /// <summary>Indicate whether any of the individuals hold their shares on behalf of a third party.</summary>
    [JsonProperty("has_nominee_shareholders")]
    public bool? HasNomineeShareholders { get; set; }

    /// <summary>Indicate whether the customer has been refused service from a financial institution due to ML/TF concerns.</summary>
    [JsonProperty("has_prior_financial_institution_refusal")]
    public bool? HasPriorFinancialInstitutionRefusal { get; set; }

    /// <summary>Indicate whether the business engages in domestic Ringgit borrowing.</summary>
    [JsonProperty("has_ringgit_borrowing")]
    public bool? HasRinggitBorrowing { get; set; }

    /// <summary>The code of the industry category most aligned with your business. Please navigate to the 'Supporting Services' &gt; 'Reference Data' &gt; 'Industry categories' section for an endpoint to pull a tree of categories.</summary>
    [JsonProperty("industry_category_code")]
    public string? IndustryCategoryCode { get; set; }

    /// <summary>Attestation of ownership structure without shareholders holding above 25% shares.</summary>
    [JsonProperty("no_shareholders_with_over_25percent")]
    public bool? NoShareholdersWithOver25percent { get; set; }

    /// <summary>The countries in which the business conducts its operations, such as selling products or services, or providing support to customers. Multiple country codes (2-letter ISO 3166-2 country code) may be provided.</summary>
    [JsonProperty("operating_country")]
    public List<string>? OperatingCountry { get; set; }

    /// <summary>Address where the business is registered.</summary>
    [JsonProperty("registration_address")]
    public AccountsCreateRequestAccountDetailsBusinessDetailsRegistrationAddress? RegistrationAddress { get; set; }

    /// <summary>Address where the business is registered. (in ASCII characters only, e.g. romanization of non-Latin characters).</summary>
    [JsonProperty("registration_address_english")]
    public AccountsCreateRequestAccountDetailsBusinessDetailsRegistrationAddressEnglish? RegistrationAddressEnglish { get; set; }

    /// <summary>The state where the business incorporated, different from registration state. (2-letter ISO 3166-2 state code).</summary>
    [JsonProperty("state_of_incorporation")]
    public string? StateOfIncorporation { get; set; }

    /// <summary>Websites associated with the business, such as its official website, social media pages, or other online profiles.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
