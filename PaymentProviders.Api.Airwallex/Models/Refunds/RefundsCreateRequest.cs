using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class RefundsCreateRequest
{
    /// <summary>Amount of the Refund. If not specified, it will be same as the remaining amount that has been captured but not yet refunded. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Refund. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Payment Attempt unique identifier against which this Refund is created. Either this or the <c>payment_intent_id</c> must be provided.</summary>
    [JsonProperty("payment_attempt_id")]
    public string? PaymentAttemptId { get; set; }

    /// <summary>Payment Intent unique identifier against which this Refund is created. Either this or the <c>payment_attempt_id</c> must be provided.</summary>
    [JsonProperty("payment_intent_id")]
    public string? PaymentIntentId { get; set; }

    /// <summary>Reason of the Refund. Maximum length is 128.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
