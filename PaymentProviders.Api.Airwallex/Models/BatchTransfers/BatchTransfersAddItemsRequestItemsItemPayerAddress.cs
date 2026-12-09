using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payer's address details.</summary>
public class BatchTransfersAddItemsRequestItemsItemPayerAddress
{
    /// <summary>Payer's city.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Payer's country code (2-letter ISO 3166-2 country code).</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Payer's post code.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>Payer's state.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Payer's street address.</summary>
    [JsonProperty("street_address")]
    public string? StreetAddress { get; set; }
}
