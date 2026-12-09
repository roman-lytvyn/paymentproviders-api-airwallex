using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Program transaction.</summary>
public class ProgramTransaction
{
    /// <summary>The transaction amount.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>The available limit after this transaction.</summary>
    [JsonProperty("available_limit")]
    public decimal? AvailableLimit { get; set; }

    /// <summary>Unique identifier of the Connected Account to which the spending account is linked. Empty for <c>DC_CREDIT/DEBIT</c> transactions, which represent limit updates resulting from deposits and withdrawals.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>The transaction currency in 3-letter ISO-4217 format.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Unique identifier of the transaction object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Timestamp of the transaction posted to balance.</summary>
    [JsonProperty("posted_at")]
    public string? PostedAt { get; set; }

    /// <summary>Unique identifier of the source transaction. For <c>LIQUIDITY_*</c> transactions, this is the Issuing card transaction event identifier, which can be retrieved using Retrieve a Card Transaction Event. For <c>DC_CREDIT</c> and <c>DC_DEBIT</c> transactions, this is the financial transaction identifier, which can be looked up using List Financial Transactions by passing it as the <c>source_id</c> query parameter.</summary>
    [JsonProperty("source_id")]
    public string? SourceId { get; set; }

    /// <summary>The type of this transaction. Possible values: * <c>DC_CREDIT</c>: Increase of the program balance after a deposit. * <c>DC_DEBIT</c>: Decrease of the program balance after a withdrawal. * <c>LIQUIDITY_AUTH_CREDIT</c>: Increase of the program balance when a card authorization is released. * <c>LIQUIDITY_AUTH_DEBIT</c>: Decrease of the program balance to reserve funds for a card authorization. * <c>LIQUIDITY_FUNDING_CREDIT</c>: Increase of the program balance when a card transaction is refunded. * <c>LIQUIDITY_FUNDING_DEBIT</c>: Decrease of the program balance to fund a card capture.</summary>
    [JsonProperty("transaction_type")]
    public string? TransactionType { get; set; }
}
