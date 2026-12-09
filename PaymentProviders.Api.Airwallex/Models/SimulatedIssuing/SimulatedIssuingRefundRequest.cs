using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class SimulatedIssuingRefundRequest
{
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

    /// <summary>Transaction amount.</summary>
    [JsonProperty("transaction_amount")]
    public decimal? TransactionAmount { get; set; }

    /// <summary>Currency of the transaction. Can only be one of USD, AUD, GBP, EUR, CAD, JPY, HKD, CNY, SGD, NZD, CHF.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("transaction_currency")]
    public string? TransactionCurrency { get; set; }

    /// <summary>The unique identifier of the original card transaction lifecycle to refund.</summary>
    [JsonProperty("card_transaction_lifecycle_id")]
    public string? CardTransactionLifecycleId { get; set; }
}
