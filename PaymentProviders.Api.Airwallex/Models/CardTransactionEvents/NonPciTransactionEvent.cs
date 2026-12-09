using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class NonPciTransactionEvent
{
    /// <summary>Identifier of the acquiring institution (the merchant's bank).</summary>
    [JsonProperty("acquiring_institution_identifier")]
    public string? AcquiringInstitutionIdentifier { get; set; }

    /// <summary>Authorization code returned for approved transactions.</summary>
    [JsonProperty("auth_code")]
    public string? AuthCode { get; set; }

    /// <summary>The amount for this event in the card's billing currency.</summary>
    [JsonProperty("billing_amount")]
    public decimal? BillingAmount { get; set; }

    /// <summary>Three-letter ISO 4217 currency code for the billing amount.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("billing_currency")]
    public string? BillingCurrency { get; set; }

    /// <summary>Unique identifier of the card associated with this transaction event.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Unique identifier of the card transaction this event belongs to.</summary>
    [JsonProperty("card_transaction_id")]
    public string? CardTransactionId { get; set; }

    /// <summary>Currency conversion details, present when the billing currency differs from the transaction currency.</summary>
    [JsonProperty("conversion_details")]
    public NonPciFxConversionFromToDetails? ConversionDetails { get; set; }

    /// <summary>Date and time when the transaction event was created, in ISO 8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Details of the digital wallet token used for the transaction, if applicable.</summary>
    [JsonProperty("digital_wallet_token")]
    public NonPciSimpleDigitalWalletToken? DigitalWalletToken { get; set; }

    /// <summary>The date and time when the authorization is set to expire, in ISO 8601 format. After expiry, reserved funds are released. Note: the associated card transaction status may not update to <c>EXPIRED</c> immediately after this time.</summary>
    [JsonProperty("expiry_date")]
    public string? ExpiryDate { get; set; }

    /// <summary>The reason the event was declined. Only present when <c>process_result</c> is <c>DECLINED</c>. Learn more about transaction failure reasons.</summary>
    [JsonProperty("failure_reason")]
    public string? FailureReason { get; set; }

    /// <summary>Fees applied to this specific event.</summary>
    [JsonProperty("fee_details")]
    public List<NonPciFeeDetail>? FeeDetails { get; set; }

    /// <summary>Unique identifier of the transaction event.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Unique identifier of the lifecycle this event belongs to.</summary>
    [JsonProperty("lifecycle_id")]
    public string? LifecycleId { get; set; }

    /// <summary>The masked primary account number (PAN) of the card.</summary>
    [JsonProperty("masked_card_number")]
    public string? MaskedCardNumber { get; set; }

    /// <summary>Details about the merchant where the event originated, including enriched brand information.</summary>
    [JsonProperty("merchant")]
    public NonPciMerchantWithEnrichment? Merchant { get; set; }

    /// <summary>Unique identifier assigned to the transaction by the card network.</summary>
    [JsonProperty("network_transaction_id")]
    public string? NetworkTransactionId { get; set; }

    /// <summary>The point-of-service entry mode indicating how the card was presented. One of: <c>MANUAL</c>, <c>CREDENTIAL_ON_FILE</c>, <c>CONTACTLESS_CHIP</c>, <c>CONTACT_CHIP</c>, or <c>MAGSTRIPE</c>.</summary>
    [JsonProperty("pos_entry_mode")]
    public string? PosEntryMode { get; set; }

    /// <summary>The processing outcome for this event. <c>APPROVED</c> or <c>DECLINED</c>.</summary>
    [JsonProperty("process_result")]
    public string? ProcessResult { get; set; }

    /// <summary>Data related to remote authentication, present when the transaction was processed via Remote Auth. Null or absent otherwise.</summary>
    [JsonProperty("remote_auth")]
    public NonPciTransactionEventRemoteAuth? RemoteAuth { get; set; }

    /// <summary>Reference number assigned by the acquiring bank, used to link related events (e.g., a clearing to its original authorization).</summary>
    [JsonProperty("retrieval_ref")]
    public string? RetrievalRef { get; set; }

    /// <summary>Risk assessment details for this transaction event.</summary>
    [JsonProperty("risk_details")]
    public NonPciRiskDetails? RiskDetails { get; set; }

    /// <summary>A more specific classification of the event type. One of: <c>AUTHORIZATION</c>, <c>INCREMENTAL_AUTHORIZATION</c>, <c>VERIFICATION</c>, <c>REVERSAL</c>, <c>PARTIAL_REVERSAL</c>, <c>EXPIRED_AUTHORIZATION</c>, <c>CLEARING</c>, <c>PARTIAL_CLEARING</c>, <c>CLEARING_REVERSAL</c>.</summary>
    [JsonProperty("subtype")]
    public string? Subtype { get; set; }

    /// <summary>The amount for this event in the merchant's transaction currency.</summary>
    [JsonProperty("transaction_amount")]
    public decimal? TransactionAmount { get; set; }

    /// <summary>The category of the transaction, derived from the card scheme's processing code. One of: <c>PURCHASE</c>, <c>CASH_DISBURSEMENT</c>, <c>ACCOUNT_FUNDING</c>, <c>QUASI_CASH</c>, <c>MERCHANT_CREDIT</c>, <c>DISPUTE_CREDIT</c>, <c>ORIGINAL_CREDIT</c>, <c>ELIGIBILITY_INQUIRY</c>, <c>BILL_PAYMENT</c>.</summary>
    [JsonProperty("transaction_category")]
    public string? TransactionCategory { get; set; }

    /// <summary>Three-letter ISO 4217 currency code for the transaction amount.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("transaction_currency")]
    public string? TransactionCurrency { get; set; }

    /// <summary>The date and time the transaction occurred as reported by the card network, in ISO 8601 format.</summary>
    [JsonProperty("transacted_at")]
    public string? TransactedAt { get; set; }

    /// <summary>The type of this transaction event. One of: <c>AUTHORIZATION</c>, <c>CLEARING</c>, or <c>REVERSAL_AUTH</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Date and time when the transaction event was last updated, in ISO 8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
