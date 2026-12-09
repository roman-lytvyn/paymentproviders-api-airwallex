using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciCardTransaction
{
    /// <summary>Aggregated amounts in the card's billing currency (the currency of the cardholder's wallet). Includes totals for authorized, debited, credited, pending, and other states.</summary>
    [JsonProperty("billing_amounts")]
    public NonPciAggregatedAmounts? BillingAmounts { get; set; }

    /// <summary>Unique identifier of the card associated with this card transaction.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Date and time when the card transaction was created, in ISO 8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Details of the digital wallet token used for the transaction, if applicable.</summary>
    [JsonProperty("digital_wallet_token")]
    public NonPciSimpleDigitalWalletToken? DigitalWalletToken { get; set; }

    /// <summary>The date and time when the current authorization is set to expire, in ISO 8601 format. After expiry, reserved funds are released. Note: the status may not update to <c>EXPIRED</c> immediately after this time.</summary>
    [JsonProperty("expiry_date")]
    public string? ExpiryDate { get; set; }

    /// <summary>The reason the transaction was declined. Only present when <c>status</c> is <c>DECLINED</c>. Learn more about transaction failure reasons.</summary>
    [JsonProperty("failure_reason")]
    public string? FailureReason { get; set; }

    /// <summary>Fees applied to this card transaction, such as ATM fees or foreign transaction fees.</summary>
    [JsonProperty("fee_details")]
    public List<NonPciFeeDetail>? FeeDetails { get; set; }

    /// <summary>The direction of funds relative to the cardholder's wallet. One of: <c>DEBIT</c>, <c>CREDIT</c>, or <c>NO_MOVEMENT</c>.</summary>
    [JsonProperty("fund_direction")]
    public string? FundDirection { get; set; }

    /// <summary>Unique identifier of the card transaction.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique identifier of the lifecycle this card transaction belongs to. Use this to retrieve all related card transactions (e.g., a purchase and its refund).</summary>
    [JsonProperty("lifecycle_id")]
    public string? LifecycleId { get; set; }

    /// <summary>The masked primary account number (PAN) of the card.</summary>
    [JsonProperty("masked_card_number")]
    public string? MaskedCardNumber { get; set; }

    /// <summary>Details about the merchant where the transaction occurred, including enriched brand information.</summary>
    [JsonProperty("merchant")]
    public NonPciMerchantWithEnrichment? Merchant { get; set; }

    /// <summary>The current status of the card transaction. <c>AUTHORIZED</c> is non-terminal; all other statuses are terminal. One of: <c>AUTHORIZED</c>, <c>CLEARED</c>, <c>DECLINED</c>, <c>EXPIRED</c>, <c>REVERSED</c>, <c>VERIFIED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Aggregated amounts in the merchant's transaction currency (the currency used at the point of sale).</summary>
    [JsonProperty("transaction_amounts")]
    public NonPciAggregatedAmounts? TransactionAmounts { get; set; }

    /// <summary>Date and time when the card transaction was last updated, in ISO 8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
