using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

/// <summary>Details of the funds applied to a payment. Present when <c>type</c> is <c>applied_to_payment</c>. If the funds are applied to several payments, a separate Customer Balance Transaction is created for each payment.</summary>
public class CustomerBalanceTransactionResponseAppliedToPayment
{
    /// <summary>Matched payment amount.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Matched payment currency.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>ID of the Customer Balance Transaction the funds were applied from.</summary>
    [JsonProperty("customer_balance_transaction_id")]
    public string? CustomerBalanceTransactionId { get; set; }

    /// <summary>PaymentAttempt ID that the funds were applied to.</summary>
    [JsonProperty("payment_attempt_id")]
    public string? PaymentAttemptId { get; set; }

    /// <summary>Original amount of the PaymentIntent.</summary>
    [JsonProperty("payment_intent_amount")]
    public decimal? PaymentIntentAmount { get; set; }

    /// <summary>PaymentIntent ID that the funds were applied to.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }
}
