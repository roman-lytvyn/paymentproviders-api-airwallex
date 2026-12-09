using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Paysera information.</summary>
public class Paysera
{
    /// <summary>The name of the bank.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}
