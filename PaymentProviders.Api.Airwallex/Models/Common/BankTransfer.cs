using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Bank Transfer information.</summary>
public class BankTransfer
{
    /// <summary>The name of the bank.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Expiry time of this attempt, in ISO-8601 format.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }

    /// <summary>The type of GA mode.</summary>
    [JsonProperty("ga_mode")]
    public string? GaMode { get; set; }

    /// <summary>Email address of the shopper.</summary>
    [JsonProperty("shopper_email")]
    public string? ShopperEmail { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}
