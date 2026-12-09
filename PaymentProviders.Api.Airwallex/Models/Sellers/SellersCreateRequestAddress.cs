using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Business address.</summary>
public class SellersCreateRequestAddress
{
    /// <summary>Address line 1.</summary>
    [JsonProperty("address_line1")]
    public string? AddressLine1 { get; set; }

    /// <summary>Address line 2.</summary>
    [JsonProperty("address_line2")]
    public string? AddressLine2 { get; set; }

    /// <summary>Country code (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Postal code.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>State or province.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Suburb or city.</summary>
    [JsonProperty("suburb")]
    public string? Suburb { get; set; }
}
