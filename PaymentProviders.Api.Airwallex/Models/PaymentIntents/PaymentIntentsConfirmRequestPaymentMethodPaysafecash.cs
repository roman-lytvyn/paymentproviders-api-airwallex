using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Paysafecash information. This must be provided if <c>type</c> is set to <c>paysafecash</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodPaysafecash
{
    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying. One of: <c>AT</c>, <c>BE</c>, <c>CA</c>, <c>CH</c>, <c>CY</c>, <c>CZ</c>, <c>DK</c>, <c>ES</c>, <c>FR</c>, <c>GB</c>, <c>GR</c>, <c>HR</c>, <c>HU</c>, <c>IE</c>, <c>IT</c>, <c>LU</c>, <c>LT</c>, <c>MT</c>, <c>NL</c>, <c>PL</c>, <c>PT</c>, <c>RO</c>, <c>SE</c>, <c>SI</c>, <c>SK</c>.</summary>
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
