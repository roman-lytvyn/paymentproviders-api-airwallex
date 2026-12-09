using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the card transaction used to pay the bill.</summary>
public class CardTransactionDetails
{
    /// <summary>Unique identifier of the card transaction.</summary>
    [JsonProperty("card_transaction_id")]
    public string? CardTransactionId { get; set; }

    /// <summary>Unique identifier of the card used for payment.</summary>
    [JsonProperty("card_id")]
    public string? CardId { get; set; }

    /// <summary>Unique identifier of the Airwallex account associated with the wallet that funded the card payment.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>Card funding type.</summary>
    /// <seealso cref="CardTransactionDetailsCardFundingType"/>
    [JsonProperty("card_funding_type")]
    public string? CardFundingType { get; set; }

    /// <summary>Transaction amount in the source currency before conversion.</summary>
    [JsonProperty("source_amount")]
    public string? SourceAmount { get; set; }

    /// <summary>Currency of the original card transaction, as an ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("source_currency")]
    public string? SourceCurrency { get; set; }

    /// <summary>Timestamp of the card transaction in ISO8601 format.</summary>
    [JsonProperty("transacted_at")]
    public string? TransactedAt { get; set; }
}
