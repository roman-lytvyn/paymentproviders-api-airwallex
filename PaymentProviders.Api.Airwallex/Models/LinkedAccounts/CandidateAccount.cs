using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CandidateAccount
{
    /// <summary>The unique identifier of the candidate account.</summary>
    [JsonProperty("account_identity")]
    public string? AccountIdentity { get; set; }

    /// <summary>Two-letter ISO 3166-2 country code.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("bank_country_code")]
    public string? BankCountryCode { get; set; }

    /// <summary>Three-letter ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Type of entity which owns this external bank account.</summary>
    /// <seealso cref="CandidateAccountEntityType"/>
    [JsonProperty("entity_type")]
    public string? EntityType { get; set; }

    /// <summary>The financial institution name of the candidate account.</summary>
    [JsonProperty("financial_institution_name")]
    public string? FinancialInstitutionName { get; set; }

    /// <summary>International Bank Account Number.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>The name of the candidate account.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The number of the candidate account.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Sort code.</summary>
    [JsonProperty("sort_code")]
    public string? SortCode { get; set; }

    /// <summary>The verification type for your external account.</summary>
    /// <seealso cref="CandidateAccountType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
