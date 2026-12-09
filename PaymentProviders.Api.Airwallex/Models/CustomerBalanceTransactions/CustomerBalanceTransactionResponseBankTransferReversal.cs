using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the bank transfer reversal. Present when <c>type</c> is <c>bank_transfer_reversal</c>.</summary>
public class CustomerBalanceTransactionResponseBankTransferReversal
{
    /// <summary>Reversal amount.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The beneficiary of the bank transfer reversal, that is, the payer who receives the reversed funds.</summary>
    [JsonProperty("beneficiary")]
    public CustomerBalanceTransactionResponseBankTransferReversalBeneficiary? Beneficiary { get; set; }

    /// <summary>Payment currency in 3-letter ISO 4217 currency code. Please refer to supported currencies.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>ID of the Customer Balance Transaction (the original bank transfer fund record) being reversed.</summary>
    [JsonProperty("customer_balance_transaction_id")]
    public string? CustomerBalanceTransactionId { get; set; }

    /// <summary>The failure code for the bank transfer reversal. Returned only when the reversal failed.</summary>
    [JsonProperty("failure_code")]
    public string? FailureCode { get; set; }

    /// <summary>The reason the bank transfer reversal failed. Returned only when the reversal failed.</summary>
    [JsonProperty("failure_reason")]
    public string? FailureReason { get; set; }

    /// <summary>Associated PaymentAttempt ID.</summary>
    [JsonProperty("payment_attempt_id")]
    public string? PaymentAttemptId { get; set; }

    /// <summary>Associated PaymentIntent ID.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }

    /// <summary>Associated Refund ID.</summary>
    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }

    /// <summary>The remitting bank account that Airwallex sends the reversal from.</summary>
    [JsonProperty("remitter")]
    public CustomerBalanceTransactionResponseBankTransferReversalRemitter? Remitter { get; set; }

    /// <summary>Fee charged for this bank transfer reversal.</summary>
    [JsonProperty("reversal_fee")]
    public decimal? ReversalFee { get; set; }

    /// <summary>The reason the bank transfer reversal occurred.</summary>
    [JsonProperty("reversal_reason")]
    public string? ReversalReason { get; set; }

    /// <summary>Status of the bank transfer reversal. One of: - <c>CREATED</c> - The reversal has been created. - <c>PENDING_REVIEW</c> - The reversal requires review before it can proceed. Airwallex will send you a Request for Information (RFI) — you must respond to the RFI for the funds to be returned to the payer. Review may take several days. - <c>FAILED</c> - The reversal failed and the funds were not returned to the payer. It was rejected during Airwallex review or by the bank. See <c>failure_reason</c> and <c>failure_code</c> for details. - <c>SUCCEEDED</c> - The reversal has succeeded.</summary>
    /// <seealso cref="CustomerBalanceTransactionResponseBankTransferReversalStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
