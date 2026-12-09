using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class GlobalAccountClient
{
    /// <summary>Global account name.</summary>
    [JsonProperty("account_name")]
    public string? AccountName { get; set; }

    /// <summary>Global account number (fiat). For stablecoin global accounts this field is omitted, use stablecoin_address for the deposit wallet.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>Account type of the financial institution account.</summary>
    /// <seealso cref="GlobalAccountClientAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>For a specific local clearing system, this serves as the unique alternate identifier for a global account.</summary>
    [JsonProperty("alternate_account_identifiers")]
    public AlternateAccountIdentifiers? AlternateAccountIdentifiers { get; set; }

    /// <summary>Global Account closure reason.</summary>
    [JsonProperty("close_reason")]
    public string? CloseReason { get; set; }

    /// <summary>Country of the global account specified in the request (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Target currency that incoming funds will be converted to. Applicable only when Global Account country is ID. Supported currencies (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("deposit_conversion_currency")]
    public string? DepositConversionCurrency { get; set; }

    /// <summary>Global Account failure reason.</summary>
    [JsonProperty("failure_reason")]
    public string? FailureReason { get; set; }

    /// <summary>IBAN number.</summary>
    [JsonProperty("iban")]
    public string? Iban { get; set; }

    /// <summary>Global account unique identifier.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Details of the Financial institution of your global account.</summary>
    [JsonProperty("institution")]
    public ClientInstitution? Institution { get; set; }

    /// <summary>Nickname of the global account .</summary>
    [JsonProperty("nick_name")]
    public string? NickName { get; set; }

    /// <summary>Unique request identifier specified in the request.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Required features when creating the global account.</summary>
    [JsonProperty("required_features")]
    public List<GlobalAccountRequiredFeature>? RequiredFeatures { get; set; }

    /// <summary>Status of global account.</summary>
    /// <seealso cref="GlobalAccountClientStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Supported features of your global account.</summary>
    [JsonProperty("supported_features")]
    public List<GlobalAccountSupportedFeature>? SupportedFeatures { get; set; }

    /// <summary>Bank SWIFT code.</summary>
    [JsonProperty("swift_code")]
    public string? SwiftCode { get; set; }
}
