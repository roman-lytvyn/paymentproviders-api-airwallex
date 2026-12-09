using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required information to generate a Truelayer authentication.</summary>
public class LinkedAccountsRefreshRequestTruelayer
{
    /// <summary>Two-letter ISO 3166-2 country code.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Unique identifier of the financial institution as provided by Truelayer here.</summary>
    [JsonProperty("provider_id")]
    public string? ProviderId { get; set; }

    /// <summary>URL to handle the Oauth verification flow.</summary>
    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }
}
