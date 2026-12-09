using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Card information.</summary>
public class CardAttempt
{
    /// <summary>Additional information of external network token requestor. Would return when number_type is <c>EXTERNAL_NETWORK_TOKEN</c>.</summary>
    [JsonProperty("additional_info")]
    public CardAdditionalInfo? AdditionalInfo { get; set; }

    /// <summary>Billing information.</summary>
    [JsonProperty("billing")]
    public Billing? Billing { get; set; }

    /// <summary>Bank identify number of this card.</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>Brand of the card. One of <c>mastercard</c>, <c>visa</c>, <c>union pay</c>, <c>american express</c>, <c>jcb</c>, <c>discover</c>, <c>diners club international</c>.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Funding type of the card.</summary>
    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    /// <summary>Specifies if card information got updated.</summary>
    [JsonProperty("card_updater_info")]
    public CardUpdaterInfo? CardUpdaterInfo { get; set; }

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

    /// <summary>Information for Korean Card.</summary>
    [JsonProperty("korean_card")]
    public KoreanCardData? KoreanCard { get; set; }

    /// <summary>Last four digits of the card number.</summary>
    [JsonProperty("last4")]
    public string? Last4 { get; set; }

    /// <summary>Identifier used to link the transaction to the original or previous transaction in a subscription or card-on-file chain. Currently supported only for Mastercard.</summary>
    [JsonProperty("lifecycle_id")]
    public string? LifecycleId { get; set; }

    /// <summary>Card holder name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Type of the number. One of <c>PAN</c>, <c>EXTERNAL_NETWORK_TOKEN</c>, <c>AIRWALLEX_NETWORK_TOKEN</c>.</summary>
    [JsonProperty("number_type")]
    public string? NumberType { get; set; }
}
