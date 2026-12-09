using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedIssuingCreateRequest
{
    /// <summary>Authorization code.</summary>
    [JsonProperty("auth_code")]
    public string? AuthCode { get; set; }

    /// <summary>Unique Identifier for card. Leave this blank if using card_number. If both card_number and card_id are provided, card_number will be used.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Card Number.</summary>
    [JsonProperty("card_number")]
    public string? CardNumber { get; set; }

    /// <summary>Merchant category code.</summary>
    [JsonProperty("merchant_category_code")]
    public string? MerchantCategoryCode { get; set; }

    /// <summary>Merchant description.</summary>
    [JsonProperty("merchant_info")]
    public string? MerchantInfo { get; set; }

    /// <summary>Set this to true to combine a single transaction that both authorizes and clears the transaction request. Defaults to false if not set.</summary>
    [JsonProperty("single_phase")]
    public bool? SinglePhase { get; set; }

    /// <summary>Transaction amount.</summary>
    [JsonProperty("transaction_amount")]
    public decimal? TransactionAmount { get; set; }

    /// <summary>Currency of the transaction. Can only be one of USD, AUD, GBP, EUR, CAD, JPY, HKD, CNY, SGD, NZD, CHF.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("transaction_currency")]
    public string? TransactionCurrency { get; set; }

    /// <summary>Set this field to simulate a failed transaction with the specific failure reason.</summary>
    /// <seealso cref="SimulatedIssuingCreateRequestTransactionFailureReason"/>
    [JsonProperty("transaction_failure_reason")]
    public string? TransactionFailureReason { get; set; }

    /// <summary>The unique identifier of a card transaction lifecycle to associate with the new authorization.</summary>
    [JsonProperty("card_transaction_lifecycle_id")]
    public string? CardTransactionLifecycleId { get; set; }
}
