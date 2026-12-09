using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Card-present information.</summary>
public class CardPresent
{
    /// <summary>Application Identifier (AID) of the card.</summary>
    [JsonProperty("aid")]
    public string? Aid { get; set; }

    /// <summary>Bank identify number of this card.</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>Brand of the card.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>A unique identifier to distinguish among separate cards having the save PAN.</summary>
    [JsonProperty("card_sequence_number")]
    public string? CardSequenceNumber { get; set; }

    /// <summary>Funding type of the card.</summary>
    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    /// <summary>Cardholder verification method.</summary>
    [JsonProperty("cardholder_verification_method")]
    public string? CardholderVerificationMethod { get; set; }

    /// <summary>Contactless Card Form Factor.</summary>
    [JsonProperty("contactless_card_form_factor")]
    public string? ContactlessCardFormFactor { get; set; }

    /// <summary>Tag-length-value (TLV)-encoded data returned by issuers or card schemes.</summary>
    [JsonProperty("emv_tags")]
    public string? EmvTags { get; set; }

    /// <summary>Two digit number representing the card’s expiration month.</summary>
    [JsonProperty("expiry_month")]
    public string? ExpiryMonth { get; set; }

    /// <summary>Four digit number representing the card’s expiration year.</summary>
    [JsonProperty("expiry_year")]
    public string? ExpiryYear { get; set; }

    /// <summary>Whether fallback happens when reading the card.</summary>
    [JsonProperty("fallback")]
    public bool? Fallback { get; set; }

    /// <summary>Fallback reason.</summary>
    [JsonProperty("fallback_reason")]
    public string? FallbackReason { get; set; }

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

    /// <summary>Card holder name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The way the terminal reads the card information.</summary>
    [JsonProperty("pan_entry_mode")]
    public string? PanEntryMode { get; set; }

    /// <summary>Data used for receipt printing of the transaction.</summary>
    [JsonProperty("receipt")]
    public CardPresentReceipt? Receipt { get; set; }

    /// <summary>Data obtained by the POS terminal from the card and terminal properties.</summary>
    [JsonProperty("terminal_info")]
    public TerminalInfo? TerminalInfo { get; set; }
}
