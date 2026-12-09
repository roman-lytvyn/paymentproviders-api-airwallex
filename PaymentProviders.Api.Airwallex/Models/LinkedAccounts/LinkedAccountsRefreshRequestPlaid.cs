using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Required information to generate a Plaid authentication.</summary>
public class LinkedAccountsRefreshRequestPlaid
{
    /// <summary>The name of your business to be displayed in Plaid Modal. The maximum length of 30 characters. If a value longer than 30 characters is provided, Plaid Modal will display <c>This Application</c> instead.</summary>
    [JsonProperty("client_name")]
    public string? ClientName { get; set; }

    /// <summary>Two-letter ISO 3166-2 country code.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The language that Plaid Modal should be displayed in. Two-letter ISO 639-1 language code. Default is <c>en</c>.</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }

    /// <summary>The name of the Link customization configured on the Plaid Dashboard. If not specified, the <c>default</c> customization will be applied.</summary>
    [JsonProperty("link_customization_name")]
    public string? LinkCustomizationName { get; set; }

    /// <summary>URL to handle the Oauth verification flow.</summary>
    [JsonProperty("redirect_url")]
    public string? RedirectUrl { get; set; }
}
