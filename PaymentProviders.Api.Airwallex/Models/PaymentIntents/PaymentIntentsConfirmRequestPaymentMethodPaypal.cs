using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Pay Pal information. It takes effect when <c>type</c> is set to <c>paypal</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodPaypal
{
    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The name of the shopper.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}
