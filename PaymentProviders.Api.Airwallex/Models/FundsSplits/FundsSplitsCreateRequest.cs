using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class FundsSplitsCreateRequest
{
    /// <summary>Amount of this split. Please refer to supported currencies for supported minor units.</summary>
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    /// <summary>Set it to <c>false</c> if you want to release split manually. <c>true</c> by default.</summary>
    [JsonProperty("auto_release")]
    public bool? AutoRelease { get; set; }

    /// <summary>The destination that the money is splitting to. The value could be either: - a connected account ID. Used to split funds when collecting payments directly - a platform account ID. Used to split funds when collecting payments on behalf of connected accounts - a Funds Split Destination ID. Used to split funds to an external destination.</summary>
    [JsonProperty("destination")]
    public string? Destination { get; set; }

    /// <summary>A set of key-value pairs that you can attach to the Funds Split. You can specify up to 50 keys with key names up to 50 characters long and values up to 500 characters long.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, dynamic>? Metadata { get; set; }

    /// <summary>Unique request identifier specified by the merchant. Maximum length is 64.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }

    /// <summary>Unique identifier of which source this split would be created from. Currently only payment_intent_id is supported.</summary>
    [JsonProperty("source_id")]
    public string? SourceId { get; set; }

    /// <summary>Type of the source for this split. Currently only PAYMENT_INTENT is supported.</summary>
    [JsonProperty("source_type")]
    public string? SourceType { get; set; }
}
