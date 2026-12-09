using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Residential address of the business person. Required for all persons except director-only persons in AU/NZ.</summary>
public class AccountsCreateRequestAccountDetailsBusinessPersonDetailsItemResidentialAddress
{
    /// <summary>Required when residential_address is provided. The first line of a physical address, typically including the street number and name of the building or residence. A P.O. box is not acceptable. For US addresses, must include a house/building number.</summary>
    [JsonProperty("address_line1")]
    public string? AddressLine1 { get; set; }

    /// <summary>An optional field that can be used to capture additional information about the address, such as the apartment/ suite number, or floor number.</summary>
    [JsonProperty("address_line2")]
    public string? AddressLine2 { get; set; }

    /// <summary>Required when residential_address is provided. Country code. (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Postcode or zip code. Only applicable if relevant to selected country. Required for US accounts.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>Name of state. Only applicable if relevant to selected country. Required for US accounts (2-letter state code).</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Name of city/suburb.</summary>
    [JsonProperty("suburb")]
    public string? Suburb { get; set; }
}
