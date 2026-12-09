using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class CoreBankingFinancialTransaction
{
    /// <summary>Gross amount the transaction.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The batch unique identifier of the settlement that the transaction belongs to.</summary>
    [JsonProperty("batch_id")]
    public string? BatchId { get; set; }

    /// <summary>The client rate for the transaction.</summary>
    [JsonProperty("client_rate")]
    public decimal? ClientRate { get; set; }

    /// <summary>The time this transaction was created at.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency the transaction should be made in (3-letter ISO-4217 code).</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The currency pair that the <c>client_rate</c> is quoted in.</summary>
    [JsonProperty("currency_pair")]
    public string? CurrencyPair { get; set; }

    /// <summary>The description of the transaction.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The time when the transaction will be settled at.</summary>
    [JsonProperty("estimated_settled_at")]
    public string? EstimatedSettledAt { get; set; }

    /// <summary>Fee paid for the transaction.</summary>
    [JsonProperty("fee")]
    public decimal? Fee { get; set; }

    /// <summary>The unique identifier of the funding source from which the transaction originated.</summary>
    [JsonProperty("funding_source_id")]
    public string? FundingSourceId { get; set; }

    /// <summary>Unique identifier of the transaction.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Net amount of the transaction.</summary>
    [JsonProperty("net")]
    public decimal? Net { get; set; }

    /// <summary>The time when the transaction was settled at.</summary>
    [JsonProperty("settled_at")]
    public string? SettledAt { get; set; }

    /// <summary>The source unique identifier of the transaction.</summary>
    [JsonProperty("source_id")]
    public string? SourceId { get; set; }

    /// <summary>The type of the source transaction, One of <c>PAYOUT</c>, <c>CONVERSION</c>, <c>DEPOSIT</c>, <c>ADJUSTMENT</c>, <c>FEE</c>, <c>PAYMENT_ATTEMPT</c>, <c>REFUND</c>, <c>DISPUTE</c>, <c>CHARGE</c>, <c>TRANSFER</c>, <c>YIELD</c>, <c>BATCH_PAYOUT</c>, <c>CARD_PURCHASE</c>, <c>CARD_REFUND</c>, <c>PURCHASE</c>, <c>REFUND_REVERSAL</c>, <c>REPAYMENT</c>, <c>TRANSFER_OUT</c>, <c>TRANSFER_IN</c>, <c>TRANSFER_OUT_REVERSAL</c>, <c>TRANSFER_IN_REVERSAL</c>, <c>WITHHOLDING_TAX</c>.</summary>
    [JsonProperty("source_type")]
    public string? SourceType { get; set; }

    /// <summary>One of <c>PENDING</c>, <c>SETTLED</c>, <c>CANCELLED</c> .</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The type of the transaction, One of <c>DISPUTE</c>, <c>DISPUTE_REVERSAL</c>, <c>DISPUTE_LOST</c>, <c>REFUND</c>, <c>REFUND_REVERSAL</c>,<c>REFUND_FAILURE</c>, <c>PAYMENT_RESERVE_HOLD</c>,<c>PAYMENT_RESERVE_RELEASE</c>,<c>PAYOUT</c>,<c>PAYOUT_FAILURE</c>, <c>PAYOUT_REVERSAL</c>, <c>CONVERSION_SELL</c>, <c>CONVERSION_BUY</c>, <c>CONVERSION_REVERSAL</c>, <c>DEPOSIT</c>, <c>ADJUSTMENT</c>, <c>FEE</c>, <c>DD_CREDIT</c>, <c>DD_DEBIT</c>, <c>DC_CREDIT</c>, <c>DC_DEBIT</c>, <c>TRANSFER</c>, <c>PAYMENT</c>, <c>ISSUING_AUTHORISATION_HOLD</c>, <c>ISSUING_AUTHORISATION_RELEASE</c>, <c>ISSUING_CAPTURE</c>, <c>ISSUING_REFUND</c>, <c>PURCHASE</c>, <c>PREPAYMENT</c>, <c>PREPAYMENT_RELEASE</c>, <c>REPAYMENT_FUNDING</c>, <c>REPAYMENT_DEDUCTION</c>, <c>MOR_PAYOUT</c>, <c>MOR_PAYOUT_REVERSAL</c>, <c>TRANSFER_OUT</c>, <c>TRANSFER_IN</c>, <c>TRANSFER_OUT_REVERSAL</c>, <c>TRANSFER_IN_REVERSAL</c>, <c>WITHHOLDING_TAX</c>, <c>WITHHOLDING_TAX_REVERSAL</c>.</summary>
    [JsonProperty("transaction_type")]
    public string? TransactionType { get; set; }
}
