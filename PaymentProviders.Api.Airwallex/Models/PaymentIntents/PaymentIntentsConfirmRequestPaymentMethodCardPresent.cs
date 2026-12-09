using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Information required for card-present transactions. This must be provided if <c>type</c> is set to <c>card_present</c>.</summary>
public class PaymentIntentsConfirmRequestPaymentMethodCardPresent
{
    /// <summary>Cardholder verification method. - <c>offline_pin</c>: The PIN is verified offline by the EMV chip card. - <c>online_pin</c>: The PIN is encrypted and verified online by issuers or card schemes. <c>encrypted_pin</c> is required for <c>online_pin</c>. - <c>manual_signature</c>: The cardholder signature on the receipt is compared to the signature on the back of the card. - <c>no_cvm</c>: No verification needed. - <c>cdcvm</c>: Cardholder device verification method. The cardholder is verified using a device's authentication method. - <c>offline_pin_and_signature</c>: Both an offline PIN and a manual signature are used to verify the cardholder. - <c>skipped</c>: Verification process was bypassed.</summary>
    [JsonProperty("cardholder_verification_method")]
    public string? CardholderVerificationMethod { get; set; }

    /// <summary>Tag-length-value (TLV)-encoded data read from a chip card. Required when pan_entry_mode is chip, contactless_chip. Mandatory tags: - 82 - Application interchange profile - 84 - Dedicated file name - 95 - Terminal verification results - 9A - Application date - 9C - Transaction type - 5F2A - Transaction currency code - 9F02 - Amount authorized - 9F10 - Issuer application data - 9F1A - Terminal country code - 9F26 - Application cryptogram - 9F27 - Cryptogram information - 9F34 - Cardholder verification method results - 9F36 - Application transaction counter - 9F37 - Unpredictable number - 9F6E - Form factor indicator / Third party data Recommended tags: - 9F33 - Terminal capabilities - 9F35 - Terminal type - 9F41 - Transaction sequence counter Provide if present: - 5F34 - Card sequence number.</summary>
    [JsonProperty("emv_tags")]
    public string? EmvTags { get; set; }

    /// <summary>Encrypted personal identification number. Required when <c>cardholder_verification_method</c> is <c>online_pin</c>.</summary>
    [JsonProperty("encrypted_pin")]
    public string? EncryptedPin { get; set; }

    /// <summary>Two digit number representing the card’s expiration month. Required when <c>pan_entry_mode</c> is <c>manual_entry</c>.</summary>
    [JsonProperty("expiry_month")]
    public string? ExpiryMonth { get; set; }

    /// <summary>Four digit number representing the card’s expiration year. Required when <c>pan_entry_mode</c> is <c>manual_entry</c>.</summary>
    [JsonProperty("expiry_year")]
    public string? ExpiryYear { get; set; }

    /// <summary>The default is <c>false</c>. Set to <c>true</c> when: - Chip card at a chip-capable terminal was unable to process transactions using data on the chip or magnetic strip and use entry mode <c>manual</c>. - Chip card at a chip-capable terminal was unable to process transactions using data on the chip and use entry mode <c>contact_magnetic_stripe_card</c>.</summary>
    [JsonProperty("fallback")]
    public bool? Fallback { get; set; }

    /// <summary>Fallback reason applicable when <c>fallback</c> is <c>true</c>. Set to <c>chip_read_failure</c> when all of the following conditions are met: - The transaction is initiated at a chip-capable terminal. - <c>pan_entry_mode</c> is <c>magstripe</c>. - The previous transaction initiated by the terminal was an unsuccessful chip read.</summary>
    [JsonProperty("fallback_reason")]
    public string? FallbackReason { get; set; }

    /// <summary>Key serial number while using DUKPT for PIN encryption.</summary>
    [JsonProperty("key_serial_number")]
    public string? KeySerialNumber { get; set; }

    /// <summary>Card number. Required when <c>pan_entry_mode</c> is <c>manual_entry</c>.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>The way the terminal reads the card information. - <c>manual_entry</c>: Manually keyed into POS terminal. - <c>chip</c>: Read from direct contact with a chip card. - <c>magstripe</c>: Read from direct contact with magnetic stripe card. - <c>contactless_chip</c>: Read from a contactless interface using chip data. - <c>contactless_magstripe</c>: Read from a contactless interface using magnetic stripe data (MSD).</summary>
    [JsonProperty("pan_entry_mode")]
    public string? PanEntryMode { get; set; }

    /// <summary>Data obtained by the POS terminal from the card and terminal properties.</summary>
    [JsonProperty("terminal_info")]
    public PaymentIntentsConfirmRequestPaymentMethodCardPresentTerminalInfo? TerminalInfo { get; set; }

    /// <summary>Track 1 read from magnetic stripe card.</summary>
    [JsonProperty("track1")]
    public string? Track1 { get; set; }

    /// <summary>Track 2 is read from a magnetic stripe card or is track 2 equivalent data get from the chip card. Track 2 is required when <c>pan_entry_mode</c> is not <c>manual_entry</c>.</summary>
    [JsonProperty("track2")]
    public string? Track2 { get; set; }
}
