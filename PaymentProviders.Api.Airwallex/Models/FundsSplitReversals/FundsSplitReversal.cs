using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FundsSplitReversal
{
    /// <summary>Amount of this reversal. You can only reverse up to the unreversed amount remaining of the Funds Split.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Instant when this split reversal is created at.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Funds Split unique identifier.</summary>
    [JsonProperty("funds_split_id")]
    public string? FundsSplitId { get; set; }

    /// <summary>Unique identifier for the Funds Split Reversal.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Funds Split Reversal. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Unique request identifier specified by the merchant in the last operation.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Status of this reversal, can be CREATED, RELEASED, SETTLED etc.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
