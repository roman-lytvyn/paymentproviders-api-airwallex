using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciDigitalWalletToken
{
    /// <summary>Unique identifier for the card associated with the token.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Unique identifier for the cardholder associated with the token.</summary>
    [JsonProperty("cardholder_id")]
    public string? CardholderId { get; set; }

    /// <summary>The time this token was created.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>Additional information related to the device associated with the token.</summary>
    [JsonProperty("device_information")]
    public NonPciDeviceInformation? DeviceInformation { get; set; }

    /// <summary>Token expiry month.</summary>
    [JsonProperty("expiry_month")]
    public long? ExpiryMonth { get; set; }

    /// <summary>Token expiry year.</summary>
    [JsonProperty("expiry_year")]
    public long? ExpiryYear { get; set; }

    /// <summary>Masked card number.</summary>
    [JsonProperty("masked_card_number")]
    public string? MaskedCardNumber { get; set; }

    /// <summary>Unique identifier for the tokenization of this card. Used by mobile SDKs to determine whether this card has already been provisioned to the device.</summary>
    [JsonProperty("pan_reference_id")]
    public string? PanReferenceId { get; set; }

    /// <summary>General risk information about the token.</summary>
    [JsonProperty("risk_information")]
    public NonPciRiskInformation? RiskInformation { get; set; }

    /// <summary>Unique Identifier for the token.</summary>
    [JsonProperty("token_id")]
    public string? TokenId { get; set; }

    /// <summary>Unique identifier of the digital wallet token within the card network.</summary>
    [JsonProperty("token_reference_id")]
    public string? TokenReferenceId { get; set; }

    /// <summary>Status of the token One of <c>ACTIVE</c>, <c>INACTIVE</c>, <c>SUSPENDED</c>, <c>DEACTIVATED</c>.</summary>
    /// <seealso cref="NonPciDigitalWalletTokenTokenStatus"/>
    [JsonProperty("token_status")]
    public string? TokenStatus { get; set; }

    /// <summary>The type of this token One of <c>SECURE_ELEMENT</c>, <c>HCE</c>, <c>CARD_ON_FILE</c>, <c>ECOMMERCE</c>, <c>QRC</c>.</summary>
    /// <seealso cref="NonPciDigitalWalletTokenTokenType"/>
    [JsonProperty("token_type")]
    public string? TokenType { get; set; }
}
