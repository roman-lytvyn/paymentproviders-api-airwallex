using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Refund
{
    /// <summary>A unique number that tags a credit or debit card transaction when it goes from the merchant's bank through to the cardholder's bank.</summary>
    [JsonProperty("acquirer_reference_number")]
    public string? AcquirerReferenceNumber { get; set; }

    /// <summary>Amount to be refunded.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Account identifier of the connected account.</summary>
    [JsonProperty("connected_account_id")]
    public string? ConnectedAccountId { get; set; }

    /// <summary>Time at which the Refund was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency of the Refund.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Failure details. Only applicable when status is FAILED.</summary>
    [JsonProperty("failure_details")]
    public PaymentAcceptanceFailureDetails? FailureDetails { get; set; }

    /// <summary>Unique identifier for the Refund.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Refund. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Unique identifier of Payment Attempt on which the Refund is created.</summary>
    [JsonProperty("payment_attempt_id")]
    public string? PaymentAttemptId { get; set; }

    /// <summary>Unique identifier of Payment Intent on which the Refund is created.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }

    /// <summary>Reason of the Refund.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Unique request identifier specified by the merchant in the last operation.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Status of the Refund. One of <c>RECEIVED</c>, <c>ACCEPTED</c>, <c>SETTLED</c> or <c>FAILED</c> - RECEIVED: The Refund is created, which means the requested refund amount is valid and the payment is not in dispute. - ACCEPTED: The Refund has been accepted by the payment method provider and can be considered completed. - SETTLED: The Refund has been reconciled and will show up in the Airwallex settlement report. - FAILED: The Refund has been rejected, which can be caused by the insufficient Airwallex receivable/available balance, or by the provider for more channel-specific reasons.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Last time at which the Refund was updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
