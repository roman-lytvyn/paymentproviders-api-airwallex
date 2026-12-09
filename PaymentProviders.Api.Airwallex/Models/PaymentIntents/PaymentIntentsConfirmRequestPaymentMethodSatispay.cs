using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Satispay information. This must be provided if <c>type</c> is set to <c>satispay</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodSatispay
{
    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying. One of <c>BE</c>, <c>DE</c>, <c>FR</c>, <c>IT</c>, <c>LU</c>.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The name of the shopper. Must be between 3 and 100 characters in length.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}
