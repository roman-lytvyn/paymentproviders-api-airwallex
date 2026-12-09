using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CoreBankingBalanceHistory
{
    /// <summary>Account Type. One of: <c>cash</c>, <c>yield</c>, or <c>credit</c>.</summary>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>The amount of this balance change.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The balance after this balance change occurred. For account type CASH and YIELD, tracks spendable amount. For account type CREDIT, tracks utilized credit balance.</summary>
    [JsonProperty("balance")]
    public decimal? Balance { get; set; }

    /// <summary>The currency of this balance change.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The description for this balance change.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The fee amount occurred with same currency, the account who paid this fee will receive this field.</summary>
    [JsonProperty("fee")]
    public decimal? Fee { get; set; }

    /// <summary>The Unique identifier of the balance activity.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The time this change posted to balance.</summary>
    [JsonProperty("posted_at")]
    public string? PostedAt { get; set; }

    /// <summary>Reference associated with the originating transaction. The value is derived from the appropriate reference field on the source transaction and may vary depending on the transaction type. See <c>reference</c> mappings.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The unique identifier of the source transaction.</summary>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>The original transaction type. One of: <c>DEPOSIT</c>, <c>CONVERSION</c>, <c>PAYMENT</c>, <c>CHARGE</c>, <c>TRANSFER</c>, <c>ADJUSTMENT</c>, <c>FEE</c>, <c>ISSUING</c>, <c>PAYMENT_SETTLEMENT</c>, <c>PAYMENT_RESERVE</c>, <c>PAYMENT_REFUND</c>, <c>PAYMENT_REFUND_FAILED</c>, <c>DIRECT_DEBIT</c>, <c>PAYOUT</c>, <c>PURCHASE</c>, <c>BATCH_PAYOUT</c>, <c>YIELD</c>, <c>REPAYMENT</c>, <c>WITHHOLDING_TAX</c>.</summary>
    [JsonProperty("source_type")]
    public string? SourceType { get; set; }

    /// <summary>The transaction type of the balance history. One of: <c>PAYMENT</c>, <c>PRE_CHARGEBACK_ACCEPTED</c>, <c>REFUND_CHARGEBACK_RECEIVED</c>, <c>REFUND_CHARGEBACK_WITHDRAWN</c>, <c>SECOND_CAPTURE_WITHDRAWN</c>, <c>DISPUTE</c>, <c>SECOND_DISPUTE</c>, <c>DISPUTE_REVERSAL</c>, <c>DISPUTE_LOST</c>, <c>DISPUTE_WON</c>, <c>REFUND</c>, <c>REFUND_REVERSAL</c>, <c>REFUND_FAILURE</c>, <c>PAYMENT_RESERVE_HOLD</c>, <c>PAYMENT_RESERVE_RELEASE</c>, <c>PAYOUT</c>, <c>PAYOUT_FAILURE</c>, <c>PAYOUT_REVERSAL</c>, <c>CONVERSION_SELL</c>, <c>CONVERSION_BUY</c>, <c>CONVERSION_REVERSAL</c>, <c>DEPOSIT</c>, <c>DEPOSIT_REVERSAL</c>, <c>ADJUSTMENT</c>, <c>FEE</c>, <c>DD_CREDIT</c>, <c>DD_DEBIT</c>, <c>DC_CREDIT</c>, <c>DC_DEBIT</c>, <c>DC_DEBIT_REVERSAL</c>, <c>ISSUING_AUTHORISATION_HOLD</c>, <c>ISSUING_AUTHORISATION_RELEASE</c>, <c>ISSUING_CAPTURE</c>, <c>ISSUING_REFUND</c>, <c>SPLIT</c>, <c>SPLIT_REVERSAL</c>, <c>LENDER_FUNDS_BORROWED</c>, <c>LENDER_FUNDS_RETURNED</c>, <c>DIRECT_DEBIT</c>, <c>DIRECT_DEBIT_REVERSAL</c>, <c>HOLD</c>, <c>HOLD_RELEASE</c>, <c>RETURN_TO_FUNDING_SOURCE</c>, <c>PURCHASE</c>, <c>PURCHASE_REVERSAL</c>, <c>TRANSFER</c>, <c>PREPAYMENT</c>, <c>PREPAYMENT_RELEASE</c>, <c>REPAYMENT_DEDUCTION</c>, <c>REPAYMENT_FUNDING</c>, <c>TRANSFER_OUT</c>, <c>TRANSFER_IN</c>, <c>TRANSFER_OUT_REVERSAL</c>, <c>TRANSFER_IN_REVERSAL</c>, <c>WITHHOLDING_TAX</c>, <c>WITHHOLDING_TAX_REVERSAL</c>, <c>null</c>.</summary>
    [JsonProperty("transaction_type")]
    public string? TransactionType { get; set; }
}
