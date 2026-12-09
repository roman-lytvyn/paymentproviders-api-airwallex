using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class Meter
{
    /// <summary>Type of aggregation to perform, based on each event's <c>properties</c> value. One of - <c>COUNT</c>: count the number of events. - <c>LAST</c>: the value of the last event. - <c>MAX</c>: maximum of all event values. - <c>SUM</c>: sum up the value of each event. - <c>UNIQUE</c>: count the number of unique events.</summary>
    [JsonProperty("aggregation_method")]
    public string? AggregationMethod { get; set; }

    /// <summary>The name of the property within the event to aggregate. Events will be ignored during aggregation if they are missing this property or if its value is invalid.</summary>
    [JsonProperty("aggregation_property")]
    public string? AggregationProperty { get; set; }

    /// <summary><c>false</c> if the Meter is available to be linked to new prices, <c>true</c> otherwise.</summary>
    [JsonProperty("archived")]
    public bool? Archived { get; set; }

    /// <summary>Time when this meter was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Meter description. Used for internal classification and identification.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Append-only list of event property keys. New keys can be appended; existing keys cannot be modified, removed, or renamed. Used for event grouping and filtering. A usage event may include any subset of these (or none).</summary>
    [JsonProperty("dimension_keys")]
    public List<string>? DimensionKeys { get; set; }

    /// <summary>The name of the Usage Event to record for. Corresponds with the <c>event_name</c> field on Usage Events.</summary>
    [JsonProperty("event_name")]
    public string? EventName { get; set; }

    /// <summary>ID of the Meter object.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Meter name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Time when this meter was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
