using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FundSplit
{
    /// <summary>Amount of this split.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Release type of this split.</summary>
    [JsonProperty("auto_release")]
    public bool? AutoRelease { get; set; }

    /// <summary>Instant when this split is created at.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Currency of this split.</summary>
    /// <seealso cref="AirwallexCurrencies"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The destination that the money is splitting to. The value could be either: - a connected account ID. Used to split funds when collecting payments directly - a platform account ID. Used to split funds when collecting payments on behalf of connected accounts.</summary>
    [JsonProperty("destination")]
    public string? Destination { get; set; }

    /// <summary>Unique identifier for the Funds Split.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Funds Split. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Unique request identifier specified by the merchant in the last operation.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>The source unique identifier of the transaction that this split is created from.</summary>
    [JsonProperty("source_id")]
    public string? SourceId { get; set; }

    /// <summary>Transaction source type, such as PAYMENT_INTENT.</summary>
    [JsonProperty("source_type")]
    public string? SourceType { get; set; }

    /// <summary>Status of this split, one of CREATED, RELEASED, SETTLED.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
