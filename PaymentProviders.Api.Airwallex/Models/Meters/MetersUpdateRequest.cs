using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Airwallex.Models;

public class MetersUpdateRequest
{
    /// <summary>Meter description. Used for internal classification and identification.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Complete list of dimension keys. Existing keys must remain unchanged and in the same order. New keys may only be appended.</summary>
    [JsonProperty("dimension_keys")]
    public List<string>? DimensionKeys { get; set; }

    /// <summary>A set of key-value pairs that you can attach to this object for storing additional information.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>Meter name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
