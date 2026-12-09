using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Address of the recipient.</summary>
public class PaymentIntentsUpdateRequestAdditionalInfoAccountFundingDataRecipientAddress
{
    /// <summary>City of the address.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The two-letter country code in ISO 3166-1 alpha-2 format.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Address line1.</summary>
    [JsonProperty("line1")]
    public string? Line1 { get; set; }

    /// <summary>Address line2.</summary>
    [JsonProperty("line2")]
    public string? Line2 { get; set; }

    /// <summary>Postcode of the address.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>State or province of the address.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }
}
