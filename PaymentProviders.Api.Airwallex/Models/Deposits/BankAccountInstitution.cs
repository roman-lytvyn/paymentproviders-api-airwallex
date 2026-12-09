using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The institution of the financial account.</summary>
public class BankAccountInstitution
{
    /// <summary>Country of the institution (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Institution name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Bank SWIFT code.</summary>
    [JsonProperty("swift_code")]
    public string? SwiftCode { get; set; }
}
