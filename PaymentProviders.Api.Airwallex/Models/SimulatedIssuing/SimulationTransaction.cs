using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulationTransaction
{
    /// <summary>Authorization Code.</summary>
    [JsonProperty("auth_code")]
    public string? AuthCode { get; set; }

    /// <summary>Billing amount.</summary>
    [JsonProperty("billing_amount")]
    public decimal? BillingAmount { get; set; }

    /// <summary>Billing Currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("billing_currency")]
    public string? BillingCurrency { get; set; }

    /// <summary>Unique Identifier for card.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>The unique identifier of the card transaction event created by the simulation operation.</summary>
    [JsonProperty("card_transaction_event_id")]
    public string? CardTransactionEventId { get; set; }

    /// <summary>The unique identifier of the card transaction created or updated by the simulation operation.</summary>
    [JsonProperty("card_transaction_id")]
    public string? CardTransactionId { get; set; }

    /// <summary>The unique identifier of the card transaction lifecycle created or updated by the simulation operation.</summary>
    [JsonProperty("card_transaction_lifecycle_id")]
    public string? CardTransactionLifecycleId { get; set; }

    /// <summary>The nickname of the card used.</summary>
    [JsonProperty("card_nickname")]
    public string? CardNickname { get; set; }

    /// <summary>Client data stored against the card record.</summary>
    [JsonProperty("client_data")]
    public string? ClientData { get; set; }

    /// <summary>The reason the event was declined. Only present when <c>process_result</c> is <c>DECLINED</c>. Learn more about transaction failure reasons.</summary>
    /// <seealso cref="SimulationTransactionFailureReason"/>
    [JsonProperty("failure_reason")]
    public string? FailureReason { get; set; }

    /// <summary>Masked card number.</summary>
    [JsonProperty("masked_card_number")]
    public string? MaskedCardNumber { get; set; }

    /// <summary>Merchant of the card transaction.</summary>
    [JsonProperty("merchant")]
    public SimulationMerchant? Merchant { get; set; }

    /// <summary>The transaction unique identifier from VISA network.</summary>
    [JsonProperty("network_transaction_id")]
    public string? NetworkTransactionId { get; set; }

    /// <summary>The processing result of the card transaction event.</summary>
    /// <seealso cref="SimulationTransactionProcessResult"/>
    [JsonProperty("process_result")]
    public string? ProcessResult { get; set; }

    /// <summary>Transaction retrieval reference number. Data element 37 of an financial transaction message (https://en.wikipedia.org/wiki/ISO_8583).</summary>
    [JsonProperty("retrieval_ref")]
    public string? RetrievalRef { get; set; }

    /// <summary>The card transaction event subtype.</summary>
    /// <seealso cref="SimulationTransactionSubtype"/>
    [JsonProperty("subtype")]
    public string? Subtype { get; set; }

    /// <summary>Transaction amount.</summary>
    [JsonProperty("transaction_amount")]
    public decimal? TransactionAmount { get; set; }

    /// <summary>Transaction currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("transaction_currency")]
    public string? TransactionCurrency { get; set; }

    /// <summary>The network-reported transaction time.</summary>
    [JsonProperty("transacted_at")]
    public string? TransactedAt { get; set; }

    /// <summary>The card transaction event type.</summary>
    /// <seealso cref="SimulationTransactionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Date and time when the card transaction event was last updated, in ISO 8601 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
