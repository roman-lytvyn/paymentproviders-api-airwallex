using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GlobalAccountsCreateRequest
{
    /// <summary>For a specific local clearing system, this serves as the unique alternate identifier for a global account.</summary>
    [JsonProperty("alternate_account_identifiers")]
    public GlobalAccountsCreateRequestAlternateAccountIdentifiers? AlternateAccountIdentifiers { get; set; }

    /// <summary>Country of the global account (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Target currency that incoming funds will be converted to. Applicable only when Global Account country is ID. Supported currencies (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("deposit_conversion_currency")]
    public string? DepositConversionCurrency { get; set; }

    /// <summary>Nickname of the global account. Default: current account's business name.</summary>
    [JsonProperty("nick_name")]
    public string? NickName { get; set; }

    /// <summary>Unique request identifier.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Required features of the global account.</summary>
    [JsonProperty("required_features")]
    public List<GlobalAccountsCreateRequestRequiredFeaturesItem>? RequiredFeatures { get; set; }
}
