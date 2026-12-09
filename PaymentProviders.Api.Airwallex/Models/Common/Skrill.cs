using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Skrill information.</summary>
public class Skrill
{
    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying. Applicable worldwide except for blacklisted countries. For the forbidden countries, please refer to Skrill Non-serviced Countries.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}
