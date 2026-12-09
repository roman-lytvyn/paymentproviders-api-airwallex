using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the original card transaction associated with an expense, including the authorization status, amount, and currency.</summary>
public class CardTransaction
{
    /// <summary>Unique identifier of the card transaction associated with the expense.</summary>
    [JsonProperty("card_transaction_id")]
    public string? CardTransactionId { get; set; }

    /// <summary>Transaction status.</summary>
    /// <seealso cref="CardTransactionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Amount of the original card transaction in the transaction currency.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Currency of the original card transaction, as an ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
