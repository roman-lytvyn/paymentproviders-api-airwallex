using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Address.</summary>
public class PurchaseOrdersCreateRequestContactsShippingContactAddress
{
    /// <summary>Street address line.</summary>
    [JsonProperty("street_address")]
    public string? StreetAddress { get; set; }

    /// <summary>City, district, suburb, or town.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>State, province, or region.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Postal/ZIP code.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>Country code (ISO 3166-1 alpha-2).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }
}
