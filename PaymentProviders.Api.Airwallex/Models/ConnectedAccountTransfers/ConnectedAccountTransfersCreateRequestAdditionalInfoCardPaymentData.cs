using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Additional information about the card payment funding the connected account transfer.</summary>
public class ConnectedAccountTransfersCreateRequestAdditionalInfoCardPaymentData
{
    /// <summary>The payment amount for this transaction.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>The card brand. Possible enum values:</summary>
    /// <seealso cref="ConnectedAccountTransfersCreateRequestAdditionalInfoCardPaymentDataBrand"/>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Country code where the card was issued (e.g., <c>US</c>, <c>GB</c>, <c>CN</c>).</summary>
    [JsonProperty("card_issuing_country")]
    public string? CardIssuingCountry { get; set; }

    /// <summary>A unique token (GUID) representing the customer’s card number.</summary>
    [JsonProperty("card_token")]
    public string? CardToken { get; set; }

    /// <summary>The card type. Possible enum values:</summary>
    /// <seealso cref="ConnectedAccountTransfersCreateRequestAdditionalInfoCardPaymentDataCardType"/>
    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    /// <summary>The cardholder's name. Not applicable to <c>APPLE_PAY</c> and <c>GOOGLE_PAY</c>.</summary>
    [JsonProperty("cardholder_name")]
    public string? CardholderName { get; set; }

    /// <summary>The timestamp when the customer created the payment transaction.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The unique identifier of the deposit that corresponds to the settlement into Airwallex's Global Account.</summary>
    [JsonProperty("deposit_id")]
    public string? DepositId { get; set; }

    /// <summary>IP address (IPv4 or IPv6) of the payer’s device at the time of payment.</summary>
    [JsonProperty("ip_address")]
    public string? IpAddress { get; set; }

    /// <summary>The payment method used for this transaction. Possible enum values:</summary>
    /// <seealso cref="ConnectedAccountTransfersCreateRequestAdditionalInfoCardPaymentDataPaymentMethod"/>
    [JsonProperty("payment_method")]
    public string? PaymentMethod { get; set; }

    /// <summary>The outcome of a 3D Secure authentication process, which verifies the identity of a cardholder during an online purchase. Possible enum values:</summary>
    /// <seealso cref="ConnectedAccountTransfersCreateRequestAdditionalInfoCardPaymentDataThreeDsecureOutcome"/>
    [JsonProperty("three_dsecure_outcome")]
    public string? ThreeDsecureOutcome { get; set; }
}
