using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Klarna information. This must be provided if <c>type</c> is set to <c>klarna</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodKlarna
{
    /// <summary>Billing information.</summary>
    [JsonProperty("billing")]
    public PaymentIntentsConfirmRequestPaymentMethodKlarnaBilling? Billing { get; set; }

    /// <summary>The ISO 3166 alpha-2 standard country/region code from which the consumer will be paying. One of <c>AT</c>, <c>BE</c>, <c>CH</c>, <c>CZ</c>, <c>DE</c>, <c>DK</c>, <c>ES</c>, <c>FI</c>, <c>FR</c>, <c>GB</c>, <c>GR</c>, <c>IE</c>, <c>IT</c>, <c>NL</c>, <c>NO</c>, <c>PL</c>, <c>PT</c>, <c>SE</c>, <c>US</c>, <c>NZ</c>.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The ISO 639-1 alpha-2 language code. Default value is <c>en</c>. Besides <c>en</c>, you can specify other local languages (see below) for some countries to render the payment page. AT: <c>de</c>; BE: <c>be</c>, <c>nl</c>, <c>fr</c>; CH: <c>it</c>, <c>de</c>, <c>fr</c>; CZ: <c>cs</c>; DE: <c>de</c>; DK: <c>da</c>; ES: <c>es</c>; FI: <c>fi</c>, <c>sv</c>; FR: <c>fr</c>; GR: <c>el</c>; IT: <c>it</c>; NL: <c>nl</c>; NO: <c>nb</c>; PL: <c>pl</c>; PT: <c>pt</c>; SE: <c>sv</c>; US: <c>es</c>.</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }
}
