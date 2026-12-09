using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class PciApiProvisioning
{
    /// <summary>Identifier of the provisioned card.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Present when <c>type</c> is <c>apple_pay</c>. Activation data to return to Apple PassKit.</summary>
    [JsonProperty("activation_data")]
    public string? ActivationData { get; set; }

    /// <summary>Present when <c>type</c> is <c>apple_pay</c>. Encrypted pass data to return to Apple PassKit to complete provisioning.</summary>
    [JsonProperty("encrypted_pass_data")]
    public string? EncryptedPassData { get; set; }

    /// <summary>Present when <c>type</c> is <c>apple_pay</c>. Ephemeral public key to return to Apple PassKit.</summary>
    [JsonProperty("ephemeral_public_key")]
    public string? EphemeralPublicKey { get; set; }

    /// <summary>Present when <c>type</c> is <c>google_pay</c>. Expiration date of the provisioned token.</summary>
    [JsonProperty("expiration_date")]
    public IssuingPciExpirationDate? ExpirationDate { get; set; }

    /// <summary>Present when <c>type</c> is <c>google_pay</c>, when available. Encrypted billing address.</summary>
    [JsonProperty("enc_address")]
    public string? EncAddress { get; set; }

    /// <summary>Present when <c>type</c> is <c>google_pay</c> or <c>samsung_pay</c>. Last four digits of the tokenized card.</summary>
    [JsonProperty("last4")]
    public string? Last4 { get; set; }

    /// <summary>Present when <c>type</c> is <c>google_pay</c> or <c>samsung_pay</c>. Opaque payment card payload to pass to the wallet SDK.</summary>
    [JsonProperty("opaque_payment_card")]
    public string? OpaquePaymentCard { get; set; }

    /// <summary>Present when <c>type</c> is <c>google_pay</c>. Used for push provisioning.</summary>
    [JsonProperty("google_opaque_payment_card")]
    public string? GoogleOpaquePaymentCard { get; set; }

    /// <summary>Present when <c>type</c> is <c>samsung_pay</c>. Card network / type.</summary>
    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    /// <summary>Present when <c>type</c> is <c>samsung_pay</c>.</summary>
    [JsonProperty("vcard_id")]
    public string? VcardId { get; set; }
}
