using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessIdentifiersItem
{
    /// <summary>Country code. (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Local business registration number i.e. an official signal of identification for the business.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>Type of business registration number, depending on what's applicable to the country the business is registered in.</summary>
    /// <seealso cref="AccountsUpdateRequestAccountDetailsTrusteeDetailsBusinessDetailsBusinessIdentifiersItemType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
