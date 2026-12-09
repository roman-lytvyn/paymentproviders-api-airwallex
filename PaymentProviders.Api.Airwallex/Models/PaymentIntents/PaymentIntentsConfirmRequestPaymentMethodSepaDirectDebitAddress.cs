using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Account holder's address.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodSepaDirectDebitAddress
{
    /// <summary>Country code of the address. Use the two-character ISO Standard Country Codes.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Postcode of the address.</summary>
    [JsonProperty("postcode")]
    public string? Postcode { get; set; }

    /// <summary>street of the address.</summary>
    [JsonProperty("street")]
    public string? Street { get; set; }

    /// <summary>town of the address.</summary>
    [JsonProperty("town")]
    public string? Town { get; set; }
}
