using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Address of the billing customer.</summary>
public class BillingCustomersUpdateRequestAddress
{
    /// <summary>City of the address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The two-letter country code in ISO 3166-1 alpha-2 format.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>PostCode of the address.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>State or province of the address.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Street of the address.</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }
}
