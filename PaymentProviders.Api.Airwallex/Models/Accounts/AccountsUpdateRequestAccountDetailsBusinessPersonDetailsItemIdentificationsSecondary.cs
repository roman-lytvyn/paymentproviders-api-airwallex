using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the secondary identity verification.</summary>
public class AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsSecondary
{
    /// <summary>Driver's license.</summary>
    [JsonProperty("drivers_license")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsSecondaryDriversLicense? DriversLicense { get; set; }

    /// <summary>Type of identification.</summary>
    /// <seealso cref="IdentificationType"/>
    [JsonProperty("identification_type")]
    public string? IdentificationType { get; set; }

    /// <summary>Country where the license is issued. (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("issuing_country_code")]
    public string? IssuingCountryCode { get; set; }

    /// <summary>Passport.</summary>
    [JsonProperty("passport")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsSecondaryPassport? Passport { get; set; }

    /// <summary>Other government-issued unique identifier card.</summary>
    [JsonProperty("personal_id")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsSecondaryPersonalId? PersonalId { get; set; }

    /// <summary>Tax unique identifier.</summary>
    [JsonProperty("tax_id")]
    public AccountsUpdateRequestAccountDetailsBusinessPersonDetailsItemIdentificationsSecondaryTaxId? TaxId { get; set; }
}
