using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class MetersCreateRequest
{
    /// <summary>Type of aggregation to perform, based on each event's <c>properties</c> value.</summary>
    /// <seealso cref="MetersCreateRequestAggregationMethod"/>
    [JsonProperty("aggregation_method")]
    public string? AggregationMethod { get; set; }

    /// <summary>The name of the property within the event to aggregate. Events will be ignored during aggregation if they are missing this property or if its value is invalid.</summary>
    [JsonProperty("aggregation_property")]
    public string? AggregationProperty { get; set; }

    /// <summary>Meter description. Used for internal classification and identification.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Append-only list of event property keys. New keys can be appended; existing keys cannot be modified, removed, or renamed. Used for event grouping and filtering. A usage event may include any subset of these (or none).</summary>
    [JsonProperty("dimension_keys")]
    public List<string>? DimensionKeys { get; set; }

    /// <summary>The name of the Usage Event to record for. Corresponds with the <c>event_name</c> field on Usage Events.</summary>
    [JsonProperty("event_name")]
    public string? EventName { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Meter name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Unique request ID specified by the merchant.</summary>
    [JsonProperty("request_id")]
    public string? RequestId { get; set; }
}
