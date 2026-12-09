using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The main location from which the business operates.</summary>
public class AccountsUpdateRequestAccountDetailsBusinessDetailsBusinessAddress
{
    /// <summary>The first line of a physical address, typically including the street number and name of the building or residence. A P.O. box is not acceptable.</summary>
    [JsonProperty("address_line1")]
    public string? AddressLine1 { get; set; }

    /// <summary>An optional field that can be used to capture additional information about the address, such as the apartment/ suite number, or floor number.</summary>
    [JsonProperty("address_line2")]
    public string? AddressLine2 { get; set; }

    /// <summary>Required when business_address is provided — for non-registered sole proprietors and businesses without a business registration country. Country code. (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Postcode or zip code. Only applicable if relevant to selected country.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>Name of state. Only applicable if relevant to selected country.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Name of city/suburb.</summary>
    [JsonProperty("suburb")]
    public string? Suburb { get; set; }
}
