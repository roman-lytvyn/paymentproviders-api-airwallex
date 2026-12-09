using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Account holder's address. Required when verification method is <c>micro_deposit</c>.</summary>
public class PaymentConsentsVerifyRequestPaymentMethodBacsDirectDebitAddress
{
    /// <summary>Country code of the address. Use the two-character ISO Standard Country Codes. One of <c>GB</c>, <c>US</c>. Default to <c>GB</c> if not provided.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>House number and street name, e.g., <c>777 Casino Drive</c>.</summary>
    [JsonProperty("line1")]
    public string? Line1 { get; set; }

    /// <summary>Locality name, e.g., <c>Apartment 123</c>.</summary>
    [JsonProperty("line2")]
    public string? Line2 { get; set; }

    /// <summary>Postcode of the address.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>State or province of the address. Should be provided if country code is <c>US</c>. Use the two-character ISO3166-2:US state code.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Post town.</summary>
    [JsonProperty("town")]
    public string? Town { get; set; }
}
