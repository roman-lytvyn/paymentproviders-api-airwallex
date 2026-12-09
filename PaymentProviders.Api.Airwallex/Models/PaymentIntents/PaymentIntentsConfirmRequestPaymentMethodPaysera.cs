using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Paysera information. This must be provided if <c>type</c> is set to <c>paysera</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodPaysera
{
    /// <summary>The name of the bank. One of: <c>citadele</c>, <c>n26</c>, <c>revolut</c>, <c>swedbank</c>, <c>lhv</c>, <c>luminor</c>, <c>seb</c>.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>The 2-letter ISO country/region code from which the consumer will be paying. Available values including all EEA countries.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The name of the shopper. Must be between 3 and 100 characters in length.</summary>
    [JsonProperty("shopper_name")]
    public string? ShopperName { get; set; }
}
