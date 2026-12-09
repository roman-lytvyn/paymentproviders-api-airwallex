using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>The billing address as it appears on the credit card issuer’s records.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodGooglepayBillingAddress
{
    /// <summary>City of the address. Maximum of 100 characters.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The two-letter country code in ISO 3166-1 alpha-2 format.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Postcode of the address. Maximum of 10 characters.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>State or province of the address. Maximum of 100 characters.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Street of the address. Maximum of 1000 characters.</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }
}
