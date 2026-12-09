using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Trustly information. This must be provided if <c>type</c> is set to <c>trustly</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodTrustly
{
    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying. One of <c>DE</c>, <c>DK</c>, <c>EE</c>, <c>ES</c>, <c>FI</c>, <c>GB</c>, <c>LT</c>, <c>LV</c>, <c>NL</c>, <c>NO</c>, <c>PL</c>, <c>SE</c>, <c>SK</c>.</summary>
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
