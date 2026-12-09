using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required when identifications is provided. Details of the primary identification.</summary>
public class AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsPrimary
{
    /// <summary>Driver's license.</summary>
    [JsonProperty("drivers_license")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsPrimaryDriversLicense? DriversLicense { get; set; }

    /// <summary>Required. Type of identification.</summary>
    /// <seealso cref="IdentificationType"/>
    [JsonProperty("identification_type")]
    public string? IdentificationType { get; set; }

    /// <summary>Required (optional if a document file is provided for OCR processing). Country where the identification document is issued. (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("issuing_country_code")]
    public string? IssuingCountryCode { get; set; }

    /// <summary>Passport.</summary>
    [JsonProperty("passport")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsPrimaryPassport? Passport { get; set; }

    /// <summary>Other government-issued unique identifier card.</summary>
    [JsonProperty("personal_id")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsPrimaryPersonalId? PersonalId { get; set; }

    /// <summary>Tax unique identifier.</summary>
    [JsonProperty("tax_id")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsPrimaryTaxId? TaxId { get; set; }
}
