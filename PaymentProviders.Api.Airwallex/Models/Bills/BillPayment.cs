using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Payment applied to a bill. The <c>type</c> field determines which payment details are present: when <c>type</c> is <c>TRANSFER</c>, only <c>transfer</c> is populated; when <c>type</c> is <c>CARD_TRANSACTION</c>, only <c>card_transaction</c> is populated.</summary>
public class BillPayment
{
    /// <summary>Timestamp for when the resource was created in ISO8601 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Unique identifier of the payment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Payment method type.</summary>
    /// <seealso cref="BillPaymentType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Amount of the payment.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Currency of the payment, as an ISO 4217 currency code.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Details of the transfer used to pay the bill.</summary>
    [JsonProperty("transfer")]
    public TransferDetails? Transfer { get; set; }

    /// <summary>Details of the card transaction used to pay the bill.</summary>
    [JsonProperty("card_transaction")]
    public CardTransactionDetails? CardTransaction { get; set; }
}
