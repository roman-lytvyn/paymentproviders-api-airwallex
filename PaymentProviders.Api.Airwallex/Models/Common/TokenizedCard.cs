using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payment data with the tokenized card details.</summary>
public class TokenizedCard
{
    /// <summary>Authentication method.</summary>
    [JsonProperty("authentication_method")]
    public AuthenticationMethod? AuthenticationMethod { get; set; }

    /// <summary>Bank identify number of this card.</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>Brand of the card. One of <c>visa</c>, <c>mastercard</c>, <c>maestro</c>, <c>chinaunionpay</c>.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Device manufacturer identifier.</summary>
    [JsonProperty("device_manufacturer_identifier")]
    public string? DeviceManufacturerIdentifier { get; set; }

    /// <summary>Two digit number representing the card’s expiration month.</summary>
    [JsonProperty("expiry_month")]
    public string? ExpiryMonth { get; set; }

    /// <summary>Four digit number representing the card’s expiration year.</summary>
    [JsonProperty("expiry_year")]
    public string? ExpiryYear { get; set; }

    /// <summary>Fingerprint of the card.</summary>
    [JsonProperty("fingerprint")]
    public string? Fingerprint { get; set; }

    /// <summary>A boolean field referring whether the card is commercial or not.</summary>
    [JsonProperty("is_commercial")]
    public bool? IsCommercial { get; set; }

    /// <summary>Country code of the card issuer.</summary>
    /// <seealso cref="AirwallexCountries"/>
    [JsonProperty("issuer_country_code")]
    public string? IssuerCountryCode { get; set; }

    /// <summary>Issuer name.</summary>
    [JsonProperty("issuer_name")]
    public string? IssuerName { get; set; }

    /// <summary>Last four digits of the card number.</summary>
    [JsonProperty("last4")]
    public string? Last4 { get; set; }

    /// <summary>Cardholder name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The card's type of payment. One of <c>credit</c> or <c>debit</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
